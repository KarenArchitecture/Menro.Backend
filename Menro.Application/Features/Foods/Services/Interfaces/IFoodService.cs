using Menro.Application.Features.Foods.DTOs;
using Microsoft.AspNetCore.Http;

namespace Menro.Application.Features.Foods.Services.Interfaces
{
    public interface IFoodService
    {
        Task<List<FoodsListItemDto>> GetFoodsListAsync(int restaurantId);
        Task<FoodDetailsDto?> GetFoodDetailsAsync(int foodId, int restaurantId);
        Task<bool> AddFoodAsync(CreateFoodDto dto, int restaurantId);
        Task<bool> UpdateFoodAsync(UpdateFoodDto dto, int restaurantId);
        Task<bool> ToggleFoodStatusAsync(int foodId, int restaurantId);
        Task<bool> DeleteFoodAsync(int foodId, int restaurantId);

    }
}
