using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class PartnerLinkConfiguration : IEntityTypeConfiguration<PartnerLink>
{
    public void Configure(EntityTypeBuilder<PartnerLink> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.LinkType).HasConversion<int>();
        builder.Property(p => p.Url).IsRequired().HasMaxLength(500);

        builder.HasOne(p => p.Place).WithMany(pl => pl.PartnerLinks)
            .HasForeignKey(p => p.PlaceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.Listing).WithMany(l => l.PartnerLinks)
            .HasForeignKey(p => p.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
