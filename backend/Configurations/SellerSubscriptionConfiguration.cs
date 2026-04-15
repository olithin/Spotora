using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class SellerSubscriptionConfiguration : IEntityTypeConfiguration<SellerSubscription>
{
    public void Configure(EntityTypeBuilder<SellerSubscription> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne(s => s.User).WithMany(u => u.SellerSubscriptions)
            .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(s => s.SellerPlan).WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.SellerPlanId).OnDelete(DeleteBehavior.Restrict);
    }
}
