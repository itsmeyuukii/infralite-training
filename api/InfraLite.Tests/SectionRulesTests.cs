using InfraLite.Api.Dtos;
using InfraLite.Api.Rules;

namespace InfraLite.Tests;

public class SectionRulesTests
{
    private static SectionInput Valid() => new()
    {
        SectionCode = "MN-R100-S01",
        RoadId = 1,
        DeoId = 1,
        Path = [new(7.0731, 125.6128), new(7.0835, 125.5960)],
    };

    [Fact]
    public void A_complete_section_passes()
    {
        Assert.True(SectionRules.Validate(Valid()).IsValid);
    }

    [Fact]
    public void A_line_needs_at_least_two_points()
    {
        var input = Valid();
        input.Path = [new(7.0731, 125.6128)];

        Assert.Equal("Draw the section on the map: click at least 2 points.", Assert.Single(SectionRules.Validate(input).For("path")));
    }

    [Fact]
    public void A_missing_path_is_reported_the_same_way()
    {
        var input = Valid();
        input.Path = null;

        Assert.True(SectionRules.Validate(input).Has("path"));
    }

    [Fact]
    public void Points_outside_the_Philippines_are_refused()
    {
        var input = Valid();
        input.Path = [new(125.6128, 7.0731), new(125.5960, 7.0835)]; // lat and lng swapped

        Assert.Equal("Every point must be inside the Philippines.", Assert.Single(SectionRules.Validate(input).For("path")));
    }

    [Fact]
    public void A_line_with_no_length_is_refused()
    {
        var input = Valid();
        input.Path = [new(7.0731, 125.6128), new(7.0731, 125.6128)];

        Assert.True(SectionRules.Validate(input).Has("path"));
    }

    [Fact]
    public void Road_and_DEO_are_required()
    {
        var input = Valid();
        input.RoadId = 0;
        input.DeoId = 0;

        var errors = SectionRules.Validate(input);

        Assert.True(errors.Has("roadId"));
        Assert.True(errors.Has("deoId"));
    }

    [Fact]
    public void Section_ID_follows_the_same_format_as_Road_ID()
    {
        var input = Valid();
        input.SectionCode = "MN R100 S01";

        Assert.True(SectionRules.Validate(input).Has("sectionCode"));
    }
}
