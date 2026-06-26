using MagicBox.Application.Models;

namespace MagicBox.Application.Abstractions;

/// <summary>Reads an uploaded OG file (.xls/.xlsx/.csv) into <see cref="OgFile"/>.</summary>
public interface IOgReader
{
    OgFile Read(string filePath);

    /// <param name="headerRowIndex">1-based row the user picked as the column header.</param>
    OgFile Read(string filePath, int headerRowIndex);
}
