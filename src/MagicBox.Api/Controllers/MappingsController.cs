using MagicBox.Domain.Entities;
using MagicBox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MagicBox.Api.Controllers;

[ApiController]
[Route("api/mappings")]
public class MappingsController : ControllerBase
{
    private readonly MagicBoxDbContext _db;

    public MappingsController(MagicBoxDbContext db) => _db = db;

    /// <summary>Find a saved mapping for a (customer, sheet) pair — the reuse path.</summary>
    [HttpGet]
    public async Task<IActionResult> Find([FromQuery] Guid customerId, [FromQuery] Guid sheetId)
    {
        var mapping = await _db.MappingTemplates
            .Include(m => m.FieldMappings)
            .FirstOrDefaultAsync(m => m.CustomerId == customerId && m.TemplateSheetId == sheetId);

        return mapping is null ? NotFound() : Ok(mapping);
    }

    /// <summary>Create or update a mapping (Save Mapping — step 5 of the flow).</summary>
    [HttpPost]
    public async Task<IActionResult> Save([FromBody] MappingTemplate mapping)
    {
        var existing = await _db.MappingTemplates
            .Include(m => m.FieldMappings)
            .FirstOrDefaultAsync(m =>
                m.CustomerId == mapping.CustomerId && m.TemplateSheetId == mapping.TemplateSheetId);

        if (existing is null)
        {
            mapping.CreatedAt = mapping.UpdatedAt = DateTimeOffset.UtcNow;
            _db.MappingTemplates.Add(mapping);
        }
        else
        {
            existing.Name = mapping.Name;
            existing.UpdatedAt = DateTimeOffset.UtcNow;
            _db.FieldMappings.RemoveRange(existing.FieldMappings);
            existing.FieldMappings = mapping.FieldMappings;
        }

        await _db.SaveChangesAsync();
        return Ok(new { (existing ?? mapping).Id });
    }
}
