using InfraLite.Api.Dtos;
using InfraLite.Api.Models;
using InfraLite.Api.Rules;

namespace InfraLite.Tests;

public class BridgeRulesTests
{
    // A straight north-south section about 1,112 m long.
    private static readonly RoadSection Section = MakeSection();

    private static RoadSection MakeSection()
    {
        var path = new List<GeoPoint> { new(7.000, 125.000), new(7.010, 125.000) };
        return new RoadSection { Id = 1, SectionCode = "MN-R100-S01", Path = path, LengthM = GeoMath.PathLengthM(path) };
    }

    private static BridgeInput Valid() => new()
    {
        BridgeCode = "MN-B100",
        Name = "Test Bridge",
        RoadSectionId = 1,
        FromM = 500,
        LengthM = 60,
        OverallWidthM = 10,
        CarriagewayM = 7.3,
        Lat = 7.0045,
        Lng = 125.000,
    };

    [Fact]
    public void A_bridge_on_its_section_passes()
    {
        Assert.True(BridgeRules.Validate(Valid(), Section).IsValid);
    }

    [Fact]
    public void A_bridge_must_end_inside_its_section()
    {
        var input = Valid();
        input.FromM = 1_100;
        input.LengthM = 60;

        var message = Assert.Single(BridgeRules.Validate(input, Section).For("lengthM"));
        Assert.Contains("past the end of section MN-R100-S01", message);
    }

    [Fact]
    public void From_past_the_end_is_reported_on_From()
    {
        var input = Valid();
        input.FromM = 5_000;

        Assert.True(BridgeRules.Validate(input, Section).Has("fromM"));
    }

    [Fact]
    public void A_bridge_ending_exactly_at_the_end_of_the_section_passes()
    {
        var input = Valid();
        input.FromM = Section.LengthM - 60;
        input.LengthM = 60;
        input.Lat = 7.0095;

        Assert.True(BridgeRules.Validate(input, Section).IsValid);
    }

    [Fact]
    public void A_bridge_far_from_the_line_is_refused()
    {
        var input = Valid();
        input.Lng = 125.002; // about 220 m east of the line

        Assert.Contains("from section MN-R100-S01", Assert.Single(BridgeRules.Validate(input, Section).For("location")));
    }

    [Fact]
    public void A_bridge_must_be_placed_on_the_map()
    {
        var input = Valid();
        input.Lat = null;

        Assert.Equal("Place the bridge on the map.", Assert.Single(BridgeRules.Validate(input, Section).For("location")));
    }

    [Fact]
    public void Carriageway_cannot_be_wider_than_the_bridge()
    {
        var input = Valid();
        input.CarriagewayM = 12;
        input.OverallWidthM = 10;

        Assert.True(BridgeRules.Validate(input, Section).Has("carriagewayM"));
    }

    [Fact]
    public void Carriageway_is_optional()
    {
        var input = Valid();
        input.CarriagewayM = null;

        Assert.True(BridgeRules.Validate(input, Section).IsValid);
    }

    [Fact]
    public void Empty_numbers_get_their_own_messages()
    {
        var errors = BridgeRules.Validate(new BridgeInput { RoadSectionId = 1 }, Section);

        Assert.True(errors.Has("fromM"));
        Assert.True(errors.Has("lengthM"));
        Assert.True(errors.Has("overallWidthM"));
        Assert.True(errors.Has("location"));
    }

    [Fact]
    public void An_unknown_section_is_reported_on_the_section_field()
    {
        Assert.Equal("Choose a section from the list.", Assert.Single(BridgeRules.Validate(Valid(), section: null).For("roadSectionId")));
    }
}
