namespace InfraLite.Api.Models;

/// <summary>Road classification, e.g. National Primary.</summary>
public class Classification
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>A DPWH region, e.g. Region XI (Davao Region).</summary>
public class Region
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Deo> Deos { get; set; } = new();
}

/// <summary>A District Engineering Office. Each DEO belongs to one region.</summary>
public class Deo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public Region? Region { get; set; }
}
