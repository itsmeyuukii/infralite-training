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

    /// <summary>Where a point sits relative to a line.</summary>
    /// <param name="DistanceM">How far the point is from the nearest spot on the line, in metres.</param>
    /// <param name="ChainageM">How far along the line that nearest spot is, from the first point, in metres.</param>
    /// <param name="Snapped">The nearest spot on the line itself.</param>
    public record PathPosition(double DistanceM, double ChainageM, GeoPoint Snapped);

    /// <summary>
    /// Finds the nearest spot on the line to <paramref name="point"/>. Each piece of the line is
    /// treated as flat around the point, which is accurate enough over a few kilometres.
    /// The web app's snapToPath (web/src/utils/geo.ts) is the same algorithm.
    /// </summary>
    public static PathPosition Locate(IReadOnlyList<GeoPoint> path, GeoPoint point)
    {
        if (path.Count == 0) throw new ArgumentException("The line has no points.", nameof(path));
        if (path.Count == 1) return new PathPosition(DistanceM(path[0], point), 0, path[0]);

        // Metres east (x) and north (y) of the point.
        var mPerDegLat = Math.PI / 180 * EarthRadiusM;
        var mPerDegLng = mPerDegLat * Math.Cos(point.Lat * Math.PI / 180);
        (double X, double Y) Xy(GeoPoint g) => ((g.Lng - point.Lng) * mPerDegLng, (g.Lat - point.Lat) * mPerDegLat);

        PathPosition? best = null;
        double along = 0;
        for (var i = 1; i < path.Count; i++)
        {
            var (a, b) = (path[i - 1], path[i]);
            var (ax, ay) = Xy(a);
            var (bx, by) = Xy(b);
            var (dx, dy) = (bx - ax, by - ay);
            var lengthSq = dx * dx + dy * dy;

            // t = how far along this piece (0 = at a, 1 = at b) the nearest spot is.
            var t = lengthSq == 0 ? 0 : Math.Clamp(-(ax * dx + ay * dy) / lengthSq, 0, 1);
            var distance = Math.Sqrt(Math.Pow(ax + t * dx, 2) + Math.Pow(ay + t * dy, 2));
            var pieceLength = DistanceM(a, b);

            if (best is null || distance < best.DistanceM)
                best = new PathPosition(distance, along + t * pieceLength,
                    new GeoPoint(a.Lat + t * (b.Lat - a.Lat), a.Lng + t * (b.Lng - a.Lng)));

            along += pieceLength;
        }
        return best!;
    }
}
