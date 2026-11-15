using Menro.Application.Common.Interfaces;
using Menro.Application.Common.SD;
using Menro.Application.Features.Restaurants.DTOs;
using Menro.Application.Features.Restaurants.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Menro.Web.Controllers.Restaurants
{
    [ApiController,Authorize(Roles=SD.Role_Owner),Route("api/restaurant/theme")]
    public class RestaurantThemeController : ApiControllerBase
    {
        private readonly IRestaurantThemeService _service; private readonly ICurrentUserService _current;
        public RestaurantThemeController(IRestaurantThemeService service,ICurrentUserService current){_service=service;_current=current;}
        [HttpGet] public async Task<IActionResult> Get(){var id=_current.GetUserId();if(string.IsNullOrWhiteSpace(id))return Unauthorized();return Ok(new{themeId=await _service.GetThemeIdAsync(id)});}
        [HttpPut] public async Task<IActionResult> Save([FromBody]SaveThemeDto dto){var id=_current.GetUserId();if(string.IsNullOrWhiteSpace(id))return Unauthorized();return FromResult(await _service.SaveThemeAsync(id,dto.ThemeId),"قالب رستوران ذخیره شد.");}
    }
}