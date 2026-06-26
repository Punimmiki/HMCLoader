namespace MagicBox.Application.Models;

/// <summary>In-memory representation of an uploaded OG (original) customer file.</summary>
public class OgFile
{
    public string FileName { get; set; } = string.Empty;
    public IReadOnlyList<OgSheet> Sheets { get; set; } = new List<OgSheet>();
}

public class OgSheet
{
    public string SheetName { get; set; } = string.Empty;

    /// <summary>Column headers in order (the row the user identifies as the header).</summary>
    public IReadOnlyList<string> Headers { get; set; } = new List<string>();

    /// <summary>Data rows; each row maps header name -> cell text.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; set; }
        = new List<IReadOnlyDictionary<string, string>>();
}
