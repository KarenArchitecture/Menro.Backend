using System.Net;
using System.Text.Json;
using Menro.Domain.Interfaces;
using Menro.Web.Controllers.Ads;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Menro.Food.Tests;

public class ApiStartupTests
{
    private sealed class TestInitializer : IDbInitializer
    {
        public Task InitializeAsync() => Task.CompletedTask;
    }

    [Fact]
    public async Task ApiStartsAndPreservesHealthAuthenticationAndMusicRoutes()
    {
        using var factory = new WebApplicationFactory<AdminAdSettingsController>()
            .WithWebHostBuilder(b => b.UseEnvironment("Testing")
                .UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=Offline;Integrated Security=true")
                .UseSetting("ConnectionStrings:Redis", "")
                .UseSetting("JwtSettings:Secret", new string('x', 64))
                .UseSetting("JwtSettings:Issuer", "integration-test")
                .UseSetting("JwtSettings:Audience", "integration-test")
                .UseSetting("SmsSettings:ApiKey", "unused")
                .ConfigureServices(s => s.AddSingleton<IDbInitializer>(new TestInitializer())));
        using var client = factory.CreateClient(new() { AllowAutoRedirect = false });
        using var health = JsonDocument.Parse(await client.GetStringAsync("/health"));
        Assert.Equal("Healthy", health.RootElement.GetProperty("status").GetString());
        using var admin = await client.GetAsync("/api/admin/adSettings");
        Assert.Equal(HttpStatusCode.Unauthorized, admin.StatusCode);
        using var impression = await client.PostAsync(
            "/api/public/restaurant/ad-banner/12/impression",
            new StringContent("{\"token\":\"invalid\"}", System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, impression.StatusCode);
        using var spec = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));
        Assert.True(spec.RootElement.GetProperty("paths").EnumerateObject().Any());
        using var hub = await client.PostAsync("/hubs/music/negotiate?negotiateVersion=1", null);
        Assert.True(hub.IsSuccessStatusCode || hub.StatusCode == HttpStatusCode.Unauthorized);
    }
}
