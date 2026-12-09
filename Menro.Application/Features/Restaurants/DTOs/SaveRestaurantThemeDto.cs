using System.ComponentModel.DataAnnotations;
namespace Menro.Application.Features.Restaurants.DTOs
{
    public class SaveRestaurantThemeDto
    {
        [Required, MaxLength(50)] public string Name { get; set; } = "";
        [MaxLength(150)] public string? Description { get; set; }
        [Range(0, int.MaxValue)] public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string BgColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string BarBgColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string SurfaceColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string CardStartColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string CardEndColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string TextColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string TextMutedColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string BorderColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string PrimaryColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string OnPrimaryColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string HeroBtnStartColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string HeroBtnEndColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string SearchBgColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string SearchTextColor { get; set; } = "";
        [Required, RegularExpression("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")] public string SearchBorderColor { get; set; } = "";
    }
}