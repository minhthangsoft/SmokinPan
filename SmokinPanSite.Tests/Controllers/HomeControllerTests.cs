using System.Net;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class HomeControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public HomeControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHome_ReturnsOkAndContainsNavAndHeroContent()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Đặt bàn", body);
        Assert.Contains("Vị An", body);
        Assert.Contains("Gà nướng thảo mộc", body);
        Assert.Contains("Hanoi Food Review", body);
    }
}
