using GeoPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GeoPulse.Infrastructure.Persistence.Configurations;

public class GeofenceZoneConfiguration : IEntityTypeConfiguration<GeofenceZone>
{
    public void Configure(EntityTypeBuilder<GeofenceZone> builder)
    {
        builder.ToTable("GeofenceZones");
        builder.HasKey(z => z.Id);
        builder.Property(z => z.Name).HasMaxLength(200).IsRequired();
        builder.Property(z => z.GeoJsonPolygon).HasColumnType("text").IsRequired();

        builder.HasMany(z => z.AlertRules)
               .WithOne()
               .HasForeignKey(r => r.GeofenceZoneId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}