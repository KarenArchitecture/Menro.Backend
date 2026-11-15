using Menro.Domain.Entities;
namespace Menro.Application.Features.Restaurants.DTOs
{
    public class RestaurantThemeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public string BgColor { get; set; } = "";
        public string BarBgColor { get; set; } = "";
        public string SurfaceColor { get; set; } = "";
        public string CardStartColor { get; set; } = "";
        public string CardEndColor { get; set; } = "";
        public string TextColor { get; set; } = "";
        public string TextMutedColor { get; set; } = "";
        public string BorderColor { get; set; } = "";
        public string PrimaryColor { get; set; } = "";
        public string OnPrimaryColor { get; set; } = "";
        public string HeroBtnStartColor { get; set; } = "";
        public string HeroBtnEndColor { get; set; } = "";
        public string SearchBgColor { get; set; } = "";
        public string SearchTextColor { get; set; } = "";
        public string SearchBorderColor { get; set; } = "";
        public static RestaurantThemeDto FromEntity(RestaurantTheme x) => new()
        {
            Id=x.Id, Name=x.Name, Description=x.Description, IsActive=x.IsActive, SortOrder=x.SortOrder,
            BgColor=x.BgColor, BarBgColor=x.BarBgColor, SurfaceColor=x.SurfaceColor,
            CardStartColor=x.CardStartColor, CardEndColor=x.CardEndColor, TextColor=x.TextColor,
            TextMutedColor=x.TextMutedColor, BorderColor=x.BorderColor, PrimaryColor=x.PrimaryColor,
            OnPrimaryColor=x.OnPrimaryColor, HeroBtnStartColor=x.HeroBtnStartColor, HeroBtnEndColor=x.HeroBtnEndColor,
            SearchBgColor=x.SearchBgColor, SearchTextColor=x.SearchTextColor, SearchBorderColor=x.SearchBorderColor
        };
    }
}