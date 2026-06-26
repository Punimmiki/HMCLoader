using MagicBox.Domain.Enums;

namespace MagicBox.Domain.Entities;

/// <summary>One execution: an OG file processed through a mapping with a chosen operation.</summary>
public class LoadJob
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MappingTemplateId { get; set; }
    public MappingTemplate? MappingTemplate { get; set; }

    public LoadOperation Operation { get; set; }

    /// <summary>
    /// Target field used to match existing records. Required for Update / Upsert / Delete.
    /// Upsert matches on an External ID field.
    /// </summary>
    public string? MatchField { get; set; }

    /// <summary>Stored path of the uploaded OG file.</summary>
    public string SourceFilePath { get; set; } = string.Empty;

    /// <summary>Stored path of the generated output file (set after run).</summary>
    public string? OutputFilePath { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Pending;

    public int TotalRows { get; set; }
    public int OkRows { get; set; }
    public int ErrorRows { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }

    public ICollection<JobResultRow> Results { get; set; } = new List<JobResultRow>();
}
