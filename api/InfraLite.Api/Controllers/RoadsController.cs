using InfraLite.Api.Data;
using InfraLite.Api.Dtos;
using InfraLite.Api.Models;
using InfraLite.Api.Rules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfraLite.Api.Controllers;

[Route("api/roads")]
public class RoadsController(InfraLiteDbContext db) : InfraControllerBase
{
    /// <summary>GET /api/roads?search=davao&amp;page=1&amp;pageSize=10. Searches Road ID and name.</summary>
    [HttpGet]
    public async Task<PagedResult<RoadDto>> List([FromQuery] ListQuery q)
    {
        var query = db.Roads.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var pattern = $"%{q.Search.Trim()}%";
            query = query.Where(r => EF.Functions.Like(r.RoadCode, pattern) || EF.Functions.Like(r.Name, pattern));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(r => r.RoadCode)
            .Skip(q.Skip).Take(q.SafePageSize)
            .Select(ToDto)
            .ToListAsync();

        return new PagedResult<RoadDto>(items, total, q.SafePage, q.SafePageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoadDto>> Get(int id)
    {
        var road = await db.Roads.AsNoTracking().Where(r => r.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return road is null ? NotFound("Road", id) : road;
    }

    [HttpPost]
    public async Task<ActionResult<RoadDto>> Create(RoadInput input)
    {
        var errors = await ValidateAsync(input, id: null);
        if (!errors.IsValid) return Invalid(errors);

        var road = new Road { CreatedBy = CurrentUser, CreatedDate = DateTime.UtcNow };
        Apply(road, input);
        db.Roads.Add(road);
        await db.SaveChangesAsync();

        var dto = await db.Roads.AsNoTracking().Where(r => r.Id == road.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = road.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoadDto>> Update(int id, RoadInput input)
    {
        var road = await db.Roads.FindAsync(id);
        if (road is null) return NotFound("Road", id);

        var errors = await ValidateAsync(input, id);
        if (!errors.IsValid) return Invalid(errors);

        Apply(road, input);
        road.UpdatedBy = CurrentUser;
        road.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await db.Roads.AsNoTracking().Where(r => r.Id == id).Select(ToDto).FirstAsync();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var road = await db.Roads.FindAsync(id);
        if (road is null) return NotFound("Road", id);

        var sections = await db.RoadSections.CountAsync(s => s.RoadId == id);
        if (sections > 0)
            return Conflict($"Road {road.RoadCode} has {sections} section(s). Delete its sections first.");

        db.Roads.Remove(road);
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>The rules from RoadRules, plus the ones that need the database.</summary>
    private async Task<ValidationErrors> ValidateAsync(RoadInput input, int? id)
    {
        var errors = RoadRules.Validate(input);

        if (!errors.Has("roadCode"))
        {
            var code = RoadRules.NormalizeCode(input.RoadCode);
            if (await db.Roads.AnyAsync(r => r.RoadCode == code && r.Id != id))
                errors.Add("roadCode", $"Road ID {code} is already used by another road.");
        }

        if (!errors.Has("classificationId") && !await db.Classifications.AnyAsync(c => c.Id == input.ClassificationId))
            errors.Add("classificationId", "Choose a classification from the list.");

        return errors;
    }

    private static void Apply(Road road, RoadInput input)
    {
        road.RoadCode = RoadRules.NormalizeCode(input.RoadCode);
        road.Name = input.Name!.Trim();
        road.ClassificationId = input.ClassificationId;
    }

    // An expression (not a method) so EF Core turns it into SQL instead of loading whole rows.
    private static readonly System.Linq.Expressions.Expression<Func<Road, RoadDto>> ToDto = r => new RoadDto(
        r.Id, r.RoadCode, r.Name, r.ClassificationId, r.Classification!.Name, r.Sections.Count,
        r.CreatedBy, r.CreatedDate, r.UpdatedBy, r.UpdatedDate);
}
