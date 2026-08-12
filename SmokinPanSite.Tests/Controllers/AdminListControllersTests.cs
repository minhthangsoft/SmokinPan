using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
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

    // Cấu hình factory riêng với AdminCredentials test và trả về client đã đăng nhập
    // (dùng chung 1 HttpClient để cookie xác thực từ login được giữ lại cho các request sau).
    // Last modified: 2026-08-12
    private static async Task<HttpClient> CreateLoggedInClientAsync(CustomWebApplicationFactory factory)
    {
        // Hash of "test-password-123" generated once via PasswordHasher<object>.
        const string testHash = "AQAAAAIAAYagAAAAEBAdpdY7APZuCcKGSn7RVfjQJt1Up4tTfVou1f8TURgKXMYKeXzqCkeNLYHX3jlJBQ=="; // real hash of "test-password-123", generated via `dotnet run --project SmokinPanSite -- hash-password test-password-123`

        var factoryWithCreds = factory.WithWebHostBuilder(builder =>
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

        var client = factoryWithCreds.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            ["Username"] = "testadmin",
            ["Password"] = "test-password-123"
        };
        var loginResponse = await client.PostAsync("/admin/login", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);

        return client;
    }

    [Fact]
    public async Task GetAdminBookings_WhenLoggedIn_ShowsSeededBookingWithBranchLabel()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = await CreateLoggedInClientAsync(scopedFactory);

        using (var scope = scopedFactory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.BookingRequests.Add(new BookingRequest
            {
                FullName = "Trần Thị B",
                Phone = "0911111111",
                Email = "b@example.com",
                Branch = Branch.HoangCau,
                ReservationDate = new DateOnly(2026, 8, 20),
                ReservationTime = new TimeOnly(18, 30),
                AdultCount = 2,
                ChildCount = 0,
                CreatedAt = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync();
        }

        var response = await client.GetAsync("/admin/bookings");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Trần Thị B", body);
        Assert.Contains("145 Hoàng Cầu", body);
    }

    [Fact]
    public async Task GetAdminContacts_WhenLoggedIn_ShowsSeededContactMessage()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = await CreateLoggedInClientAsync(scopedFactory);

        using (var scope = scopedFactory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.ContactMessages.Add(new ContactMessage
            {
                FullName = "Lê Văn C",
                Phone = "0922222222",
                Email = "c@example.com",
                Message = "Cho hỏi nhà hàng còn bàn trống tối nay không?",
                CreatedAt = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync();
        }

        var response = await client.GetAsync("/admin/contacts");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Lê Văn C", body);
    }
}
