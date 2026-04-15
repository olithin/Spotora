using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class LeadRequestConfiguration : IEntityTypeConfiguration<LeadRequest>
{
    public void Configure(EntityTypeBuilder<LeadRequest> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.ContactMethod).IsRequired().HasMaxLength(100);
        builder.Property(l => l.Notes).HasMaxLength(1000);
        builder.Property(l => l.Status).HasConversion<int>();

        builder.HasOne(l => l.Listing).WithMany(lp => lp.LeadRequests)
            .HasForeignKey(l => l.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
