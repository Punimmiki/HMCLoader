namespace MagicBox.Domain.Entities;

/// <summary>
/// An entry-type sheet inside a <see cref="TemplateFile"/>, e.g.
/// "2 OverrideReg.-AllEntrySpecial" or "1 OneTime-RecurringEntry".
/// Layer 2 of 3. This is the unit a user actually maps into.
/// </summary>
public class TemplateSheet
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TemplateFileId { get; set; }
    public TemplateFile? TemplateFile { get; set; }

    /// <summary>Sheet name as it appears in the workbook.</summary>
    public string SheetName { get; set; } = string.Empty;

    /// <summary>1-based index of the row where data begins (after the header band).</summary>
    public int DataStartRow { get; set; }

    public ICollection<TemplateField> Fields { get; set; } = new List<TemplateField>();
}
