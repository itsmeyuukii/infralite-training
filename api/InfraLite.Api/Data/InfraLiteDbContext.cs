using InfraLite.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InfraLite.Api.Data;

public class InfraLiteDbContext(DbContextOptions<InfraLiteDbContext> options) : DbContext(options)
{
    public DbSet<Classification> Classifications => Set<Classification>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Deo> Deos => Set<Deo>();
    public DbSet<Road> Roads => Set<Road>();
    public DbSet<RoadSection> RoadSections => Set<RoadSection>();
    public DbSet<Bridge> Bridges => Set<Bridge>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Classification>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        b.Entity<Region>(e =>
        {
            e.Property(x => x.Code).HasMaxLength(10).IsRequired();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        b.Entity<Deo>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasOne(x => x.Region).WithMany(r => r.Deos).HasForeignKey(x => x.RegionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Road>(e =>
        {
            e.Property(x => x.RoadCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.RoadCode).IsUnique();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.Classification).WithMany().HasForeignKey(x => x.ClassificationId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<RoadSection>(e =>
        {
            e.Property(x => x.SectionCode).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.SectionCode).IsUnique();
            // Restrict = the database refuses to delete a road that still has sections.
            e.HasOne(x => x.Road).WithMany(r => r.Sections).HasForeignKey(x => x.RoadId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Deo).WithMany().HasForeignKey(x => x.DeoId)
             .OnDelete(DeleteBehavior.Restrict);
            // The line is a list of points saved as one JSON text column.
            e.OwnsMany(x => x.Path, p => p.ToJson());
        });

        b.Entity<Bridge>(e =>
        {
            e.Property(x => x.BridgeCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.BridgeCode).IsUnique();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasOne(x => x.RoadSection).WithMany(s => s.Bridges).HasForeignKey(x => x.RoadSectionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        foreach (var type in new[] { typeof(Road), typeof(RoadSection), typeof(Bridge) })
        {
            b.Entity(type).Property(nameof(AuditedEntity.CreatedBy)).HasMaxLength(200).IsRequired();
            b.Entity(type).Property(nameof(AuditedEntity.UpdatedBy)).HasMaxLength(200);
        }

        // SQLite has no date type, so dates come back without their time zone. We always save UTC;
        // marking them as UTC on the way out makes the JSON end in "Z" and the browser shows local time.
        foreach (var entity in b.Model.GetEntityTypes())
            foreach (var p in entity.GetProperties())
            {
                if (p.ClrType == typeof(DateTime))
                    p.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                        v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));
                else if (p.ClrType == typeof(DateTime?))
                    p.SetValueConverter(new ValueConverter<DateTime?, DateTime?>(
                        v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v));
            }
    }
}
