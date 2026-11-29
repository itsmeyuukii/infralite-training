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
}
