using Menro.Application.Common.Models;
using Menro.Application.Features.Restaurants.DTOs;
namespace Menro.Application.Features.Restaurants.Services.Interfaces
{
    public interface IRestaurantThemeService
    {
        Task<IReadOnlyList<RestaurantThemeDto>> GetActiveThemesAsync();
        Task<IReadOnlyList<RestaurantThemeDto>> GetAllThemesAsync();
        Task<RestaurantThemeDto?> GetThemeByIdAsync(int id);
        Task<int?> GetThemeIdAsync(string userId);
        Task<Result> SaveThemeAsync(string userId, int themeId);
        Task<Result> CreateThemeAsync(SaveRestaurantThemeDto dto);
        Task<Result> UpdateThemeAsync(int id, SaveRestaurantThemeDto dto);
        Task<Result> SetThemeActiveAsync(int id, bool active);
        Task<Result> DeleteThemeAsync(int id);
    }
}