using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class ContactRevealConfiguration : IEntityTypeConfiguration<ContactReveal>
{
    public void Configure(EntityTypeBuilder<ContactReveal> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.RevealType).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Status).HasConversion<int>();

        builder.HasOne(c => c.Listing).WithMany(l => l.ContactReveals)
            .HasForeignKey(c => c.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
