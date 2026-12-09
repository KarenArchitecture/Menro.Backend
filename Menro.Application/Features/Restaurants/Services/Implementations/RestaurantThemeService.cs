using System.Text.RegularExpressions;
using Menro.Application.Common.Models;
using Menro.Application.Features.Restaurants.DTOs;
using Menro.Application.Features.Restaurants.Services.Interfaces;
using Menro.Domain.Entities;
using Menro.Domain.Interfaces;
namespace Menro.Application.Features.Restaurants.Services.Implementations
{
    public class RestaurantThemeService : IRestaurantThemeService
    {
        private static readonly Regex Color = new("^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$", RegexOptions.Compiled);
        private readonly IUnitOfWork _uow;
        private readonly IRestaurantBannerService _banner;
        public RestaurantThemeService(IUnitOfWork uow, IRestaurantBannerService banner) { _uow=uow; _banner=banner; }
        public async Task<IReadOnlyList<RestaurantThemeDto>> GetActiveThemesAsync() =>
            (await _uow.RestaurantTheme.GetAllOrderedAsync(true)).Select(RestaurantThemeDto.FromEntity).ToList();
        public async Task<IReadOnlyList<RestaurantThemeDto>> GetAllThemesAsync() =>
            (await _uow.RestaurantTheme.GetAllOrderedAsync()).Select(RestaurantThemeDto.FromEntity).ToList();
        public async Task<RestaurantThemeDto?> GetThemeByIdAsync(int id)
        {
            var x=await _uow.RestaurantTheme.GetByIdAsync(id);
            return x==null?null:RestaurantThemeDto.FromEntity(x);
        }
        public async Task<int?> GetThemeIdAsync(string userId)
        {
            if(string.IsNullOrWhiteSpace(userId)) return null;
            return (await _uow.Restaurant.GetByOwnerUserIdAsync(userId))?.ThemeId;
        }
        public async Task<Result> SaveThemeAsync(string userId,int themeId)
        {
            if(string.IsNullOrWhiteSpace(userId)||themeId<=0) return Result.Failure("اطلاعات انتخاب قالب معتبر نیست.",ErrorCode.Invalid);
            var restaurant=await _uow.Restaurant.GetByOwnerUserIdAsync(userId);
            if(restaurant==null) return Result.Failure("رستوران یافت نشد.",ErrorCode.NotFound);
            var theme=await _uow.RestaurantTheme.GetByIdAsync(themeId);
            if(theme==null||!theme.IsActive) return Result.Failure("قالب وجود ندارد یا غیرفعال است.",ErrorCode.Invalid);
            restaurant.ThemeId=theme.Id;
            await _uow.SaveChangesAsync();
            Invalidate(restaurant.Slug);
            return Result.Success();
        }
        public async Task<Result> CreateThemeAsync(SaveRestaurantThemeDto dto)
        {
            var error=Validate(dto); if(error!=null)return Result.Failure(error,ErrorCode.Invalid);
            var name=dto.Name.Trim(); if(await _uow.RestaurantTheme.NameExistsAsync(name))return Result.Failure("نام قالب تکراری است.",ErrorCode.Duplicate);
            var entity=new RestaurantTheme(); Apply(entity,dto,name);
            await _uow.RestaurantTheme.AddAsync(entity); await _uow.SaveChangesAsync(); return Result.Success();
        }
        public async Task<Result> UpdateThemeAsync(int id,SaveRestaurantThemeDto dto)
        {
            var error=Validate(dto); if(error!=null)return Result.Failure(error,ErrorCode.Invalid);
            var entity=await _uow.RestaurantTheme.GetByIdAsync(id,true);
            if(entity==null)return Result.Failure("قالب یافت نشد.",ErrorCode.NotFound);
            var name=dto.Name.Trim(); if(await _uow.RestaurantTheme.NameExistsAsync(name,id))return Result.Failure("نام قالب تکراری است.",ErrorCode.Duplicate);
            Apply(entity,dto,name); await _uow.SaveChangesAsync(); await InvalidateThemeRestaurants(id); return Result.Success();
        }
        public async Task<Result> SetThemeActiveAsync(int id,bool active)
        {
            var entity=await _uow.RestaurantTheme.GetByIdAsync(id,true);
            if(entity==null)return Result.Failure("قالب یافت نشد.",ErrorCode.NotFound);
            entity.IsActive=active; await _uow.SaveChangesAsync(); return Result.Success();
        }
        public async Task<Result> DeleteThemeAsync(int id)
        {
            var entity=await _uow.RestaurantTheme.GetByIdAsync(id,true);
            if(entity==null)return Result.Failure("قالب یافت نشد.",ErrorCode.NotFound);
            if(await _uow.RestaurantTheme.IsUsedAsync(id))return Result.Failure("قالب به رستوران اختصاص داده شده و قابل حذف نیست.",ErrorCode.Duplicate);
            await _uow.RestaurantTheme.DeleteAsync(entity); await _uow.SaveChangesAsync(); return Result.Success();
        }
        private static string? Validate(SaveRestaurantThemeDto d)
        {
            if(d==null||string.IsNullOrWhiteSpace(d.Name)||d.Name.Trim().Length>50)return "نام قالب الزامی و حداکثر ۵۰ کاراکتر است.";
            if(d.Description?.Length>150)return "توضیحات حداکثر ۱۵۰ کاراکتر است.";
            if(d.SortOrder<0)return "ترتیب نمایش نامعتبر است.";
            var colors=new[]{d.BgColor,d.BarBgColor,d.SurfaceColor,d.CardStartColor,d.CardEndColor,d.TextColor,d.TextMutedColor,d.BorderColor,d.PrimaryColor,d.OnPrimaryColor,d.HeroBtnStartColor,d.HeroBtnEndColor,d.SearchBgColor,d.SearchTextColor,d.SearchBorderColor};
            return colors.Any(x=>string.IsNullOrWhiteSpace(x)||!Color.IsMatch(x))?"فرمت رنگ‌ها باید #RRGGBB یا #RRGGBBAA باشد.":null;
        }
        private static void Apply(RestaurantTheme x,SaveRestaurantThemeDto d,string name)
        {
            x.Name=name; x.Description=d.Description?.Trim(); x.SortOrder=d.SortOrder; x.IsActive=d.IsActive;
            x.BgColor=d.BgColor; x.BarBgColor=d.BarBgColor; x.SurfaceColor=d.SurfaceColor; x.CardStartColor=d.CardStartColor; x.CardEndColor=d.CardEndColor;
            x.TextColor=d.TextColor; x.TextMutedColor=d.TextMutedColor; x.BorderColor=d.BorderColor; x.PrimaryColor=d.PrimaryColor; x.OnPrimaryColor=d.OnPrimaryColor;
            x.HeroBtnStartColor=d.HeroBtnStartColor; x.HeroBtnEndColor=d.HeroBtnEndColor; x.SearchBgColor=d.SearchBgColor; x.SearchTextColor=d.SearchTextColor; x.SearchBorderColor=d.SearchBorderColor;
        }
        private void Invalidate(string slug){_uow.Restaurant.InvalidateRestaurantBanner(slug);_banner.InvalidateCache(slug);}
        private async Task InvalidateThemeRestaurants(int id){foreach(var slug in await _uow.RestaurantTheme.GetRestaurantSlugsUsingThemeAsync(id))Invalidate(slug);}
    }
}