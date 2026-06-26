namespace MagicBox.Domain.Entities;

/// <summary>
/// A Humantrix Interface Template workbook, e.g. "IFI-X8PY008-EmployeeCompensation.xls".
/// Layer 1 of 3 in the template model: File -> Sheet -> Field.
/// One file contains multiple entry-type sheets.
/// </summary>
public class TemplateFile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Module code, e.g. "PY" (Payroll), "WM", "OM", "AM".</summary>
    public string Module { get; set; } = string.Empty;

    /// <summary>The IFI code, e.g. "IFI-X8PY008".</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Human name, e.g. "EmployeeCompensation".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Original file name as parsed.</summary>
    public string FileName { get; set; } = string.Empty;

    public ICollection<TemplateSheet> Sheets { get; set; } = new List<TemplateSheet>();
}
