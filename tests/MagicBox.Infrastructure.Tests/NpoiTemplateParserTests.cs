using System.Linq;
using MagicBox.Domain.Enums;
using MagicBox.Infrastructure.Parsing;
using Xunit;

namespace MagicBox.Infrastructure.Tests;

/// <summary>
/// Parses the REAL IFI-X8PY008-EmployeeCompensation.xls shipped in the repo and
/// asserts the structure the PowerShell prototype already proved
/// (see doc/py-payroll-catalog.json). This is the safety net for the parser.
/// </summary>
public class NpoiTemplateParserTests
{
    private static string TemplatesDir()
    {
        // Walk up from the test bin folder to the repo root, then into the templates tree.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "Interface Template")))
            dir = dir.Parent;

        Assert.NotNull(dir);
        return Path.Combine(dir!.FullName, "Interface Template", "Interface Template",
            "Template", "Import", "PY-Payroll");
    }

    private static string CompensationFile() =>
        Path.Combine(TemplatesDir(), "IFI-X8PY008-EmployeeCompensation.xls");

    [Fact]
    public void Parses_all_entry_type_sheets()
    {
        var parser = new NpoiTemplateParser();
        var t = parser.Parse(CompensationFile(), "PY");

        Assert.Equal("PY", t.Module);
        Assert.Equal("IFI-X8PY008", t.Code);
        Assert.Equal("EmployeeCompensation", t.Name);
        // 6 sheets: OneTime, Override, Attendance, Backpay, Advance, Interface.
        Assert.Equal(6, t.Sheets.Count);
    }

    [Fact]
    public void Override_sheet_has_expected_fields_and_metadata()
    {
        var parser = new NpoiTemplateParser();
        var t = parser.Parse(CompensationFile(), "PY");

        var sheet = t.Sheets.Single(s => s.SheetName == "2 OverrideReg.-AllEntrySpecial");
        Assert.Equal(15, sheet.Fields.Count);

        var empId = sheet.Fields.First();
        Assert.Equal("HR01_EmployeeID", empId.SystemCode);
        Assert.Equal(RequiredKind.Required, empId.Required);

        // Currency field carries a master-data lookup parsed from "[M: Currency]".
        var currency = sheet.Fields.Single(f => f.SystemCode == "CM25_CurrencyCode");
        Assert.Equal("Currency", currency.MasterLookup);

        // Amount is numeric.
        var amount = sheet.Fields.Single(f => f.SystemCode == "PY48_Amount");
        Assert.Equal(FieldDataType.Numeric, amount.DataType);
    }
}
