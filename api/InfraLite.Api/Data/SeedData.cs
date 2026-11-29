using InfraLite.Api.Models;
using InfraLite.Api.Rules;

namespace InfraLite.Api.Data;

/// <summary>
/// Lookup values and a small made-up road network in Mindanao. Runs once, on an empty database.
/// The names and lines are sample data for training, not real DPWH records.
/// </summary>
public static class SeedData
{
    public const string SeedUser = "seed";

    public static void Run(InfraLiteDbContext db)
    {
        if (db.Classifications.Any()) return;

        var primary = new Classification { Name = "National Primary" };
        var secondary = new Classification { Name = "National Secondary" };
        var tertiary = new Classification { Name = "National Tertiary" };
        db.Classifications.AddRange(primary, secondary, tertiary);

        Region R(string code, string name) => new() { Code = code, Name = name };
        var r9 = R("IX", "Zamboanga Peninsula");
        var r10 = R("X", "Northern Mindanao");
        var r11 = R("XI", "Davao Region");
        var r12 = R("XII", "SOCCSKSARGEN");
        var r13 = R("XIII", "Caraga");
        db.Regions.AddRange(r9, r10, r11, r12, r13);

        Deo D(Region r, string name) => new() { Region = r, Name = name };
        var zamboangaCity = D(r9, "Zamboanga City DEO");
        var zds1 = D(r9, "Zamboanga del Sur 1st DEO");
        var cdo = D(r10, "Cagayan de Oro City DEO");
        var bukidnon1 = D(r10, "Bukidnon 1st DEO");
        var davaoCity = D(r11, "Davao City DEO");
        var davaoNorte = D(r11, "Davao del Norte DEO");
        var gensan = D(r12, "General Santos City DEO");
        var sc1 = D(r12, "South Cotabato 1st DEO");
        var agusanNorte = D(r13, "Agusan del Norte DEO");
        var surigaoNorte = D(r13, "Surigao del Norte DEO");
        db.Deos.AddRange(zamboangaCity, zds1, cdo, bukidnon1, davaoCity, davaoNorte, gensan, sc1, agusanNorte, surigaoNorte);

        var now = DateTime.UtcNow;

        Road Road(string code, string name, Classification c) =>
            new() { RoadCode = code, Name = name, Classification = c, CreatedBy = SeedUser, CreatedDate = now };

        RoadSection Section(Road road, string code, Deo deo, params (double lat, double lng)[] pts)
        {
            var path = pts.Select(p => new GeoPoint(p.lat, p.lng)).ToList();
            var s = new RoadSection
            {
                Road = road, SectionCode = code, Deo = deo, Path = path,
                LengthM = Math.Round(GeoMath.PathLengthM(path), 1),
                CreatedBy = SeedUser, CreatedDate = now,
            };
            road.Sections.Add(s);
            return s;
        }

        // Places a bridge at one of the section's points; its chainage is the length up to that point.
        void Bridge(RoadSection s, int atPoint, string code, string name, double lengthM, double widthM, double? carriagewayM)
        {
            var at = s.Path[atPoint];
            s.Bridges.Add(new Bridge
            {
                BridgeCode = code, Name = name,
                FromM = Math.Round(GeoMath.PathLengthM(s.Path.Take(atPoint + 1).ToList()), 1),
                LengthM = lengthM, OverallWidthM = widthM, CarriagewayM = carriagewayM,
                Lat = at.Lat, Lng = at.Lng,
                CreatedBy = SeedUser, CreatedDate = now,
            });
        }

        var r001 = Road("MN-R001", "Davao–Calinan Sample Road", primary);
        var s0101 = Section(r001, "MN-R001-S01", davaoCity, (7.0731, 125.6128), (7.0835, 125.5960), (7.0960, 125.5800), (7.1150, 125.5500));
        var s0102 = Section(r001, "MN-R001-S02", davaoCity, (7.1150, 125.5500), (7.1350, 125.5200), (7.1600, 125.4900), (7.1880, 125.4520));
        Bridge(s0101, 2, "MN-B001", "Matina Sample Bridge", 60, 10.0, 7.3);
        Bridge(s0102, 1, "MN-B002", "Talomo Sample Bridge", 85, 10.0, 7.3);

        var r002 = Road("MN-R002", "Cagayan de Oro–Tagoloan Sample Road", primary);
        // Follows the coast road east through Cugman, Agusan and Bugo, staying out of Macajalar Bay.
        var s0201 = Section(r002, "MN-R002-S01", cdo, (8.4822, 124.6472), (8.4760, 124.6700), (8.4679, 124.6986), (8.4800, 124.7250), (8.4911, 124.7380), (8.5157, 124.7550), (8.5350, 124.7600));
        Bridge(s0201, 2, "MN-B003", "Cugman Sample Bridge", 120, 12.0, 8.0);

        var r003 = Road("MN-R003", "General Santos–Koronadal Sample Road", secondary);
        var s0301 = Section(r003, "MN-R003-S01", gensan, (6.1164, 125.1716), (6.1700, 125.1350), (6.2300, 125.0900));
        Section(r003, "MN-R003-S02", sc1, (6.2300, 125.0900), (6.3000, 125.0300), (6.3600, 124.9700), (6.5008, 124.8469));
        Bridge(s0301, 1, "MN-B004", "Silway Sample Bridge", 45, 9.0, 6.7);

        var r004 = Road("MN-R004", "Butuan–Buenavista Sample Road", secondary);
        var s0401 = Section(r004, "MN-R004-S01", agusanNorte, (8.9475, 125.5406), (8.9540, 125.5100), (8.9600, 125.4800), (8.9770, 125.4080));
        Bridge(s0401, 1, "MN-B005", "Agusan River Sample Bridge", 250, 12.0, 8.0);

        var r005 = Road("MN-R005", "Zamboanga–Ayala Sample Road", tertiary);
        Section(r005, "MN-R005-S01", zamboangaCity, (6.9214, 122.0790), (6.9330, 122.0550), (6.9450, 122.0300), (6.9580, 121.9580));

        // A road with no sections yet, so the "delete a road" exercise has something it can delete.
        var r006 = Road("MN-R006", "Malaybalay Bypass Sample Road", tertiary);

        db.Roads.AddRange(r001, r002, r003, r004, r005, r006);
        db.SaveChanges();
    }
}
