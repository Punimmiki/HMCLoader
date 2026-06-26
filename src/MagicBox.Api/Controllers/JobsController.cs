using MagicBox.Domain.Enums;
using MagicBox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MagicBox.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly MagicBoxDbContext _db;
    private readonly IConfiguration _config;

    public JobsController(MagicBoxDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    /// <summary>Upload an OG file; returns the stored path used when creating a job.</summary>
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file.Length == 0) return BadRequest("Empty file.");

        var dir = _config["Storage:UploadDirectory"] ?? "storage/uploads";
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{Guid.NewGuid()}_{file.FileName}");

        await using var fs = System.IO.File.Create(path);
        await file.CopyToAsync(fs);

        return Ok(new { storedPath = path, file.FileName });
    }

    /// <summary>Get a job's status and per-row results (Success/Error report).</summary>
    [HttpGet("{jobId:guid}")]
    public async Task<IActionResult> Get(Guid jobId)
    {
        var job = await _db.LoadJobs
            .Include(j => j.Results)
            .FirstOrDefaultAsync(j => j.Id == jobId);

        return job is null ? NotFound() : Ok(job);
    }

    // TODO (Phase 3): POST /api/jobs to create + run a job via IJobRunner.
    // Requires MappingResolver, ValidationEngine, TransformEngine, OutputGenerator.
    // Note: Update/Upsert/Delete must supply LoadJob.MatchField; validate before running.
}
