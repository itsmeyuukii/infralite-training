namespace InfraLite.Api.Dtos;

/// <summary>A bridge as the API sends it, with enough of its section to show where it is.</summary>
public record BridgeDto(
    int Id,
    string BridgeCode,
    string Name,
    int RoadSectionId,
    string SectionCode,
    string RoadCode,
    double SectionLengthM,
    double FromM,
    double LengthM,
    double? CarriagewayM,
    double OverallWidthM,
    double Lat,
    double Lng,
    string CreatedBy,
    DateTime CreatedDate,
    string? UpdatedBy,
    DateTime? UpdatedDate);

/// <summary>
/// What the web app sends. The numbers are nullable so an empty box reaches BridgeRules
/// ("Enter the length") instead of silently becoming 0.
/// </summary>
public class BridgeInput
{
    public string? BridgeCode { get; set; }
    public string? Name { get; set; }
    public int RoadSectionId { get; set; }
    public double? FromM { get; set; }
    public double? LengthM { get; set; }
    public double? CarriagewayM { get; set; }
    public double? OverallWidthM { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
}

public class BridgeListQuery : ListQuery
{
    public int? RoadSectionId { get; set; }
}
