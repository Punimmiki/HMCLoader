using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Writes the validated/transformed rows into a new workbook that reproduces the
/// IFI template's header band, then appends data below <see cref="TemplateSheet.DataStartRow"/>.
/// </summary>
public interface IOutputGenerator
{
    /// <param name="rows">Each row: target SystemCode -> final cell value.</param>
    /// <returns>Path of the generated output file.</returns>
    string Generate(
        TemplateSheet sheet,
        IReadOnlyList<IReadOnlyDictionary<string, string?>> rows,
        string outputDirectory);
}
