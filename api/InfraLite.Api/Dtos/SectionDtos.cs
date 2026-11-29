namespace InfraLite.Api.Dtos;

public record GeoPointDto(double Lat, double Lng);

/// <summary>A road section as the API sends it, with its line.</summary>
public record SectionDto(
    int Id,
    string SectionCode,
    int RoadId,
    string RoadCode,
    string RoadName,
    int DeoId,
    string DeoName,
    string RegionName,
    double LengthM,
    IReadOnlyList<GeoPointDto> Path,
    int BridgeCount,
    string CreatedBy,
    DateTime CreatedDate,
    string? UpdatedBy,
    DateTime? UpdatedDate);

/// <summary>What the web app sends. There is no length: the API works it out from the path.</summary>
public class SectionInput
{
    public string? SectionCode { get; set; }
    public int RoadId { get; set; }
    public int DeoId { get; set; }
    public List<GeoPointDto>? Path { get; set; }
}

/// <summary>Query string for GET /api/road-sections: search, paging and an optional road filter.</summary>
public class SectionListQuery : ListQuery
{
    public int? RoadId { get; set; }
}
