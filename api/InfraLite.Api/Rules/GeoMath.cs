using InfraLite.Api.Models;

namespace InfraLite.Api.Rules;

/// <summary>
/// Distances on the earth's surface. Good to well under 1% for road-sized distances, which is
/// plenty for planning. The web app has the same formulas in web/src/utils/geo.ts.
/// </summary>
public static class GeoMath
{
    public const double EarthRadiusM = 6_371_000;

    /// <summary>Great-circle distance between two points, in metres (haversine formula).</summary>
    public static double DistanceM(GeoPoint a, GeoPoint b)
    {
        static double Rad(double deg) => deg * Math.PI / 180;

        var dLat = Rad(b.Lat - a.Lat);
        var dLng = Rad(b.Lng - a.Lng);
        var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(Rad(a.Lat)) * Math.Cos(Rad(b.Lat)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        return 2 * EarthRadiusM * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    /// <summary>Length of a line through the points in order, in metres. 0 for fewer than 2 points.</summary>
    public static double PathLengthM(IReadOnlyList<GeoPoint> path)
    {
        double total = 0;
        for (var i = 1; i < path.Count; i++)
            total += DistanceM(path[i - 1], path[i]);
        return total;
    }
}
