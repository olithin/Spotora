using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocalFlow.Api.Configurations;

public class ListingSuggestionConfiguration : IEntityTypeConfiguration<ListingSuggestion>
{
    public void Configure(EntityTypeBuilder<ListingSuggestion> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SellerName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.ProductType).HasMaxLength(100);
        builder.Property(s => s.ContactInfo).HasMaxLength(200);
        builder.Property(s => s.Notes).HasMaxLength(1000);
        builder.Property(s => s.Status).HasConversion<int>();

        builder.HasOne(s => s.City).WithMany()
            .HasForeignKey(s => s.CityId).OnDelete(DeleteBehavior.Cascade);
    }
}
