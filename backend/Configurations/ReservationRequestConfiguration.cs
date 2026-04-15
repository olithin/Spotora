using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class ReservationRequestConfiguration : IEntityTypeConfiguration<ReservationRequest>
{
    public void Configure(EntityTypeBuilder<ReservationRequest> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Notes).HasMaxLength(1000);
        builder.Property(r => r.Status).HasConversion<int>();

        builder.HasOne(r => r.Listing).WithMany(l => l.ReservationRequests)
            .HasForeignKey(r => r.LocalProductListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
