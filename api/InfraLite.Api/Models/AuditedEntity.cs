namespace InfraLite.Api.Models;

/// <summary>Who created or last changed a row, and when. MYPS keeps the same four columns.</summary>
public abstract class AuditedEntity
{
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
