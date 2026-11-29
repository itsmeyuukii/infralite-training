namespace InfraLite.Api.Models;

/// <summary>A section of a road, handled by one DEO, drawn as a line on the map.</summary>
public class RoadSection : AuditedEntity
{
    public int Id { get; set; }

    /// <summary>The Section ID people type and see, e.g. MN-R001-S01.</summary>
    public string SectionCode { get; set; } = string.Empty;

    public int RoadId { get; set; }
    public Road? Road { get; set; }

    public int DeoId { get; set; }
    public Deo? Deo { get; set; }

    /// <summary>Length in metres. The API computes it from <see cref="Path"/>; it is never typed in.</summary>
    public double LengthM { get; set; }

    /// <summary>The line on the map, in drawing order. Saved as a JSON column.</summary>
    public List<GeoPoint> Path { get; set; } = new();

    public List<Bridge> Bridges { get; set; } = new();
}
