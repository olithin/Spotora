using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class OutboundClickConfiguration : IEntityTypeConfiguration<OutboundClick>
{
    public void Configure(EntityTypeBuilder<OutboundClick> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.ClickType).HasConversion<int>();
        builder.Property(o => o.TargetUrl).IsRequired().HasMaxLength(500);

        builder.HasIndex(o => o.CityId);
        builder.HasIndex(o => o.CreatedAt);
    }
}
