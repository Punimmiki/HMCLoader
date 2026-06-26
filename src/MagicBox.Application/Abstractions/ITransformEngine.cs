using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Converts a resolved raw value into the exact string the IFI template expects,
/// per the field's data type (DD/MM/YYYY dates, YYYY/MM/S periods, numeric formatting).
/// </summary>
public interface ITransformEngine
{
    string? Transform(TemplateField field, string? rawValue);
}
