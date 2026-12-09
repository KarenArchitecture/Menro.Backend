using Menro.Application.Common.Interfaces;
using Menro.Application.Common.Media;
using Menro.Application.Features.Icons.Services;
using Menro.Domain.Entities;
using Menro.Domain.Interfaces;
using Menro.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Menro.Food.Tests;

public class MediaStorageUrlTests
{
    [Fact]
    public void GetUrl_UsesCurrentRequestOrigin_WhenNoBaseUrlIsConfigured()
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("localhost", 15001);

        var provider = CreateProvider(
            string.Empty,
            new HttpContextAccessor { HttpContext = context });

        var url = provider.GetUrl(
            MediaCategory.FoodCategoryIcon,
            "PizzaSliceIcon.svg");

        Assert.Equal(
            "https://localhost:15001/media/icons/PizzaSliceIcon.svg",
            url);
    }

    [Fact]
    public void GetUrl_PrefersConfiguredBaseUrl_AndTrimsTrailingSlash()
    {
        var provider = CreateProvider(
            "https://menro.ir/",
            new HttpContextAccessor());

        var url = provider.GetUrl(
            MediaCategory.FoodCategoryIcon,
            "PizzaSliceIcon.svg");

        Assert.Equal(
            "https://menro.ir/media/icons/PizzaSliceIcon.svg",
            url);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsSameUrlContractAsGetAllAsync()
    {
        var icon = new Icon
        {
            Id = 12,
            FileName = "PizzaSliceIcon.svg",
            Label = "Pizza"
        };

        var repository = Substitute.For<IIconRepository>();
        repository.GetAllAsync().Returns(new List<Icon> { icon });
        repository.GetByIdAsync(icon.Id).Returns(icon);

        const string expectedUrl =
            "https://localhost:15001/media/icons/PizzaSliceIcon.svg";

        var mediaStorage = Substitute.For<IMediaStorageProvider>();
        mediaStorage
            .GetUrl(
                MediaCategory.FoodCategoryIcon,
                icon.FileName,
                null,
                MediaVariant.Original)
            .Returns(expectedUrl);

        var service = new IconService(repository, mediaStorage);

        var all = await service.GetAllAsync();
        var single = await service.GetByIdAsync(icon.Id);

        Assert.Equal(expectedUrl, Assert.Single(all).Url);
        Assert.NotNull(single);
        Assert.Equal(expectedUrl, single.Url);
    }

    private static LocalDiskMediaStorageProvider CreateProvider(
        string baseUrl,
        IHttpContextAccessor httpContextAccessor)
    {
        var options = Options.Create(new MediaStorageOptions
        {
            RootPath = Path.GetTempPath(),
            BaseUrl = baseUrl
        });

        return new LocalDiskMediaStorageProvider(options, httpContextAccessor);
    }
}
