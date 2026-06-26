namespace MagicBox.Domain.Entities;

/// <summary>
/// The core reusable artifact: a saved mapping for a (Customer x TemplateSheet) pair.
/// Set up once, reused every period. Holds per-column rules in <see cref="FieldMappings"/>.
/// </summary>
public class MappingTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    /// <summary>The target entry-type sheet this mapping fills.</summary>
    public Guid TemplateSheetId { get; set; }
    public TemplateSheet? TemplateSheet { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<FieldMapping> FieldMappings { get; set; } = new List<FieldMapping>();
}
