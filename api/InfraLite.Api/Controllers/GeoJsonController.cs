using InfraLite.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InfraLite.Api.Controllers;

/// <summary>
/// The whole network as one GeoJSON FeatureCollection (https://geojson.org): road sections as
/// LineStrings and bridges as Points. Any GIS tool can read it (QGIS, geojson.io, Leaflet).
/// </summary>
[ApiController]
[Route("api/geojson")]
public class GeoJsonController(InfraLiteDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<object> Get()
    {
        var sections = await db.RoadSections.AsNoTracking()
            .OrderBy(s => s.SectionCode)
            .Select(s => new
            {
                Section = s,
                s.Road!.RoadCode,
                RoadName = s.Road!.Name,
                Classification = s.Road!.Classification!.Name,
                DeoName = s.Deo!.Name,
                RegionCode = s.Deo!.Region!.Code,
                BridgeCount = s.Bridges.Count,
            })
            .ToListAsync();

        var bridges = await db.Bridges.AsNoTracking()
            .OrderBy(b => b.BridgeCode)
            .Select(b => new
            {
                Bridge = b,
                b.RoadSection!.SectionCode,
                b.RoadSection!.Road!.RoadCode,
                Classification = b.RoadSection!.Road!.Classification!.Name,
            })
            .ToListAsync();

        // GeoJSON coordinates are [longitude, latitude]: the opposite order to Leaflet's [lat, lng].
        var sectionFeatures = sections.Select(r => new
        {
            type = "Feature",
            id = $"section-{r.Section.Id}",
            geometry = new
            {
                type = "LineString",
                coordinates = r.Section.Path.Select(p => new[] { p.Lng, p.Lat }),
            },
            properties = new Dictionary<string, object?>
            {
                ["kind"] = "section",
                ["id"] = r.Section.Id,
                ["sectionCode"] = r.Section.SectionCode,
                ["roadCode"] = r.RoadCode,
                ["roadName"] = r.RoadName,
                ["classification"] = r.Classification,
                ["deo"] = r.DeoName,
                ["region"] = "Region " + r.RegionCode,
                ["lengthM"] = r.Section.LengthM,
                ["bridgeCount"] = r.BridgeCount,
            },
        });

        var bridgeFeatures = bridges.Select(r => new
        {
            type = "Feature",
            id = $"bridge-{r.Bridge.Id}",
            geometry = new
            {
                type = "Point",
                coordinates = new[] { r.Bridge.Lng, r.Bridge.Lat },
            },
            properties = new Dictionary<string, object?>
            {
                ["kind"] = "bridge",
                ["id"] = r.Bridge.Id,
                ["bridgeCode"] = r.Bridge.BridgeCode,
                ["name"] = r.Bridge.Name,
                ["sectionCode"] = r.SectionCode,
                ["roadCode"] = r.RoadCode,
                ["classification"] = r.Classification,
                ["fromM"] = r.Bridge.FromM,
                ["lengthM"] = r.Bridge.LengthM,
                ["overallWidthM"] = r.Bridge.OverallWidthM,
                ["carriagewayM"] = r.Bridge.CarriagewayM,
            },
        });

        return new
        {
            type = "FeatureCollection",
            features = sectionFeatures.Cast<object>().Concat(bridgeFeatures),
        };
    }
}
