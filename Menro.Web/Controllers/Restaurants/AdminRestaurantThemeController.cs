using Menro.Application.Common.SD;
using Menro.Application.Features.Restaurants.DTOs;
using Menro.Application.Features.Restaurants.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Menro.Web.Controllers.Restaurants
{
    [ApiController,Authorize(Roles=SD.Role_Admin),Route("api/admin/restaurant-themes")]
    public class AdminRestaurantThemeController : ApiControllerBase
    {
        private readonly IRestaurantThemeService _service;
        public AdminRestaurantThemeController(IRestaurantThemeService service)=>_service=service;
        [HttpGet] public async Task<ActionResult<IReadOnlyList<RestaurantThemeDto>>> Get()=>Ok(await _service.GetAllThemesAsync());
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id){var x=await _service.GetThemeByIdAsync(id);return x==null?NotFound():Ok(x);}
        [HttpPost] public async Task<IActionResult> Create(SaveRestaurantThemeDto dto)=>FromResult(await _service.CreateThemeAsync(dto),"قالب ایجاد شد.");
        [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,SaveRestaurantThemeDto dto)=>FromResult(await _service.UpdateThemeAsync(id,dto),"قالب ویرایش شد.");
        [HttpPatch("{id:int}/active")] public async Task<IActionResult> Active(int id,[FromBody]bool active)=>FromResult(await _service.SetThemeActiveAsync(id,active),"وضعیت قالب تغییر کرد.");
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id)=>FromResult(await _service.DeleteThemeAsync(id),"قالب حذف شد.");
    }
}