namespace MagicBox.Domain.Enums;

/// <summary>
/// Normalized data type parsed from the template header band (row 4),
/// e.g. "String 15", "Numeric", "Boolean", "String YYYY/MM/S", "String DD/MM/YYYY".
/// The raw string is kept on <see cref="Entities.TemplateField.RawType"/>; this is
/// the engine-friendly classification used by validation and transform.
/// </summary>
public enum FieldDataType
{
    Unknown = 0,
    String,
    Numeric,
    Boolean,
    /// <summary>Date in DD/MM/YYYY format.</summary>
    Date,
    /// <summary>Payroll period in YYYY/MM/S (year/month/sub-period) format.</summary>
    Period
}
