using Menro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Menro.Infrastructure.Data.Configuration
{
    public class RestaurantFontConfiguration
        : IEntityTypeConfiguration<RestaurantFont>
    {
        public void Configure(EntityTypeBuilder<RestaurantFont> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.FontFamily)
                .IsRequired()
                .HasMaxLength(60);

            builder.HasIndex(x => x.FontFamily)
                .IsUnique();

            builder.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
