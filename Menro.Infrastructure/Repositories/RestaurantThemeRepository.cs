using Menro.Domain.Entities;
using Menro.Domain.Interfaces;
using Menro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Menro.Infrastructure.Repositories
{
    public class RestaurantThemeRepository : Repository<RestaurantTheme>, IRestaurantThemeRepository
    {
        private readonly MenroDbContext _db;
        public RestaurantThemeRepository(MenroDbContext db) : base(db) => _db = db;
        public async Task<List<RestaurantTheme>> GetAllOrderedAsync(bool activeOnly = false)
        {
            var query = _db.RestaurantThemes.AsNoTracking();
            if (activeOnly) query = query.Where(x => x.IsActive);
            return await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync();
        }
        public async Task<RestaurantTheme?> GetByIdAsync(int id, bool tracked = false)
        {
            IQueryable<RestaurantTheme> q = _db.RestaurantThemes;
            if (!tracked) q = q.AsNoTracking();
            return await q.FirstOrDefaultAsync(x => x.Id == id);
        }
        public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            var n = name.Trim().ToLower();
            return _db.RestaurantThemes.AnyAsync(x => x.Name.ToLower() == n && (!excludeId.HasValue || x.Id != excludeId));
        }
        public Task<bool> IsUsedAsync(int id) => _db.Restaurants.IgnoreQueryFilters().AnyAsync(x => x.ThemeId == id);
        public Task<List<string>> GetRestaurantSlugsUsingThemeAsync(int id) =>
            _db.Restaurants.IgnoreQueryFilters().AsNoTracking().Where(x => x.ThemeId == id).Select(x => x.Slug).ToListAsync();
    }
}