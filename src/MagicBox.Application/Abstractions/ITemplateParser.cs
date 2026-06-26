using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Reads a Humantrix Interface Template workbook (IFI-X8...) and produces the
/// File -> Sheet -> Field model by interpreting the 4-5 row header band.
/// Implemented in Infrastructure with NPOI (handles legacy .xls).
/// </summary>
public interface ITemplateParser
{
    /// <param name="filePath">Path to the .xls/.xlsx template file.</param>
    /// <param name="module">Module code to stamp on the result (e.g. "PY").</param>
    TemplateFile Parse(string filePath, string module);
}
