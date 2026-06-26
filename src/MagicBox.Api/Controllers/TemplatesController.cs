using MagicBox.Application.Abstractions;
using MagicBox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MagicBox.Api.Controllers;

[ApiController]
[Route("api/templates")]
public class TemplatesController : ControllerBase
{
    private readonly MagicBoxDbContext _db;
    private readonly ITemplateParser _parser;

    public TemplatesController(MagicBoxDbContext db, ITemplateParser parser)
    {
        _db = db;
        _parser = parser;
    }

    /// <summary>List imported template files (optionally filtered by module, e.g. "PY").</summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? module)
    {
        var q = _db.TemplateFiles.Include(t => t.Sheets).AsQueryable();
        if (!string.IsNullOrWhiteSpace(module))
            q = q.Where(t => t.Module == module);

        var result = await q
            .OrderBy(t => t.Code)
            .Select(t => new
            {
                t.Id, t.Module, t.Code, t.Name, t.FileName,
                Sheets = t.Sheets.Select(s => new { s.Id, s.SheetName, FieldCount = s.Fields.Count })
            })
            .ToListAsync();

        return Ok(result);
    }

    /// <summary>Get one template sheet with its full field list (for the mapping screen).</summary>
    [HttpGet("sheets/{sheetId:guid}")]
    public async Task<IActionResult> GetSheet(Guid sheetId)
    {
        var sheet = await _db.TemplateSheets
            .Include(s => s.Fields)
            .FirstOrDefaultAsync(s => s.Id == sheetId);

        return sheet is null ? NotFound() : Ok(sheet);
    }

    /// <summary>
    /// Import a template file from a server path into the catalog (Phase 1 admin action).
    /// Re-importing is left to the caller to dedupe for now.
    /// </summary>
    [HttpPost("import")]
    public async Task<IActionResult> Import([FromBody] ImportTemplateRequest req)
    {
        if (!System.IO.File.Exists(req.FilePath))
            return BadRequest($"File not found: {req.FilePath}");

        var template = _parser.Parse(req.FilePath, req.Module);
        if (template.Sheets.Count == 0)
            return UnprocessableEntity("No template sheets found (no '#H' header band).");

        _db.TemplateFiles.Add(template);
        await _db.SaveChangesAsync();

        return Ok(new { template.Id, template.Code, SheetCount = template.Sheets.Count });
    }
}

public record ImportTemplateRequest(string FilePath, string Module);
