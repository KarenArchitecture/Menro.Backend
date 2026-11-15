using System.ComponentModel.DataAnnotations;
namespace Menro.Application.Features.Restaurants.DTOs
{
    public class SaveThemeDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "قالب انتخاب‌شده معتبر نیست.")]
        public int ThemeId { get; set; }
    }
}