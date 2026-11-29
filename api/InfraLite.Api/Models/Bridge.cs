namespace InfraLite.Api.Models;

/// <summary>A bridge on a road section, shown as a point on the map.</summary>
public class Bridge : AuditedEntity
{
    public int Id { get; set; }

    /// <summary>The Bridge ID people type and see, e.g. MN-B001.</summary>
    public string BridgeCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int RoadSectionId { get; set; }
    public RoadSection? RoadSection { get; set; }

    /// <summary>Chainage: metres from the start of the section to the start of the bridge.</summary>
    public double FromM { get; set; }

    public double LengthM { get; set; }
    public double? CarriagewayM { get; set; }
    public double OverallWidthM { get; set; }

    public double Lat { get; set; }
    public double Lng { get; set; }
}
