using MagicBox.Application.Abstractions;
using MagicBox.Application.Models;
using NPOI.SS.UserModel;

namespace MagicBox.Infrastructure.Parsing;

/// <summary>
/// Reads an uploaded OG (customer) file into <see cref="OgFile"/> using NPOI,
/// so both legacy .xls and modern .xlsx work. CSV support can be added later.
/// </summary>
public sealed class NpoiOgReader : IOgReader
{
    public OgFile Read(string filePath) => Read(filePath, headerRowIndex: 1);

    public OgFile Read(string filePath, int headerRowIndex)
    {
        using var fs = File.OpenRead(filePath);
        IWorkbook wb = WorkbookFactory.Create(fs);
        var fmt = new DataFormatter();
        var sheets = new List<OgSheet>();

        for (var s = 0; s < wb.NumberOfSheets; s++)
        {
            ISheet sheet = wb.GetSheetAt(s);
            int hdrIdx = headerRowIndex - 1; // to 0-based
            var hdrRow = sheet.GetRow(hdrIdx);
            if (hdrRow is null) continue;

            var headers = new List<string>();
            for (var c = 0; c < hdrRow.LastCellNum; c++)
                headers.Add(fmt.FormatCellValue(hdrRow.GetCell(c)).Trim());

            var rows = new List<IReadOnlyDictionary<string, string>>();
            for (var r = hdrIdx + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row is null) continue;

                var dict = new Dictionary<string, string>();
                var anyValue = false;
                for (var c = 0; c < headers.Count; c++)
                {
                    var key = headers[c];
                    if (string.IsNullOrEmpty(key)) continue;
                    var val = fmt.FormatCellValue(row.GetCell(c)).Trim();
                    dict[key] = val;
                    if (val.Length > 0) anyValue = true;
                }
                if (anyValue) rows.Add(dict);
            }

            sheets.Add(new OgSheet { SheetName = sheet.SheetName, Headers = headers, Rows = rows });
        }

        return new OgFile { FileName = Path.GetFileName(filePath), Sheets = sheets };
    }
}
