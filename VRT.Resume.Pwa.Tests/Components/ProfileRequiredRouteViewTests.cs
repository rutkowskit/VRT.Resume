using FluentAssertions;
using Microsoft.AspNetCore.Components;
using VRT.Resume.Pwa.Components;
using VRT.Resume.Pwa.Layout;
using VRT.Resume.Pwa.Tests.Fixtures;

namespace VRT.Resume.Pwa.Tests.Components;

public sealed class ProfileRequiredRouteViewTests
{
    [Fact]
    public async Task WithoutActiveContext_RedirectsToProfiles()
    {
        await using var ctx = new PwaTestContext();

        ctx.RenderWithMudProviders<ProfileRequiredRouteView>(parameters => parameters
            .Add(p => p.RouteData, CreateRouteData(typeof(ProtectedTestPage)))
            .Add(p => p.DefaultLayout, typeof(MainLayout)));

        ctx.Navigation.Uri.Should().EndWith("/profiles");
    }

    [Fact]
    public async Task WithActiveContext_DoesNotRedirectProtectedPage()
    {
        await using var ctx = new PwaTestContext();
        await ctx.InitializeDatabaseAsync();
        var userId = await ctx.SeedProfileAsync("Anna", "Alpha");
        await ctx.ProfileContext.SetContextAsync(userId);

        ctx.RenderWithMudProviders<ProfileRequiredRouteView>(parameters => parameters
            .Add(p => p.RouteData, CreateRouteData(typeof(ProtectedTestPage)))
            .Add(p => p.DefaultLayout, typeof(MainLayout)));

        ctx.Navigation.Uri.Should().Be("http://localhost/");
    }

    [Fact]
    public async Task ExemptPage_DoesNotRedirectWithoutContext()
    {
        await using var ctx = new PwaTestContext();

        ctx.RenderWithMudProviders<ProfileRequiredRouteView>(parameters => parameters
            .Add(p => p.RouteData, CreateRouteData(typeof(ExemptTestPage)))
            .Add(p => p.DefaultLayout, typeof(MainLayout)));

        ctx.Navigation.Uri.Should().Be("http://localhost/");
    }

    private static RouteData CreateRouteData(Type pageType) =>
        new(pageType, new Dictionary<string, object?>());
}