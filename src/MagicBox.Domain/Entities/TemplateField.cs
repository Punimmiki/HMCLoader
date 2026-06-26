using MagicBox.Domain.Enums;

namespace MagicBox.Domain.Entities;

/// <summary>
/// A single target column on a <see cref="TemplateSheet"/>. Layer 3 of 3.
/// Parsed from the 4-5 row header band of the IFI template:
///   row1 -> Required + SystemCode (e.g. "* (PY48_Amount)")
///   row2 -> LabelEn
///   row3 -> LabelTh
///   row4 -> RawType (e.g. "String 15", "Numeric", "String DD/MM/YYYY")
///   row5 -> Note (master lookup "[M: Currency]", "D = Delete", either-or rules)
/// </summary>
public class TemplateField
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TemplateSheetId { get; set; }
    public TemplateSheet? TemplateSheet { get; set; }

    /// <summary>1-based column index within the sheet.</summary>
    public int ColumnIndex { get; set; }

    /// <summary>System field code inside the parentheses, e.g. "PY48_Amount", "HR01_EmployeeID".</summary>
    public string SystemCode { get; set; } = string.Empty;

    public string LabelEn { get; set; } = string.Empty;
    public string LabelTh { get; set; } = string.Empty;

    public RequiredKind Required { get; set; } = RequiredKind.Optional;

    public FieldDataType DataType { get; set; } = FieldDataType.Unknown;

    /// <summary>Raw type string from the header (kept for reference / max-length parsing).</summary>
    public string RawType { get; set; } = string.Empty;

    /// <summary>Max length when RawType is "String N"; null otherwise.</summary>
    public int? MaxLength { get; set; }

    /// <summary>Master data set this field must validate against, e.g. "Currency", "Business Unit". Empty if none.</summary>
    public string MasterLookup { get; set; } = string.Empty;

    /// <summary>Raw note cell text (constraints, defaults, special values).</summary>
    public string Note { get; set; } = string.Empty;
}
