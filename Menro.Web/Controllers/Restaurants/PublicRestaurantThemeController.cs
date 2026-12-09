using Menro.Application.Features.Restaurants.DTOs;
using Menro.Application.Features.Restaurants.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Menro.Web.Controllers.Restaurants
{
    [ApiController,AllowAnonymous,Route("api/public/restaurant/themes")]
    public class PublicRestaurantThemeController : ApiControllerBase
    {
        private readonly IRestaurantThemeService _service;
        public PublicRestaurantThemeController(IRestaurantThemeService service)=>_service=service;
        [HttpGet] public async Task<ActionResult<IReadOnlyList<RestaurantThemeDto>>> Get()=>Ok(await _service.GetActiveThemesAsync());
    }
}