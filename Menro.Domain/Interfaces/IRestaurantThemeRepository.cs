using Menro.Domain.Entities;
namespace Menro.Domain.Interfaces
{
    public interface IRestaurantThemeRepository : IRepository<RestaurantTheme>
    {
        Task<List<RestaurantTheme>> GetAllOrderedAsync(bool activeOnly = false);
        Task<RestaurantTheme?> GetByIdAsync(int id, bool tracked = false);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<bool> IsUsedAsync(int id);
        Task<List<string>> GetRestaurantSlugsUsingThemeAsync(int id);
    }
}