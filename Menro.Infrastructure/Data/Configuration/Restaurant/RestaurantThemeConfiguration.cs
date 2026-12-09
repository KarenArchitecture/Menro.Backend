
using Menro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Menro.Infrastructure.Data.Configuration
{
    public class RestaurantThemeConfiguration
        : IEntityTypeConfiguration<RestaurantTheme>
    {
        public void Configure(EntityTypeBuilder<RestaurantTheme> builder)
        {
            builder.ToTable("RestaurantThemes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.Property(x => x.Description)
                .HasMaxLength(150);

            builder.Property(x => x.BgColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.BarBgColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.SurfaceColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.CardStartColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.CardEndColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.TextColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.TextMutedColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.BorderColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.PrimaryColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.OnPrimaryColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.HeroBtnStartColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.HeroBtnEndColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.SearchBgColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.SearchTextColor)
                .IsRequired()
                .HasMaxLength(9);

            builder.Property(x => x.SearchBorderColor)
                .IsRequired()
                .HasMaxLength(9);
        }
    }
}
