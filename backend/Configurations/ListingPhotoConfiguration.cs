using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class ListingPhotoConfiguration : IEntityTypeConfiguration<ListingPhoto>
{
    public void Configure(EntityTypeBuilder<ListingPhoto> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.ImageUrl).IsRequired().HasMaxLength(500);

        builder.HasOne(p => p.Listing).WithMany(l => l.Photos)
            .HasForeignKey(p => p.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
