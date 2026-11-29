using System.Text.RegularExpressions;
using InfraLite.Api.Dtos;
using InfraLite.Api.Models;

namespace InfraLite.Api.Rules;

/// <summary>Rules a road section must pass that need no database.</summary>
public static partial class SectionRules
{
    public const int CodeMin = 3;
    public const int CodeMax = 30;
    public const int MaxPoints = 500;

    // A box around the Philippines. A point outside it is almost always a slip (e.g. lat and lng swapped).
    public const double MinLat = 4.2, MaxLat = 21.5, MinLng = 116.0, MaxLng = 127.0;

    [GeneratedRegex("^[A-Z0-9-]+$")]
    private static partial Regex CodePattern();

    public static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    public static bool InPhilippines(double lat, double lng) =>
        lat >= MinLat && lat <= MaxLat && lng >= MinLng && lng <= MaxLng;

    public static List<GeoPoint> ToPath(IEnumerable<GeoPointDto>? points) =>
        (points ?? Enumerable.Empty<GeoPointDto>()).Select(p => new GeoPoint(p.Lat, p.Lng)).ToList();

    public static ValidationErrors Validate(SectionInput input)
    {
        var errors = new ValidationErrors();

        var code = NormalizeCode(input.SectionCode);
        if (code.Length == 0)
            errors.Add("sectionCode", "Enter a Section ID.");
        else if (code.Length < CodeMin || code.Length > CodeMax)
            errors.Add("sectionCode", $"Section ID must be {CodeMin} to {CodeMax} characters.");
        else if (!CodePattern().IsMatch(code))
            errors.Add("sectionCode", "Section ID can only use letters, numbers and dashes.");

        if (input.RoadId <= 0)
            errors.Add("roadId", "Choose the road this section belongs to.");

        if (input.DeoId <= 0)
            errors.Add("deoId", "Choose the DEO that handles this section.");

        var path = input.Path ?? new List<GeoPointDto>();
        if (path.Count < 2)
            errors.Add("path", "Draw the section on the map: click at least 2 points.");
        else if (path.Count > MaxPoints)
            errors.Add("path", $"A section can have at most {MaxPoints} points.");
        else if (path.Any(p => !InPhilippines(p.Lat, p.Lng)))
            errors.Add("path", "Every point must be inside the Philippines.");
        else if (GeoMath.PathLengthM(ToPath(path)) < 1)
            errors.Add("path", "The line has no length. Click points in different places.");

        return errors;
    }
}
