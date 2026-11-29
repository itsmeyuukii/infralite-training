namespace InfraLite.Api.Dtos;

/// <summary>A road as the API sends it.</summary>
public record RoadDto(
    int Id,
    string RoadCode,
    string Name,
    int ClassificationId,
    string ClassificationName,
    int SectionCount,
    string CreatedBy,
    DateTime CreatedDate,
    string? UpdatedBy,
    DateTime? UpdatedDate);

/// <summary>
/// What the web app sends to create or update a road. The strings are nullable on purpose:
/// a missing value reaches <see cref="Rules.RoadRules"/>, which gives a clear message for it.
/// </summary>
public class RoadInput
{
    public string? RoadCode { get; set; }
    public string? Name { get; set; }
    public int ClassificationId { get; set; }
}
