using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class ListingReportConfiguration : IEntityTypeConfiguration<ListingReport>
{
    public void Configure(EntityTypeBuilder<ListingReport> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Reason).IsRequired().HasMaxLength(1000);

        builder.HasOne(r => r.Listing).WithMany(l => l.ListingReports)
            .HasForeignKey(r => r.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
