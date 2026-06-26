namespace MagicBox.Domain.Enums;

/// <summary>
/// The six Data Loader operations (modeled on Salesforce Data Loader).
/// Update / Upsert / Delete require a match field on the target.
/// </summary>
public enum LoadOperation
{
    Insert,
    Update,
    Upsert,
    Delete,
    Export,
    ExportAll
}
