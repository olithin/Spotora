using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class OpeningHourConfiguration : IEntityTypeConfiguration<OpeningHour>
{
    public void Configure(EntityTypeBuilder<OpeningHour> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.DayOfWeek).HasConversion<int>();

        builder.HasIndex(o => o.PlaceId);

        builder.HasOne(o => o.Place)
            .WithMany(p => p.OpeningHours)
            .HasForeignKey(o => o.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
