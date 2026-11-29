namespace InfraLite.Api.Models;

/// <summary>A road. In MYPS this is a row of the Roads tab of Infrastructure Management.</summary>
public class Road : AuditedEntity
{
    public int Id { get; set; }

    /// <summary>The Road ID people type and see, e.g. MN-R001. "Id" is the database key.</summary>
    public string RoadCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int ClassificationId { get; set; }
    public Classification? Classification { get; set; }

    public List<RoadSection> Sections { get; set; } = new();
}
