using InfraLite.Api.Data;
using InfraLite.Api.Dtos;
using InfraLite.Api.Models;
using InfraLite.Api.Rules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfraLite.Api.Controllers;

[Route("api/bridges")]
public class BridgesController(InfraLiteDbContext db) : InfraControllerBase
{
    /// <summary>GET /api/bridges?search=&amp;roadSectionId=&amp;page=&amp;pageSize=. Searches Bridge ID, name, section and road.</summary>
    [HttpGet]
    public async Task<PagedResult<BridgeDto>> List([FromQuery] BridgeListQuery q)
    {
        var query = db.Bridges.AsNoTracking();

        if (q.RoadSectionId is int sectionId)
            query = query.Where(b => b.RoadSectionId == sectionId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var pattern = $"%{q.Search.Trim()}%";
            query = query.Where(b =>
                EF.Functions.Like(b.BridgeCode, pattern) ||
                EF.Functions.Like(b.Name, pattern) ||
                EF.Functions.Like(b.RoadSection!.SectionCode, pattern) ||
                EF.Functions.Like(b.RoadSection!.Road!.RoadCode, pattern));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(b => b.BridgeCode)
            .Skip(q.Skip).Take(q.SafePageSize)
            .Select(ToDto)
            .ToListAsync();

        return new PagedResult<BridgeDto>(items, total, q.SafePage, q.SafePageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BridgeDto>> Get(int id)
    {
        var bridge = await db.Bridges.AsNoTracking().Where(b => b.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return bridge is null ? NotFound("Bridge", id) : bridge;
    }

    [HttpPost]
    public async Task<ActionResult<BridgeDto>> Create(BridgeInput input)
    {
        var errors = await ValidateAsync(input, id: null);
        if (!errors.IsValid) return Invalid(errors);

        var bridge = new Bridge { CreatedBy = CurrentUser, CreatedDate = DateTime.UtcNow };
        Apply(bridge, input);
        db.Bridges.Add(bridge);
        await db.SaveChangesAsync();

        var dto = await db.Bridges.AsNoTracking().Where(b => b.Id == bridge.Id).Select(ToDto).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = bridge.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BridgeDto>> Update(int id, BridgeInput input)
    {
        var bridge = await db.Bridges.FindAsync(id);
        if (bridge is null) return NotFound("Bridge", id);

        var errors = await ValidateAsync(input, id);
        if (!errors.IsValid) return Invalid(errors);

        Apply(bridge, input);
        bridge.UpdatedBy = CurrentUser;
        bridge.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await db.Bridges.AsNoTracking().Where(b => b.Id == id).Select(ToDto).FirstAsync();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var bridge = await db.Bridges.FindAsync(id);
        if (bridge is null) return NotFound("Bridge", id);

        db.Bridges.Remove(bridge);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<ValidationErrors> ValidateAsync(BridgeInput input, int? id)
    {
        var section = input.RoadSectionId > 0
            ? await db.RoadSections.AsNoTracking().FirstOrDefaultAsync(s => s.Id == input.RoadSectionId)
            : null;

        var errors = BridgeRules.Validate(input, section);

        if (!errors.Has("bridgeCode"))
        {
            var code = BridgeRules.NormalizeCode(input.BridgeCode);
            if (await db.Bridges.AnyAsync(b => b.BridgeCode == code && b.Id != id))
                errors.Add("bridgeCode", $"Bridge ID {code} is already used by another bridge.");
        }

        return errors;
    }

    private static void Apply(Bridge bridge, BridgeInput input)
    {
        bridge.BridgeCode = BridgeRules.NormalizeCode(input.BridgeCode);
        bridge.Name = input.Name!.Trim();
        bridge.RoadSectionId = input.RoadSectionId;
        bridge.FromM = Math.Round(input.FromM!.Value, 1);
        bridge.LengthM = input.LengthM!.Value;
        bridge.CarriagewayM = input.CarriagewayM;
        bridge.OverallWidthM = input.OverallWidthM!.Value;
        bridge.Lat = input.Lat!.Value;
        bridge.Lng = input.Lng!.Value;
    }

    private static readonly System.Linq.Expressions.Expression<Func<Bridge, BridgeDto>> ToDto = b => new BridgeDto(
        b.Id, b.BridgeCode, b.Name, b.RoadSectionId, b.RoadSection!.SectionCode, b.RoadSection!.Road!.RoadCode,
        b.RoadSection!.LengthM, b.FromM, b.LengthM, b.CarriagewayM, b.OverallWidthM, b.Lat, b.Lng,
        b.CreatedBy, b.CreatedDate, b.UpdatedBy, b.UpdatedDate);
}
