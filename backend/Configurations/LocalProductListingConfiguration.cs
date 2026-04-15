using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class LocalProductListingConfiguration : IEntityTypeConfiguration<LocalProductListing>
{
    public void Configure(EntityTypeBuilder<LocalProductListing> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.SellerType).HasConversion<int>();
        builder.Property(l => l.MonetizationType).HasConversion<int>();
        builder.Property(l => l.PublicLocationLevel).HasConversion<int>();
        builder.Property(l => l.Title).IsRequired().HasMaxLength(300);
        builder.Property(l => l.Description).HasMaxLength(2000);
        builder.Property(l => l.PriceText).HasMaxLength(100);
        builder.Property(l => l.AddressText).HasMaxLength(500);
        builder.Property(l => l.ApproximateArea).HasMaxLength(200);
        builder.Property(l => l.ExactAddress).HasMaxLength(500);
        builder.Property(l => l.ContactPhone).HasMaxLength(50);
        builder.Property(l => l.WhatsApp).HasMaxLength(50);
        builder.Property(l => l.FacebookUrl).HasMaxLength(500);
        builder.Property(l => l.InstagramUrl).HasMaxLength(500);
        builder.Property(l => l.AvailabilityNotes).HasMaxLength(500);

        builder.HasIndex(l => l.CityId);

        builder.HasOne(l => l.City).WithMany(c => c.LocalProductListings)
            .HasForeignKey(l => l.CityId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(l => l.ProductCategory).WithMany(pc => pc.Listings)
            .HasForeignKey(l => l.ProductCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(l => l.OwnerUser).WithMany()
            .HasForeignKey(l => l.OwnerUserId).OnDelete(DeleteBehavior.SetNull);
    }
}
