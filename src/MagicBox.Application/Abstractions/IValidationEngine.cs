using MagicBox.Application.Models;
using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Checks resolved values against the target sheet's field rules:
/// required, either-or (*/O) groups, data type / length, and master-data lookups.
/// </summary>
public interface IValidationEngine
{
    ValidationResult Validate(
        TemplateSheet sheet,
        IReadOnlyDictionary<string, string?> resolvedValues);
}
