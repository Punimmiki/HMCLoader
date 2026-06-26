using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Resolves the target value for each field of one OG row, applying the
/// FieldMapping rules (column / constant / expression / default).
/// </summary>
public interface IMappingResolver
{
    /// <returns>Map of target SystemCode -> resolved raw value (pre-transform).</returns>
    IReadOnlyDictionary<string, string?> Resolve(
        MappingTemplate mapping,
        IReadOnlyDictionary<string, string> ogRow);
}
