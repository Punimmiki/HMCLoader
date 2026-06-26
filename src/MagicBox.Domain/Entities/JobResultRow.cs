using MagicBox.Domain.Enums;

namespace MagicBox.Domain.Entities;

/// <summary>Per-row outcome of a <see cref="LoadJob"/> — drives the Success/Error report.</summary>
public class JobResultRow
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid LoadJobId { get; set; }
    public LoadJob? LoadJob { get; set; }

    /// <summary>1-based row number in the OG source file.</summary>
    public int RowNumber { get; set; }

    public RowStatus Status { get; set; }

    /// <summary>Reason on error; "upserted"/"inserted"/etc. on success.</summary>
    public string Message { get; set; } = string.Empty;
}
