using InfraLite.Api.Models;
using InfraLite.Api.Rules;

namespace InfraLite.Tests;

public class GeoMathTests
{
    [Fact]
    public void One_degree_of_latitude_is_about_111_km()
    {
        var d = GeoMath.DistanceM(new GeoPoint(7, 125), new GeoPoint(8, 125));

        Assert.InRange(d, 111_100, 111_300);
    }

    [Fact]
    public void Distance_to_the_same_point_is_zero()
    {
        var p = new GeoPoint(7.0731, 125.6128);

        Assert.Equal(0, GeoMath.DistanceM(p, p), precision: 6);
    }

    [Fact]
    public void Distance_is_the_same_both_ways()
    {
        var a = new GeoPoint(7.0731, 125.6128);
        var b = new GeoPoint(8.4822, 124.6472);

        Assert.Equal(GeoMath.DistanceM(a, b), GeoMath.DistanceM(b, a), precision: 6);
    }

    [Fact]
    public void Path_length_adds_up_each_piece()
    {
        var a = new GeoPoint(7.00, 125.00);
        var b = new GeoPoint(7.01, 125.00);
        var c = new GeoPoint(7.01, 125.01);

        var expected = GeoMath.DistanceM(a, b) + GeoMath.DistanceM(b, c);

        Assert.Equal(expected, GeoMath.PathLengthM([a, b, c]), precision: 6);
    }

    [Fact]
    public void A_path_with_fewer_than_two_points_has_no_length()
    {
        Assert.Equal(0, GeoMath.PathLengthM([]));
        Assert.Equal(0, GeoMath.PathLengthM([new GeoPoint(7, 125)]));
    }

    // An L-shaped line: north 0.01°, then east 0.01°.
    private static readonly List<GeoPoint> L = [new(7.00, 125.00), new(7.01, 125.00), new(7.01, 125.01)];

    [Fact]
    public void Locate_a_point_on_a_corner()
    {
        var pos = GeoMath.Locate(L, new GeoPoint(7.01, 125.00));

        Assert.Equal(0, pos.DistanceM, precision: 3);
        Assert.Equal(GeoMath.DistanceM(L[0], L[1]), pos.ChainageM, precision: 3);
    }

    [Fact]
    public void Locate_a_point_beside_the_line_snaps_onto_it()
    {
        // About 110 m east of the middle of the first leg.
        var pos = GeoMath.Locate(L, new GeoPoint(7.005, 125.001));

        Assert.InRange(pos.DistanceM, 105, 115);
        Assert.InRange(pos.ChainageM, 550, 560);
        Assert.Equal(125.00, pos.Snapped.Lng, precision: 6);
    }

    [Fact]
    public void Locate_past_the_end_snaps_to_the_last_point()
    {
        var pos = GeoMath.Locate(L, new GeoPoint(7.01, 125.02));

        Assert.Equal(GeoMath.PathLengthM(L), pos.ChainageM, precision: 3);
        Assert.Equal(125.01, pos.Snapped.Lng, precision: 6);
    }
}
