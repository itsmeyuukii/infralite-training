using InfraLite.Api.Dtos;
using InfraLite.Api.Rules;

namespace InfraLite.Tests;

public class RoadRulesTests
{
    private static RoadInput Valid() => new() { RoadCode = "MN-R100", Name = "Test Road", ClassificationId = 1 };

    [Fact]
    public void A_complete_road_passes()
    {
        Assert.True(RoadRules.Validate(Valid()).IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Road_ID_is_required(string? code)
    {
        var input = Valid();
        input.RoadCode = code;

        var errors = RoadRules.Validate(input);

        Assert.Equal("Enter a Road ID.", Assert.Single(errors.For("roadCode")));
    }

    [Theory]
    [InlineData("AB")]                          // too short
    [InlineData("MN-R0000000000000000001")]     // too long
    public void Road_ID_length_is_checked(string code)
    {
        var input = Valid();
        input.RoadCode = code;

        Assert.True(RoadRules.Validate(input).Has("roadCode"));
    }

    [Theory]
    [InlineData("MN R001")]
    [InlineData("MN_R001")]
    [InlineData("MN/R001")]
    public void Road_ID_allows_only_letters_numbers_and_dashes(string code)
    {
        var input = Valid();
        input.RoadCode = code;

        Assert.Equal("Road ID can only use letters, numbers and dashes.", Assert.Single(RoadRules.Validate(input).For("roadCode")));
    }

    [Fact]
    public void Road_ID_is_trimmed_and_capitalised()
    {
        Assert.Equal("MN-R001", RoadRules.NormalizeCode("  mn-r001 "));
    }

    [Fact]
    public void Name_is_required_and_limited()
    {
        var missing = Valid();
        missing.Name = " ";
        var tooLong = Valid();
        tooLong.Name = new string('x', RoadRules.NameMax + 1);

        Assert.True(RoadRules.Validate(missing).Has("name"));
        Assert.True(RoadRules.Validate(tooLong).Has("name"));
    }

    [Fact]
    public void Classification_is_required()
    {
        var input = Valid();
        input.ClassificationId = 0;

        Assert.True(RoadRules.Validate(input).Has("classificationId"));
    }

    [Fact]
    public void Every_problem_is_reported_at_once()
    {
        var errors = RoadRules.Validate(new RoadInput());

        Assert.True(errors.Has("roadCode"));
        Assert.True(errors.Has("name"));
        Assert.True(errors.Has("classificationId"));
    }
}
