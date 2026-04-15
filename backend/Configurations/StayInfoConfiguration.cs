using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class StayInfoConfiguration : IEntityTypeConfiguration<StayInfo>
{
    public void Configure(EntityTypeBuilder<StayInfo> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.StayType).HasConversion<int>();
        builder.Property(s => s.PriceFrom).HasColumnType("decimal(10,2)");
        builder.Property(s => s.PriceTo).HasColumnType("decimal(10,2)");
        builder.Property(s => s.BookingUrl).HasMaxLength(500);
        builder.Property(s => s.DirectPhone).HasMaxLength(50);

        // One-to-one: each place has at most one StayInfo
        builder.HasOne(s => s.Place)
            .WithOne(p => p.StayInfo)
            .HasForeignKey<StayInfo>(s => s.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
