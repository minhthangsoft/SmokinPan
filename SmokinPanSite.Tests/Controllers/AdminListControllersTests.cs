using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class AdminListControllersTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AdminListControllersTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/admin/bookings")]
    [InlineData("/admin/contacts")]
    public async Task GetAdminList_WithoutLogin_RedirectsToLogin(string url)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/admin/login", response.Headers.Location!.ToString());
    }
}
