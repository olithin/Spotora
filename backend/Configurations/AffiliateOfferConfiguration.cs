using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class AffiliateOfferConfiguration : IEntityTypeConfiguration<AffiliateOffer>
{
    public void Configure(EntityTypeBuilder<AffiliateOffer> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).IsRequired().HasMaxLength(300);
        builder.Property(a => a.PartnerName).IsRequired().HasMaxLength(200);
        builder.Property(a => a.ExternalUrl).IsRequired().HasMaxLength(500);
        builder.Property(a => a.Category).HasMaxLength(100);
        builder.Property(a => a.CommissionModel).HasMaxLength(100);

        builder.HasIndex(a => a.CityId);

        builder.HasOne(a => a.City).WithMany(c => c.AffiliateOffers)
            .HasForeignKey(a => a.CityId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.Place).WithMany()
            .HasForeignKey(a => a.PlaceId).OnDelete(DeleteBehavior.SetNull);
    }
}
