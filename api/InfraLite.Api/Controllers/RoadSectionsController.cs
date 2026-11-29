using InfraLite.Api.Data;
using InfraLite.Api.Dtos;
using InfraLite.Api.Models;
using InfraLite.Api.Rules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfraLite.Api.Controllers;

[Route("api/road-sections")]
public class RoadSectionsController(InfraLiteDbContext db) : InfraControllerBase
{
    /// <summary>GET /api/road-sections?search=&amp;roadId=&amp;page=&amp;pageSize=. Searches Section ID, road and DEO.</summary>
    [HttpGet]
    public async Task<PagedResult<SectionDto>> List([FromQuery] SectionListQuery q)
    {
        var query = db.RoadSections.AsNoTracking();

        if (q.RoadId is int roadId)
            query = query.Where(s => s.RoadId == roadId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var pattern = $"%{q.Search.Trim()}%";
            query = query.Where(s =>
                EF.Functions.Like(s.SectionCode, pattern) ||
                EF.Functions.Like(s.Road!.RoadCode, pattern) ||
                EF.Functions.Like(s.Road!.Name, pattern) ||
                EF.Functions.Like(s.Deo!.Name, pattern));
        }

        var total = await query.CountAsync();
        var rows = await Rows(query.OrderBy(s => s.SectionCode).Skip(q.Skip).Take(q.SafePageSize));
        return new PagedResult<SectionDto>(rows, total, q.SafePage, q.SafePageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SectionDto>> Get(int id)
    {
        var rows = await Rows(db.RoadSections.AsNoTracking().Where(s => s.Id == id));
        return rows.Count == 0 ? NotFound("Road section", id) : rows[0];
    }

    [HttpPost]
    public async Task<ActionResult<SectionDto>> Create(SectionInput input)
    {
        var errors = await ValidateAsync(input, section: null);
        if (!errors.IsValid) return Invalid(errors);

        var section = new RoadSection { CreatedBy = CurrentUser, CreatedDate = DateTime.UtcNow };
        Apply(section, input);
        db.RoadSections.Add(section);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = section.Id }, (await Get(section.Id)).Value);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SectionDto>> Update(int id, SectionInput input)
    {
        var section = await db.RoadSections.FindAsync(id);
        if (section is null) return NotFound("Road section", id);

        var errors = await ValidateAsync(input, section);
        if (!errors.IsValid) return Invalid(errors);

        Apply(section, input);
        section.UpdatedBy = CurrentUser;
        section.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await Get(id);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var section = await db.RoadSections.FindAsync(id);
        if (section is null) return NotFound("Road section", id);

        var bridges = await db.Bridges.CountAsync(b => b.RoadSectionId == id);
        if (bridges > 0)
            return Conflict($"Section {section.SectionCode} has {bridges} bridge(s). Delete its bridges first.");

        db.RoadSections.Remove(section);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<ValidationErrors> ValidateAsync(SectionInput input, RoadSection? section)
    {
        var errors = SectionRules.Validate(input);
        var id = section?.Id;

        if (!errors.Has("sectionCode"))
        {
            var code = SectionRules.NormalizeCode(input.SectionCode);
            if (await db.RoadSections.AnyAsync(s => s.SectionCode == code && s.Id != id))
                errors.Add("sectionCode", $"Section ID {code} is already used by another section.");
        }

        if (!errors.Has("roadId") && !await db.Roads.AnyAsync(r => r.Id == input.RoadId))
            errors.Add("roadId", "Choose a road from the list.");

        if (!errors.Has("deoId") && !await db.Deos.AnyAsync(d => d.Id == input.DeoId))
            errors.Add("deoId", "Choose a DEO from the list.");

        // A shorter line must still reach the end of every bridge already on this section.
        if (section is not null && !errors.Has("path"))
        {
            var newLength = GeoMath.PathLengthM(SectionRules.ToPath(input.Path));
            var furthest = await db.Bridges.Where(b => b.RoadSectionId == section.Id)
                .OrderByDescending(b => b.FromM + b.LengthM)
                .Select(b => new { b.BridgeCode, End = b.FromM + b.LengthM })
                .FirstOrDefaultAsync();
            if (furthest is not null && newLength < furthest.End)
                errors.Add("path", $"The line is {newLength:N1} m, but bridge {furthest.BridgeCode} ends at {furthest.End:N1} m. Make the line longer or move the bridge first.");
        }

        return errors;
    }

    private static void Apply(RoadSection section, SectionInput input)
    {
        section.SectionCode = SectionRules.NormalizeCode(input.SectionCode);
        section.RoadId = input.RoadId;
        section.DeoId = input.DeoId;
        section.Path = SectionRules.ToPath(input.Path);
        // The length always comes from the line, never from the browser.
        section.LengthM = Math.Round(GeoMath.PathLengthM(section.Path), 1);
    }

    /// <summary>Loads the sections with their road, DEO and bridge count, then shapes them as DTOs.</summary>
    private static async Task<List<SectionDto>> Rows(IQueryable<RoadSection> query)
    {
        var rows = await query.Select(s => new
        {
            Section = s,
            s.Road!.RoadCode,
            RoadName = s.Road!.Name,
            DeoName = s.Deo!.Name,
            RegionCode = s.Deo!.Region!.Code,
            BridgeCount = s.Bridges.Count,
        }).ToListAsync();

        return rows.Select(r => new SectionDto(
            r.Section.Id, r.Section.SectionCode, r.Section.RoadId, r.RoadCode, r.RoadName,
            r.Section.DeoId, r.DeoName, "Region " + r.RegionCode, r.Section.LengthM,
            r.Section.Path.Select(p => new GeoPointDto(p.Lat, p.Lng)).ToList(),
            r.BridgeCount, r.Section.CreatedBy, r.Section.CreatedDate, r.Section.UpdatedBy, r.Section.UpdatedDate)).ToList();
    }
}
