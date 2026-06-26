using System.Text.RegularExpressions;
using MagicBox.Application.Abstractions;
using MagicBox.Domain.Entities;
using MagicBox.Domain.Enums;
using NPOI.SS.UserModel;

namespace MagicBox.Infrastructure.Parsing;

/// <summary>
/// Parses Humantrix IFI-X8 templates. This is a direct C# port of the PowerShell
/// prototype that successfully read all 18 PY-Payroll files
/// (see doc/py-payroll-catalog.json).
///
/// Header band convention discovered in the real files:
///   - Header rows are the ones whose FIRST cell text starts with "#H".
///   - Their order is fixed:
///       [0] field code + required marker, e.g. "#H * (HR01_EmployeeID)"
///       [1] English label
///       [2] Thai label
///       [3] data type + length, e.g. "String 15", "Numeric", "String DD/MM/YYYY"
///       [4] notes: master lookup "[M: Currency]", "D = Delete", either-or rules
///   - Data begins on the row after the last header row.
/// Sheets with no "#H" header row are skipped (not template sheets).
/// </summary>
public sealed class NpoiTemplateParser : ITemplateParser
{
    private static readonly Regex SystemCodeRx = new(@"\(([^)]+)\)", RegexOptions.Compiled);
    private static readonly Regex MasterRx = new(@"\[M:\s*([^\]]+)\]", RegexOptions.Compiled);
    private static readonly Regex StringLenRx = new(@"String\s+(\d+)", RegexOptions.Compiled);

    private const int MaxHeaderScanRows = 8;
    private const int MaxColumns = 200;

    public TemplateFile Parse(string filePath, string module)
    {
        var fileName = Path.GetFileName(filePath);
        var template = new TemplateFile
        {
            Module = module,
            FileName = fileName,
            Code = ExtractCode(fileName),
            Name = ExtractName(fileName)
        };

        using var fs = File.OpenRead(filePath);
        // WorkbookFactory picks HSSF (.xls) or XSSF (.xlsx) automatically.
        IWorkbook workbook = WorkbookFactory.Create(fs);
        var fmt = new DataFormatter();

        for (var s = 0; s < workbook.NumberOfSheets; s++)
        {
            ISheet sheet = workbook.GetSheetAt(s);
            var headerRows = FindHeaderRows(sheet, fmt);
            if (headerRows.Count == 0)
                continue; // not a template sheet

            var ts = new TemplateSheet
            {
                SheetName = sheet.SheetName,
                DataStartRow = headerRows[^1] + 2 // 1-based row after last header row
            };

            int codeRow = headerRows[0];
            int? enRow = headerRows.Count > 1 ? headerRows[1] : null;
            int? thRow = headerRows.Count > 2 ? headerRows[2] : null;
            int? tyRow = headerRows.Count > 3 ? headerRows[3] : null;
            int? noteRow = headerRows.Count > 4 ? headerRows[4] : null;

            var codeRowObj = sheet.GetRow(codeRow);
            int lastCol = Math.Min((int)(codeRowObj?.LastCellNum ?? 0), MaxColumns);

            for (var c = 0; c < lastCol; c++)
            {
                var code = StripHeaderMarker(CellText(sheet, codeRow, c, fmt));
                if (string.IsNullOrWhiteSpace(code))
                    continue;

                var note = StripHeaderMarker(CellText(sheet, noteRow, c, fmt));
                var rawType = StripHeaderMarker(CellText(sheet, tyRow, c, fmt));

                var field = new TemplateField
                {
                    ColumnIndex = c + 1,
                    SystemCode = ExtractSystemCode(code),
                    Required = ParseRequired(code),
                    LabelEn = StripHeaderMarker(CellText(sheet, enRow, c, fmt)),
                    LabelTh = StripHeaderMarker(CellText(sheet, thRow, c, fmt)),
                    RawType = rawType,
                    DataType = ClassifyType(rawType),
                    MaxLength = ParseMaxLength(rawType),
                    MasterLookup = ExtractMaster(note),
                    Note = note
                };
                ts.Fields.Add(field);
            }

            if (ts.Fields.Count > 0)
                template.Sheets.Add(ts);
        }

        return template;
    }

    private static List<int> FindHeaderRows(ISheet sheet, DataFormatter fmt)
    {
        var rows = new List<int>();
        int last = Math.Min(sheet.LastRowNum, MaxHeaderScanRows);
        for (var r = 0; r <= last; r++)
        {
            var c1 = CellText(sheet, r, 0, fmt);
            if (c1.TrimStart().StartsWith("#H", StringComparison.Ordinal))
                rows.Add(r);
        }
        return rows;
    }

    private static string CellText(ISheet sheet, int? row, int col, DataFormatter fmt)
    {
        if (row is null) return string.Empty;
        var r = sheet.GetRow(row.Value);
        var cell = r?.GetCell(col);
        return cell is null ? string.Empty : fmt.FormatCellValue(cell).Trim();
    }

    private static string StripHeaderMarker(string text) =>
        Regex.Replace(text, @"^#H\s*", string.Empty).Trim();

    private static RequiredKind ParseRequired(string code)
    {
        if (code.StartsWith("*/O", StringComparison.Ordinal)) return RequiredKind.EitherOr;
        if (code.StartsWith("*", StringComparison.Ordinal)) return RequiredKind.Required;
        return RequiredKind.Optional;
    }

    private static string ExtractSystemCode(string code)
    {
        var m = SystemCodeRx.Match(code);
        return m.Success ? m.Groups[1].Value.Trim() : string.Empty;
    }

    private static string ExtractMaster(string note)
    {
        var m = MasterRx.Match(note);
        return m.Success ? m.Groups[1].Value.Trim() : string.Empty;
    }

    private static int? ParseMaxLength(string rawType)
    {
        var m = StringLenRx.Match(rawType);
        return m.Success && int.TryParse(m.Groups[1].Value, out var n) ? n : null;
    }

    private static FieldDataType ClassifyType(string rawType)
    {
        if (string.IsNullOrWhiteSpace(rawType)) return FieldDataType.Unknown;
        if (rawType.Contains("Numeric", StringComparison.OrdinalIgnoreCase)) return FieldDataType.Numeric;
        if (rawType.Contains("Boolean", StringComparison.OrdinalIgnoreCase)) return FieldDataType.Boolean;
        if (rawType.Contains("DD/MM/YYYY", StringComparison.OrdinalIgnoreCase)) return FieldDataType.Date;
        if (rawType.Contains("YYYY/MM", StringComparison.OrdinalIgnoreCase)) return FieldDataType.Period;
        if (rawType.Contains("String", StringComparison.OrdinalIgnoreCase)) return FieldDataType.String;
        return FieldDataType.Unknown;
    }

    // "IFI-X8PY008-EmployeeCompensation.xls" -> "IFI-X8PY008"
    private static string ExtractCode(string fileName)
    {
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var dash = stem.IndexOf('-', stem.IndexOf('-') + 1); // second dash
        return dash > 0 ? stem[..dash] : stem;
    }

    // "IFI-X8PY008-EmployeeCompensation.xls" -> "EmployeeCompensation"
    private static string ExtractName(string fileName)
    {
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var dash = stem.IndexOf('-', stem.IndexOf('-') + 1);
        return dash > 0 && dash + 1 < stem.Length ? stem[(dash + 1)..] : stem;
    }
}
