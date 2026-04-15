using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Description).HasMaxLength(2000);

        builder.HasIndex(p => new { p.EndDate, p.IsSponsored });

        builder.HasOne(p => p.Place)
            .WithMany(pl => pl.Promotions)
            .HasForeignKey(p => p.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
