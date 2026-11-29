using System.Text.RegularExpressions;
using InfraLite.Api.Dtos;

namespace InfraLite.Api.Rules;

/// <summary>
/// Rules a road must pass that need no database. The rules that do (Road ID is unique,
/// the classification exists) are in RoadsController.
/// </summary>
public static partial class RoadRules
{
    public const int CodeMin = 3;
    public const int CodeMax = 20;
    public const int NameMax = 200;

    [GeneratedRegex("^[A-Z0-9-]+$")]
    private static partial Regex CodePattern();

    /// <summary>Road IDs are kept trimmed and in capitals, so "mn-r001 " and "MN-R001" are the same ID.</summary>
    public static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    public static ValidationErrors Validate(RoadInput input)
    {
        var errors = new ValidationErrors();

        var code = NormalizeCode(input.RoadCode);
        if (code.Length == 0)
            errors.Add("roadCode", "Enter a Road ID.");
        else if (code.Length < CodeMin || code.Length > CodeMax)
            errors.Add("roadCode", $"Road ID must be {CodeMin} to {CodeMax} characters.");
        else if (!CodePattern().IsMatch(code))
            errors.Add("roadCode", "Road ID can only use letters, numbers and dashes.");

        var name = (input.Name ?? string.Empty).Trim();
        if (name.Length == 0)
            errors.Add("name", "Enter a road name.");
        else if (name.Length > NameMax)
            errors.Add("name", $"Road name must be at most {NameMax} characters.");

        if (input.ClassificationId <= 0)
            errors.Add("classificationId", "Choose a classification.");

        return errors;
    }
}
