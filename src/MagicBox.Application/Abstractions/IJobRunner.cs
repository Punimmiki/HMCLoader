using MagicBox.Domain.Entities;

namespace MagicBox.Application.Abstractions;

/// <summary>
/// Orchestrates a full run: read OG -> resolve -> validate -> transform -> generate output,
/// processing row-by-row and recording a <see cref="JobResultRow"/> for each.
/// A single bad row must NOT abort the whole job.
/// </summary>
public interface IJobRunner
{
    Task<LoadJob> RunAsync(LoadJob job, MappingTemplate mapping, CancellationToken ct = default);
}
