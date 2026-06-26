using MagicBox.Domain.Enums;

namespace MagicBox.Domain.Entities;

/// <summary>
/// One rule: how to fill a single target <see cref="TemplateField"/> for every OG row.
/// </summary>
public class FieldMapping
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MappingTemplateId { get; set; }
    public MappingTemplate? MappingTemplate { get; set; }

    /// <summary>The target field being filled.</summary>
    public Guid TemplateFieldId { get; set; }
    public TemplateField? TemplateField { get; set; }

    public MappingSourceKind SourceKind { get; set; } = MappingSourceKind.Column;

    /// <summary>OG column name when SourceKind == Column.</summary>
    public string? SourceColumn { get; set; }

    /// <summary>Literal value when SourceKind == Constant (e.g. "THB", "BONUS").</summary>
    public string? ConstantValue { get; set; }

    /// <summary>Expression text when SourceKind == Expression (date reformat, sum, lookup).</summary>
    public string? Expression { get; set; }

    /// <summary>Fallback used when the resolved value is empty.</summary>
    public string? DefaultValue { get; set; }
}
