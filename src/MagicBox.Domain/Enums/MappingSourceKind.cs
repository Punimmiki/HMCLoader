namespace MagicBox.Domain.Enums;

/// <summary>
/// Where a target field's value comes from in a <see cref="Entities.FieldMapping"/>.
/// Discovered from real OG files (Bonus.xls, OT.xls): not every target field maps to
/// a source column — many are fixed per load (CompensationCode=BONUS, Currency=THB)
/// or computed.
/// </summary>
public enum MappingSourceKind
{
    /// <summary>Take the value from a named column in the OG file.</summary>
    Column,
    /// <summary>Use a fixed literal value for every row (e.g. Currency = "THB").</summary>
    Constant,
    /// <summary>Evaluate an expression (date reformat, sum, code lookup, concat).</summary>
    Expression
}
