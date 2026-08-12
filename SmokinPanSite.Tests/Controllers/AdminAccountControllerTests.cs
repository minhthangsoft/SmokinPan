using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class AdminAccountControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AdminAccountControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClientWithTestCredentials()
    {
        // Hash of "test-password-123" generated once via PasswordHasher<object>.
        const string testHash = "AQAAAAIAAYagAAAAEBAdpdY7APZuCcKGSn7RVfjQJt1Up4tTfVou1f8TURgKXMYKeXzqCkeNLYHX3jlJBQ=="; // real hash of "test-password-123", generated via `dotnet run --project SmokinPanSite -- hash-password test-password-123`

        var factoryWithCreds = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AdminCredentials:Username"] = "testadmin",
                    ["AdminCredentials:PasswordHash"] = testHash
                });
            });
        });

        return factoryWithCreds.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [Fact]
    public async Task GetLogin_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/admin/login");

        Assert.Equal(HttpStatusCode.OK, await Task.FromResult(response.StatusCode) is var status ? status : response.StatusCode);
    }

    [Fact]
    public async Task PostLogin_WrongPassword_ReturnsFormWithError()
    {
        var client = CreateClientWithTestCredentials();

        var form = new Dictionary<string, string>
        {
            ["Username"] = "testadmin",
            ["Password"] = "wrong-password"
        };
        var response = await client.PostAsync("/admin/login", new FormUrlEncodedContent(form));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Sai tài khoản hoặc mật khẩu", body);
    }

    [Fact]
    public async Task PostLogin_CorrectCredentials_RedirectsAndSetsAuthCookie()
    {
        var client = CreateClientWithTestCredentials();

        var form = new Dictionary<string, string>
        {
            ["Username"] = "testadmin",
            ["Password"] = "test-password-123"
        };
        var response = await client.PostAsync("/admin/login", new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.True(response.Headers.Contains("Set-Cookie"));
    }
}
