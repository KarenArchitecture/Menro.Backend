using System.ComponentModel.DataAnnotations;

namespace Menro.Domain.Entities
{
    public class RestaurantTheme
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        // All colors are stored as "#RRGGBB" (or "#RRGGBBAA") and validated before saving
        [Required, MaxLength(9)] public string BgColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string BarBgColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string SurfaceColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string CardStartColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string CardEndColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string TextColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string TextMutedColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string BorderColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string PrimaryColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string OnPrimaryColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string HeroBtnStartColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string HeroBtnEndColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string SearchBgColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string SearchTextColor { get; set; } = string.Empty;
        [Required, MaxLength(9)] public string SearchBorderColor { get; set; } = string.Empty;

        public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    }
}