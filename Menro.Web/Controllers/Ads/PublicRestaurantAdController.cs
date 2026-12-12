using Menro.Application.Features.Ads.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;

namespace Menro.Web.Controllers.Ads
{
    [ApiController]
    [Route("api/public/restaurant")]
    public class PublicRestaurantAdController : ApiControllerBase
    {
        private readonly IPublicRestaurantAdService _service;

        private readonly IDataProtectionProvider _dataProtection;

        public PublicRestaurantAdController(
            IPublicRestaurantAdService service,
            IDataProtectionProvider dataProtection)
        {
            _service = service;
            _dataProtection = dataProtection;
        }

        private ITimeLimitedDataProtector ImpressionProtector(int adId, string userId) =>
            _dataProtection.CreateProtector("Menro.AdImpression.v1", adId.ToString(
                System.Globalization.CultureInfo.InvariantCulture), userId).ToTimeLimitedDataProtector();

        // Carousel data (row-based)
        // GET: /api/public/restaurant/featured?take=10
        [AllowAnonymous]
        [HttpGet("featured")]
        public async Task<IActionResult> GetFeatured([FromQuery] int take = 10)
        {
            if (take <= 0) return Ok(Array.Empty<object>());

            var list = await _service.GetCarouselAdsAsync(take);
            return Ok(list);
        }

        // Random banner (exclude = AdIds)
        // GET: /api/public/restaurant/ad-banner/random?exclude=1,2,3
        [AllowAnonymous]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet("ad-banner/random")]
        public async Task<IActionResult> GetRandomBanner([FromQuery] string? exclude)

        {
            var excludeAdIds = ParseExcludeIds(exclude);

            var ad = await _service.GetRandomBannerAsync(excludeAdIds);
            if (ad == null) return NoContent();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(userId)
                && ad.CountsImpressions)
            {
                ad.ImpressionToken = ImpressionProtector(ad.AdId, userId)
                    .Protect("served", TimeSpan.FromHours(2));
            }

            return Ok(ad);
        }

        [Authorize]
        [HttpPost("ad-banner/{adId:int}/impression")]
        public async Task<IActionResult> Impression(
            [FromRoute] int adId, [FromBody] ImpressionRequest request, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId)) return Forbid();

            if (adId <= 0 || string.IsNullOrWhiteSpace(request.Token) || request.Token.Length > 512)
                return BadRequest();

            try
            {
                ImpressionProtector(adId, userId).Unprotect(request.Token);
            }
            catch (Exception exception) when (exception is CryptographicException or FormatException)
            {
                return BadRequest();
            }

            await _service.TrackBannerImpressionAsync(adId, userId, ct);
            return NoContent();
        }

        public sealed record ImpressionRequest(string Token);

        // Click (AdId only)
        // POST: /api/public/restaurant/ad-banner/{adId}/click
        [AllowAnonymous]
        [HttpPost("ad-banner/{adId:int}/click")]
        public async Task<IActionResult> Click([FromRoute] int adId)
        {
            if (adId <= 0) return BadRequest();
            await _service.TrackBannerClickAsync(adId);
            return Ok();
        }

        // Carousel click (AdId only)
        // POST: /api/public/restaurant/carousel/{adId}/click
        [AllowAnonymous]
        [HttpPost("carousel/{adId:int}/click")]
        public async Task<IActionResult> CarouselClick([FromRoute] int adId)
        {
            if (adId <= 0) return BadRequest();
            await _service.TrackCarouselClickAsync(adId);
            return Ok();
        }

        private static List<int> ParseExcludeIds(string? exclude)
        {
            if (string.IsNullOrWhiteSpace(exclude))
                return new List<int>();

            return exclude
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var v) ? v : (int?)null)
                .Where(v => v.HasValue && v.Value > 0)
                .Select(v => v!.Value)
                .Distinct()
                .ToList();
        }
    }
}
