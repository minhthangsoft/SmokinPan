using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;

namespace SmokinPanSite.Tests;

// WebApplicationFactory dùng cho test: thay DbContext thật bằng InMemory provider,
// và bỏ qua kiểm tra antiforgery vì HttpClient test không mô phỏng round-trip cookie/token của trình duyệt thật.
// Last modified: 2026-08-12
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Tên DB InMemory cố định cho MỖI instance factory — WebApplicationFactory có thể gọi
    // ConfigureWebHost/ConfigureServices nhiều lần khi build host (mô hình minimal hosting),
    // nên nếu tạo Guid mới bên trong lambda thì client và Services resolve có thể trỏ tới
    // hai DB InMemory khác nhau. Field khởi tạo 1 lần theo instance để tránh việc đó.
    // Last modified: 2026-08-12
    private readonly string _databaseName = "TestDb-" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Gỡ toàn bộ đăng ký EF Core liên quan ApplicationDbContext (bao gồm cả
            // IDbContextOptionsConfiguration<T> — nếu chỉ gỡ DbContextOptions<T> thì cấu hình
            // UseSqlServer() gốc vẫn còn và bị áp dụng cộng dồn cùng UseInMemoryDatabase(),
            // gây lỗi "Only a single database provider can be registered").
            var descriptorsToRemove = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
                         || d.ServiceType == typeof(ApplicationDbContext)
                         || (d.ServiceType.IsGenericType
                             && d.ServiceType.GetGenericTypeDefinition() == typeof(IDbContextOptionsConfiguration<>)
                             && d.ServiceType.GenericTypeArguments[0] == typeof(ApplicationDbContext)))
                .ToList();
            foreach (var d in descriptorsToRemove)
            {
                services.Remove(d);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            var antiforgeryDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IAntiforgery));
            if (antiforgeryDescriptor is not null)
            {
                services.Remove(antiforgeryDescriptor);
            }

            services.AddSingleton<IAntiforgery, NoOpAntiforgery>();
        });
    }
}

// Antiforgery giả cho test: luôn coi request là hợp lệ vì test client không gửi cookie/token thật.
// [ValidateAntiForgeryToken] trên controller và @Html.AntiForgeryToken() trong view vẫn giữ nguyên cho môi trường thật.
// Last modified: 2026-08-12
internal sealed class NoOpAntiforgery : IAntiforgery
{
    public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext) =>
        new("test-request-token", "test-cookie-token", "__RequestVerificationToken", null);

    public AntiforgeryTokenSet GetTokens(HttpContext httpContext) =>
        new("test-request-token", "test-cookie-token", "__RequestVerificationToken", null);

    public Task<bool> IsRequestValidAsync(HttpContext httpContext) => Task.FromResult(true);

    public void SetCookieTokenAndHeader(HttpContext httpContext)
    {
    }

    public Task ValidateRequestAsync(HttpContext httpContext) => Task.CompletedTask;
}
