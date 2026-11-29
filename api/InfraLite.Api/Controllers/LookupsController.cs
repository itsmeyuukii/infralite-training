using InfraLite.Api.Data;
using InfraLite.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfraLite.Api.Controllers;

/// <summary>The dropdown values the web app needs, in one call.</summary>
[ApiController]
[Route("api/lookups")]
public class LookupsController(InfraLiteDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<LookupsDto> Get()
    {
        var classifications = await db.Classifications.OrderBy(c => c.Id)
            .Select(c => new OptionDto(c.Id, c.Name)).ToListAsync();

        var regions = await db.Regions.OrderBy(r => r.Id)
            .Select(r => new OptionDto(r.Id, "Region " + r.Code + " – " + r.Name)).ToListAsync();

        var deos = await db.Deos.OrderBy(d => d.RegionId).ThenBy(d => d.Name)
            .Select(d => new DeoOptionDto(d.Id, d.Name, d.RegionId, "Region " + d.Region!.Code)).ToListAsync();

        return new LookupsDto(classifications, regions, deos);
    }
}
