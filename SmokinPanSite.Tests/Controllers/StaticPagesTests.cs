using System.Net;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class StaticPagesTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public StaticPagesTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/gioi-thieu", "Vị An")]
    [InlineData("/thuc-don", "Thực đơn")]
    [InlineData("/album-anh", "Phòng VIP")]
    [InlineData("/bao-mat-thong-tin", "bên thứ ba")]
    public async Task GetStaticPage_ReturnsOkAndExpectedContent(string url, string expectedText)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(expectedText, body);
    }
}
