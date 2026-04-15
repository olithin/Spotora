using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.Address).HasMaxLength(500);
        builder.Property(p => p.PriceLevel).HasConversion<int?>();
        builder.Property(p => p.MonetizationType).HasConversion<int>();
        builder.Property(p => p.PublicLocationLevel).HasConversion<int>();

        builder.HasIndex(p => p.CityId);
        builder.HasIndex(p => p.IsFeatured);

        builder.HasOne(p => p.City).WithMany(c => c.Places)
            .HasForeignKey(p => p.CityId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.OwnerUser).WithMany()
            .HasForeignKey(p => p.OwnerUserId).OnDelete(DeleteBehavior.SetNull);
    }
}
