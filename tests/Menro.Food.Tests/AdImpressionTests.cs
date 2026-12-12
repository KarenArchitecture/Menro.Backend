using System.Security.Claims;
using Menro.Application.Features.Ads.DTOs;
using Menro.Application.Features.Ads.Services;
using Menro.Web.Controllers.Ads;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace Menro.Food.Tests;

public class AdImpressionTests
{
    [Fact]
    public async Task TicketIsBoundToTheServedAdAndAuthenticatedAccount()
    {
        var service = Substitute.For<IPublicRestaurantAdService>();
        service.GetRandomBannerAsync(Arg.Any<IReadOnlyCollection<int>>())
            .Returns(new RestaurantAdBannerDto { AdId = 12, CountsImpressions = true });
        var controller = new PublicRestaurantAdController(service, new EphemeralDataProtectionProvider());

        SignIn("account-a");
        var response = Assert.IsType<OkObjectResult>(await controller.GetRandomBanner(null));
        var ad = Assert.IsType<RestaurantAdBannerDto>(response.Value);
        var request = new PublicRestaurantAdController.ImpressionRequest(Assert.IsType<string>(ad.ImpressionToken));
        Assert.IsType<BadRequestResult>(await controller.Impression(13, request, default));

        SignIn("account-b");
        Assert.IsType<BadRequestResult>(await controller.Impression(12, request, default));
        Assert.IsType<BadRequestResult>(await controller.Impression(12, new("invalid!"), default));

        SignIn("account-a");
        Assert.IsType<NoContentResult>(await controller.Impression(12, request, default));
        await service.Received(1).TrackBannerImpressionAsync(12, "account-a", default);
        await service.Received(1).TrackBannerImpressionAsync(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>());

        void SignIn(string id)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, id) }, "test"))
                }
            };
        }
    }
}
