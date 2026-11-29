using System.Text.RegularExpressions;
using InfraLite.Api.Dtos;
using InfraLite.Api.Models;

namespace InfraLite.Api.Rules;

/// <summary>
/// Rules a bridge must pass. They need the bridge's section (its length and line), which the
/// controller loads and passes in, so the rules themselves need no database and are unit tested.
/// </summary>
public static partial class BridgeRules
{
    public const int CodeMin = 3;
    public const int CodeMax = 20;
    public const int NameMax = 200;

    /// <summary>A bridge must sit on its section's line, give or take this many metres.</summary>
    public const double MaxDistanceFromLineM = 50;

    [GeneratedRegex("^[A-Z0-9-]+$")]
    private static partial Regex CodePattern();

    public static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    /// <param name="section">The section the bridge is on, or null if it was not found.</param>
    public static ValidationErrors Validate(BridgeInput input, RoadSection? section)
    {
        var errors = new ValidationErrors();

        var code = NormalizeCode(input.BridgeCode);
        if (code.Length == 0)
            errors.Add("bridgeCode", "Enter a Bridge ID.");
        else if (code.Length < CodeMin || code.Length > CodeMax)
            errors.Add("bridgeCode", $"Bridge ID must be {CodeMin} to {CodeMax} characters.");
        else if (!CodePattern().IsMatch(code))
            errors.Add("bridgeCode", "Bridge ID can only use letters, numbers and dashes.");

        var name = (input.Name ?? string.Empty).Trim();
        if (name.Length == 0)
            errors.Add("name", "Enter a bridge name.");
        else if (name.Length > NameMax)
            errors.Add("name", $"Bridge name must be at most {NameMax} characters.");

        if (input.RoadSectionId <= 0)
            errors.Add("roadSectionId", "Choose the section this bridge is on.");
        else if (section is null)
            errors.Add("roadSectionId", "Choose a section from the list.");

        if (input.FromM is null)
            errors.Add("fromM", "Enter the From (chainage) in metres.");
        else if (input.FromM < 0)
            errors.Add("fromM", "From can't be negative.");

        if (input.LengthM is null)
            errors.Add("lengthM", "Enter the bridge length in metres.");
        else if (input.LengthM <= 0)
            errors.Add("lengthM", "Length must be more than 0.");

        if (input.OverallWidthM is null)
            errors.Add("overallWidthM", "Enter the overall width in metres.");
        else if (input.OverallWidthM <= 0)
            errors.Add("overallWidthM", "Overall width must be more than 0.");

        if (input.CarriagewayM is not null)
        {
            if (input.CarriagewayM <= 0)
                errors.Add("carriagewayM", "Carriageway must be more than 0, or leave it empty.");
            else if (input.OverallWidthM is > 0 && input.CarriagewayM > input.OverallWidthM)
                errors.Add("carriagewayM", "Carriageway can't be wider than the overall width.");
        }

        if (input.Lat is null || input.Lng is null)
            errors.Add("location", "Place the bridge on the map.");
        else if (!SectionRules.InPhilippines(input.Lat.Value, input.Lng.Value))
            errors.Add("location", "The bridge must be inside the Philippines.");

        if (section is null) return errors;

        // The bridge must fit inside its section...
        if (input.FromM is >= 0 && input.FromM > section.LengthM)
            errors.Add("fromM", $"From is past the end of section {section.SectionCode} ({section.LengthM:N1} m).");
        else if (input.FromM is >= 0 && input.LengthM is > 0 && input.FromM + input.LengthM > section.LengthM)
            errors.Add("lengthM", $"The bridge would end at {input.FromM + input.LengthM:N1} m, past the end of section {section.SectionCode} ({section.LengthM:N1} m).");

        // ...and sit on its line.
        if (!errors.Has("location") && section.Path.Count > 0)
        {
            var position = GeoMath.Locate(section.Path, new GeoPoint(input.Lat!.Value, input.Lng!.Value));
            if (position.DistanceM > MaxDistanceFromLineM)
                errors.Add("location", $"The bridge is {position.DistanceM:N0} m from section {section.SectionCode}. Place it on the line (within {MaxDistanceFromLineM:N0} m).");
        }

        return errors;
    }
}
