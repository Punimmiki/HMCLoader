namespace MagicBox.Domain.Entities;

/// <summary>A customer who sends OG (original) files each period.</summary>
public class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<MappingTemplate> Mappings { get; set; } = new List<MappingTemplate>();
}
