# Foundation & Backend Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a working ASP.NET Core MVC application with all 7 pages routable with real text content, real Đặt bàn/Liên hệ forms backed by SQL Server, and a Cookie-authenticated admin panel to view submissions — matching the design doc exactly on *behavior and content*, using Tailwind's default theme for now (not yet pixel-matched colors/spacing).

**Architecture:** Single ASP.NET Core MVC project (`SmokinPanSite`, .NET 10) + one xUnit test project (`SmokinPanSite.Tests`). EF Core Code-First against SQL Server in production; tests use the EF Core InMemory provider via a `CustomWebApplicationFactory` so no real SQL Server instance is required to run the test suite. Tailwind v4 compiled via npm into `wwwroot/css/site.css`.

**Tech Stack:** ASP.NET Core MVC (.NET 10), EF Core 10 (SqlServer + InMemory + Design), Tailwind v4 (npm/@tailwindcss/cli), xUnit + Microsoft.AspNetCore.Mvc.Testing, Cookie Authentication, `Microsoft.AspNetCore.Identity.PasswordHasher<T>` for the single admin password hash.

## Global Constraints

- Target framework: `net10.0` everywhere (both projects).
- Routes must match exactly (Vietnamese, no diacritics, hyphenated): `/`, `/gioi-thieu`, `/thuc-don`, `/dat-ban`, `/album-anh`, `/lien-he`, `/bao-mat-thong-tin`, `/admin/login`, `/admin/bookings`, `/admin/contacts`.
- No e-commerce logic, no email sending, no multi-admin, no CMS — see "Ngoài phạm vi" in `docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`.
- Every non-trivial function/method gets a 1-line comment: what it does + `// Last modified: YYYY-MM-DD` (see `docs/CODING_CONVENTIONS.md`).
- Admin credentials are never committed in plaintext — password hash goes into `dotnet user-secrets`, never into `appsettings.json`.
- Real text content only (from `docs/BUSINESS_REQUIREMENTS.md`) — no lorem ipsum.
- **Out of scope for this plan (deferred to a follow-up "Visual Pixel-Perfect Pass" plan, written after the site's screenshots/computed-CSS/assets are extracted per `docs/PLAN.md` Giai đoạn 1):** exact colors, fonts, spacing, carousels/animations matching the original pixel-for-pixel, and downloaded real images. This plan uses Tailwind's default theme and text-only content so the app is fully functional and testable now; visuals get refined once extraction data exists.

---

## Task 1: Scaffold solution

**Files:**
- Create: `SmokinPanSite.sln`
- Create: `SmokinPanSite/SmokinPanSite.csproj` (+ template-generated `Program.cs`, `appsettings.json`, `Controllers/HomeController.cs`, `Views/`, `wwwroot/`)
- Create: `SmokinPanSite.Tests/SmokinPanSite.Tests.csproj`
- Create: `.gitignore`

**Interfaces:**
- Produces: `SmokinPanSite` web project referenced by `SmokinPanSite.Tests`; `public partial class Program` marker so `WebApplicationFactory<Program>` works from the test assembly.

- [ ] **Step 1: Create the solution and both projects**

```bash
dotnet new sln -n SmokinPanSite
dotnet new mvc -n SmokinPanSite -o SmokinPanSite
dotnet new xunit -n SmokinPanSite.Tests -o SmokinPanSite.Tests
dotnet sln add SmokinPanSite/SmokinPanSite.csproj SmokinPanSite.Tests/SmokinPanSite.Tests.csproj
dotnet add SmokinPanSite.Tests/SmokinPanSite.Tests.csproj reference SmokinPanSite/SmokinPanSite.csproj
```

- [ ] **Step 2: Delete the template's placeholder Home page and Privacy page (we build our own)**

```bash
rm SmokinPanSite/Views/Home/Privacy.cshtml
rm SmokinPanSite/Controllers/HomeController.cs
rm SmokinPanSite/Views/Home/Index.cshtml
```

- [ ] **Step 3: Make `Program` public so the test project can use `WebApplicationFactory<Program>`**

At the very bottom of `SmokinPanSite/Program.cs`, add:

```csharp
public partial class Program { }
```

- [ ] **Step 4: Write `.gitignore` at repo root**

```gitignore
bin/
obj/
.vs/
node_modules/
wwwroot/css/site.css
*.user
*.suo
```

- [ ] **Step 5: Verify the empty solution builds**

Run: `dotnet build`
Expected: `Build succeeded.` (HomeController/Index deleted, so the app has zero routes yet — that's fine, we're only checking compilation)

- [ ] **Step 6: Commit**

```bash
git add SmokinPanSite.sln SmokinPanSite/ SmokinPanSite.Tests/ .gitignore
git commit -m "Scaffold ASP.NET Core MVC solution (.NET 10) with test project"
```

---

## Task 2: Tailwind v4 build pipeline

**Files:**
- Create: `SmokinPanSite/package.json`
- Create: `SmokinPanSite/Styles/input.css`
- Modify: `SmokinPanSite/wwwroot/css/site.css` (generated, gitignored)

**Interfaces:**
- Produces: `wwwroot/css/site.css` — every later view links `<link rel="stylesheet" href="~/css/site.css" />`.

- [ ] **Step 1: Init npm and install Tailwind v4**

```bash
cd SmokinPanSite
npm init -y
npm install -D tailwindcss @tailwindcss/cli
cd ..
```

- [ ] **Step 2: Create the Tailwind entry stylesheet**

`SmokinPanSite/Styles/input.css`:

```css
@import "tailwindcss";
```

- [ ] **Step 3: Add build scripts to `SmokinPanSite/package.json`**

Edit the generated `package.json` so `"scripts"` is:

```json
{
  "scripts": {
    "build:css": "tailwindcss -i ./Styles/input.css -o ./wwwroot/css/site.css --minify",
    "watch:css": "tailwindcss -i ./Styles/input.css -o ./wwwroot/css/site.css --watch"
  }
}
```

- [ ] **Step 4: Build the CSS and verify output**

```bash
cd SmokinPanSite
npm run build:css
cd ..
```

Expected: `SmokinPanSite/wwwroot/css/site.css` exists and is non-empty (Tailwind's base reset output, a few hundred bytes even before any class is used).

- [ ] **Step 5: Commit**

```bash
git add SmokinPanSite/package.json SmokinPanSite/package-lock.json SmokinPanSite/Styles/input.css
git commit -m "Add Tailwind v4 build pipeline via npm"
```

---

## Task 3: Data layer — DbContext, BookingRequest, ContactMessage, migration

**Files:**
- Create: `SmokinPanSite/Models/Branch.cs`
- Create: `SmokinPanSite/Models/BookingRequest.cs`
- Create: `SmokinPanSite/Models/ContactMessage.cs`
- Create: `SmokinPanSite/Data/ApplicationDbContext.cs`
- Modify: `SmokinPanSite/Program.cs`
- Modify: `SmokinPanSite/appsettings.json`
- Create: `SmokinPanSite.Tests/Data/ApplicationDbContextTests.cs`

**Interfaces:**
- Produces: `ApplicationDbContext` with `DbSet<BookingRequest> BookingRequests`, `DbSet<ContactMessage> ContactMessages`, both consumed by controllers in Tasks 6 and 7.

- [ ] **Step 1: Add EF Core packages**

```bash
dotnet add SmokinPanSite/SmokinPanSite.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add SmokinPanSite/SmokinPanSite.csproj package Microsoft.EntityFrameworkCore.Design
dotnet add SmokinPanSite.Tests/SmokinPanSite.Tests.csproj package Microsoft.EntityFrameworkCore.InMemory
```

- [ ] **Step 2: Write the failing test for `ApplicationDbContext`**

`SmokinPanSite.Tests/Data/ApplicationDbContextTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Data;

public class ApplicationDbContextTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SavesAndReadsBackABookingRequest()
    {
        await using var db = CreateContext();

        db.BookingRequests.Add(new BookingRequest
        {
            FullName = "Nguyễn Văn A",
            Phone = "0900000000",
            Email = "a@example.com",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 1,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();

        var saved = Assert.Single(db.BookingRequests);
        Assert.Equal("Nguyễn Văn A", saved.FullName);
        Assert.Equal(Branch.HoangCau, saved.Branch);
    }

    [Fact]
    public async Task SavesAndReadsBackAContactMessage()
    {
        await using var db = CreateContext();

        db.ContactMessages.Add(new ContactMessage
        {
            FullName = "Trần Thị B",
            Phone = "0911111111",
            Email = "b@example.com",
            Message = "Xin chào, tôi muốn hỏi về đặt bàn nhóm đông.",
            CreatedAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();

        var saved = Assert.Single(db.ContactMessages);
        Assert.Equal("Trần Thị B", saved.FullName);
    }
}
```

- [ ] **Step 3: Run the test to verify it fails (types don't exist yet)**

Run: `dotnet test SmokinPanSite.Tests --filter ApplicationDbContextTests`
Expected: FAIL — compile error, `ApplicationDbContext`/`BookingRequest`/`ContactMessage`/`Branch` not found.

- [ ] **Step 4: Create the model types**

`SmokinPanSite/Models/Branch.cs`:

```csharp
namespace SmokinPanSite.Models;

// Hai cơ sở của nhà hàng — dữ liệu tĩnh, không cần bảng riêng.
// Last modified: 2026-08-12
public enum Branch
{
    HoangCau,
    QuangTrung
}
```

`SmokinPanSite/Models/BookingRequest.cs`:

```csharp
namespace SmokinPanSite.Models;

// Một yêu cầu đặt bàn đã lưu vào DB (xem docs/BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class BookingRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Branch Branch { get; set; }
    public DateOnly ReservationDate { get; set; }
    public TimeOnly ReservationTime { get; set; }
    public int AdultCount { get; set; }
    public int ChildCount { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
```

`SmokinPanSite/Models/ContactMessage.cs`:

```csharp
namespace SmokinPanSite.Models;

// Một tin nhắn liên hệ đã lưu vào DB (xem docs/BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class ContactMessage
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
```

`SmokinPanSite/Data/ApplicationDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Models;

namespace SmokinPanSite.Data;

// EF Core DbContext cho toàn bộ dữ liệu form (đặt bàn, liên hệ).
// Last modified: 2026-08-12
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
}
```

- [ ] **Step 5: Run the test to verify it passes**

Run: `dotnet test SmokinPanSite.Tests --filter ApplicationDbContextTests`
Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 6: Register the DbContext and connection string**

`SmokinPanSite/appsettings.json` — add:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SmokinPanSite;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

`SmokinPanSite/Program.cs` — add before `builder.Build()`:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

And add the using at the top:

```csharp
using SmokinPanSite.Data;
```

- [ ] **Step 7: Create and (optionally) apply the initial migration**

```bash
dotnet tool install --global dotnet-ef || dotnet tool update --global dotnet-ef
dotnet ef migrations add InitialCreate --project SmokinPanSite --startup-project SmokinPanSite
```

Expected: a `SmokinPanSite/Migrations/` folder with `InitialCreate` files is created.

`dotnet ef database update --project SmokinPanSite --startup-project SmokinPanSite` requires a reachable SQL Server/LocalDB instance — run it if one is available locally; if not, skip it for now (the test suite uses the InMemory provider and does not need a real database).

- [ ] **Step 8: Run the full build to confirm nothing broke**

Run: `dotnet build`
Expected: `Build succeeded.`

- [ ] **Step 9: Commit**

```bash
git add SmokinPanSite/Models SmokinPanSite/Data SmokinPanSite/Migrations SmokinPanSite/Program.cs SmokinPanSite/appsettings.json SmokinPanSite.Tests/Data
git commit -m "Add EF Core data layer: BookingRequest and ContactMessage"
```

---

## Task 4: Shared layout + Trang chủ (Home)

**Files:**
- Create: `SmokinPanSite/Views/Shared/_Layout.cshtml`
- Create: `SmokinPanSite/Views/Shared/_Header.cshtml`
- Create: `SmokinPanSite/Views/Shared/_Footer.cshtml`
- Create: `SmokinPanSite/Views/_ViewStart.cshtml`
- Create: `SmokinPanSite/Views/_ViewImports.cshtml`
- Create: `SmokinPanSite/Models/HomeViewModel.cs`
- Create: `SmokinPanSite/Controllers/HomeController.cs`
- Create: `SmokinPanSite/Views/Home/Index.cshtml`
- Create: `SmokinPanSite.Tests/CustomWebApplicationFactory.cs`
- Create: `SmokinPanSite.Tests/Controllers/HomeControllerTests.cs`

**Interfaces:**
- Produces: `CustomWebApplicationFactory` (reused by every later HTTP-level test) — swaps `ApplicationDbContext` to the InMemory provider.
- Produces: `_Header`/`_Footer` partials — reused by every page via `_Layout.cshtml`.

- [ ] **Step 1: Write the failing test**

`SmokinPanSite.Tests/CustomWebApplicationFactory.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;

namespace SmokinPanSite.Tests;

// WebApplicationFactory dùng cho test: thay DbContext thật bằng InMemory provider.
// Last modified: 2026-08-12
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("TestDb-" + Guid.NewGuid()));
        });
    }
}
```

`SmokinPanSite.Tests/Controllers/HomeControllerTests.cs`:

```csharp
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
    }
}
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test SmokinPanSite.Tests --filter HomeControllerTests`
Expected: FAIL — no route matches `/` (HomeController doesn't exist yet).

- [ ] **Step 3: Add Mvc.Testing package**

```bash
dotnet add SmokinPanSite.Tests/SmokinPanSite.Tests.csproj package Microsoft.AspNetCore.Mvc.Testing
```

- [ ] **Step 4: Create `_ViewImports.cshtml` and `_ViewStart.cshtml`**

`SmokinPanSite/Views/_ViewImports.cshtml`:

```cshtml
@using SmokinPanSite
@using SmokinPanSite.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

`SmokinPanSite/Views/_ViewStart.cshtml`:

```cshtml
@{
    Layout = "_Layout";
}
```

- [ ] **Step 5: Create the header and footer partials**

`SmokinPanSite/Views/Shared/_Header.cshtml`:

```cshtml
<header class="sticky top-0 z-50 bg-white shadow-sm">
  <div class="mx-auto flex max-w-6xl items-center justify-between px-4 py-4">
    <a href="/" class="text-xl font-semibold text-emerald-800">Vị An – Cơm ngon tròn vị</a>
    <nav class="hidden gap-6 md:flex" aria-label="Điều hướng chính">
      <a href="/gioi-thieu" class="hover:text-emerald-700">Giới thiệu</a>
      <a href="/thuc-don" class="hover:text-emerald-700">Thực đơn</a>
      <a href="/dat-ban" class="hover:text-emerald-700">Đặt bàn</a>
      <a href="/album-anh" class="hover:text-emerald-700">Album ảnh</a>
      <a href="/lien-he" class="hover:text-emerald-700">Liên hệ</a>
    </nav>
    <div class="flex items-center gap-4">
      <form role="search" class="hidden md:block">
        <input type="text" name="q" placeholder="Tìm kiếm" class="rounded border border-gray-300 px-3 py-1 text-sm" />
      </form>
      <button type="button" id="cart-toggle" aria-label="Giỏ hàng" class="relative text-xl">🛒</button>
    </div>
  </div>
</header>
```

`SmokinPanSite/Views/Shared/_Footer.cshtml`:

```cshtml
<footer class="bg-emerald-950 px-4 py-10 text-emerald-100">
  <div class="mx-auto grid max-w-6xl gap-8 md:grid-cols-3">
    <div>
      <p class="text-lg font-semibold text-white">Vị An – Cơm ngon tròn vị</p>
      <p class="mt-4">Cơ sở 1: <a class="underline" href="https://goo.gl/maps/hdwEGbAYqKzmJgMz5">145 Hoàng Cầu, P. Đống Đa, Hà Nội</a></p>
      <p>Hotline: <a class="underline" href="tel:0904816145">0904 816 145</a></p>
      <p class="mt-2">Cơ sở 2: <a class="underline" href="https://maps.app.goo.gl/pqCmbXnYcq78tc6m7">37 Quang Trung, P. Cửa Nam, Hà Nội</a></p>
      <p>Hotline: <a class="underline" href="tel:0867100337">0867 100 337</a></p>
      <p class="mt-2">Email: nhahangvian@gmail.com</p>
      <p class="text-sm text-emerald-300">(Nhà hàng có chỗ để xe ô tô)</p>
    </div>
    <div>
      <p class="font-semibold text-white">Giờ mở cửa</p>
      <p>Sáng: 10h - 14h</p>
      <p>Chiều: 18h - 22h</p>
      <p>Tất cả các ngày trong tuần</p>
    </div>
    <div>
      <p class="font-semibold text-white">Mạng xã hội</p>
      <div class="mt-2 flex gap-4">
        <a href="https://www.facebook.com/nhahangvian">Facebook</a>
        <a href="https://www.tiktok.com/@nhahangvian">TikTok</a>
      </div>
    </div>
  </div>
  <div class="mx-auto mt-8 flex max-w-6xl flex-col justify-between gap-2 border-t border-emerald-800 pt-4 text-sm md:flex-row">
    <p>Copyright &copy; 2026 Vị An – Cơm ngon tròn vị. All rights reserved.</p>
    <a href="/bao-mat-thong-tin" class="underline">Bảo mật thông tin</a>
  </div>
</footer>
```

`SmokinPanSite/Views/Shared/_Layout.cshtml`:

```cshtml
<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>@ViewData["Title"] | Vị An - Cơm ngon tròn vị</title>
  <link rel="stylesheet" href="~/css/site.css" />
</head>
<body class="text-gray-800">
  <partial name="_Header" />
  <main>
    @RenderBody()
  </main>
  <partial name="_Footer" />
  @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

- [ ] **Step 6: Create the Home view model, controller, and view**

`SmokinPanSite/Models/HomeViewModel.cs`:

```csharp
namespace SmokinPanSite.Models;

public record DishHighlight(string Name, string Description, string ImageUrl);

public record Testimonial(string Quote, string CustomerName, string? Role);

public class HomeViewModel
{
    public IReadOnlyList<DishHighlight> Dishes { get; init; } = [];
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = [];
}
```

`SmokinPanSite/Controllers/HomeController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang chủ: hero, tóm tắt giới thiệu, món ăn nổi bật, đánh giá khách hàng.
// Last modified: 2026-08-12
public class HomeController : Controller
{
    // Xem docs/BUSINESS_REQUIREMENTS.md#trang-chủ cho nội dung gốc.
    // Last modified: 2026-08-12
    [HttpGet("/")]
    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            Dishes =
            [
                new DishHighlight("Gà nướng thảo mộc", "Gà được ướp thảo mộc vừa đủ, nướng chậm trên lửa để da vàng giòn, thịt mềm ngọt bên trong, hương lá thơm lan tỏa—mộc mạc mà tinh tế.", "/images/dishes/ga-nuong-thao-moc.jpg"),
                new DishHighlight("Cá quả nướng riềng mẻ", "Cá lăng được ướp giềng giã và mẻ chua dịu, nướng trên lửa vừa để dậy mùi thơm nồng, thịt cá săn chắc, béo ngọt, quyện vị chua thanh đặc trưng.", "/images/dishes/ca-qua-nuong-rieng-me.jpg"),
                new DishHighlight("Nem rán", "Nem được cuốn khéo tay, rán ngập dầu đến khi vỏ ngoài vàng ruộm, giòn tan, bên trong nhân mềm ngọt, dậy mùi thịt và gia vị quen thuộc.", "/images/dishes/nem-ran.jpg"),
                new DishHighlight("Gỏi cuốn tôm", "Tôm luộc tươi ngọt cuốn cùng bún, rau xanh và đặc biệt là phải có hành trần, một món ngon cổ truyền đậm đà bản sắc dân tộc.", "/images/dishes/goi-cuon-tom.jpg"),
            ],
            Testimonials =
            [
                new Testimonial("Nhà hàng cơm Vị An là nơi anh có thể tự tin rủ anh em bạn bè đi ăn những bữa cơm thân mật như tại nhà với những món ăn bình dân. Và sẽ là nơi anh ghé thường xuyên vào những ngày hè oi ả vì bia Sài Gòn rất mát", "A Quyết", "Doanh nhân"),
                new Testimonial("Một nơi để tìm về đúng nghĩa với mâm cơm Việt, những món ngon của bà của mẹ. Chúng mình gọi những món quen thuộc nhất nhưng đều ngon cả. Cùng bát canh cua rau mồng tơi siêu nhiều gạch cua kèm cà pháo muối giòn. Ăn xong sẽ có cả tráng miệng MIỄN PHÍ tặng kèm nữa. Quán cơm Vị An làm mình rất hài lòng", "Anh Công Vũ", "Food Blogger"),
                new Testimonial("Không gian đẹp, ấm cúng, đồ ăn ngon, phục vụ dễ thương, rất yêu thích quán cơm gia đình này", "Chị Quế", "Bác sỹ"),
                new Testimonial("Một bữa ăn thoả mãn cả về vị giác và thị giác. Không gian nhà hàng cơm Vị An phải nói là quá đẹp, góc nào cũng có hình xinh. Đồ ăn thì khỏi bàn, đúng vị gia đình nhưng lại được hình thức như nhà hàng 5 sao", "Chị Phương Anh", null),
                new Testimonial("Rất ngon, lên đồ nhanh, phục vụ 10 điểm, nhà hàng cơm ngon Vị An", "Chị Thắm", null),
                new Testimonial("Quán cơm mà không gian view hồ cứ phải gọi là xịn. Đồ ăn ngon, nên trải nghiệm set trong menu nha", "Chị Trang", "Marketer"),
                new Testimonial("Không gian bài trí đẹp, thoáng. Đồ ăn nấu rất vừa ăn sạch sẽ nhân viên nhiệt tình", "Anh Phùng", "Kinh doanh"),
                new Testimonial("Lần đầu ra HN được bạn mời đi ăn quán này khá ưng. Không gian quán sạch, mát, đẹp. Phục vụ thì rất ưng bụng", "Chị Xuân", null),
            ]
        };

        return View(model);
    }
}
```

`SmokinPanSite/Views/Home/Index.cshtml`:

```cshtml
@model HomeViewModel
@{
    ViewData["Title"] = "Trang chủ";
}

<section class="bg-emerald-50 px-4 py-16 text-center">
  <h1 class="text-3xl font-bold text-emerald-900 md:text-5xl">Vị An – Cơm ngon tròn vị</h1>
  <p class="mt-4 text-lg text-emerald-800">Nhà hàng cơm Việt, quán cơm gia đình ngon tại Hà Nội.</p>
  <a href="/dat-ban" class="mt-8 inline-block rounded bg-emerald-800 px-6 py-3 text-white hover:bg-emerald-700">Đặt bàn</a>
</section>

<section class="mx-auto max-w-4xl px-4 py-16">
  <h2 class="text-center text-2xl font-semibold text-emerald-900">Về chúng tôi</h2>
  <p class="mt-4 text-gray-700">
    Tại Vị An, triết lý của chúng tôi rất đơn giản: chia sẻ hương vị và văn hóa thưởng thức cơm Việt tới tất cả mọi người.
    Chúng tôi làm điều này bằng việc sử dụng nguồn nguyên liệu tươi sạch nhất, và chế biến chúng qua đôi tay của những người đầu bếp tận tâm.
  </p>
</section>

<section class="bg-gray-50 px-4 py-16">
  <h2 class="text-center text-2xl font-semibold text-emerald-900">Ẩm thực</h2>
  <div class="mx-auto mt-8 grid max-w-6xl gap-8 md:grid-cols-4">
    @foreach (var dish in Model.Dishes)
    {
      <article>
        <img src="@dish.ImageUrl" alt="@dish.Name" class="aspect-square w-full rounded object-cover bg-gray-200" />
        <h3 class="mt-3 font-semibold text-emerald-900">@dish.Name</h3>
        <p class="mt-1 text-sm text-gray-600">@dish.Description</p>
      </article>
    }
  </div>
</section>

<section class="mx-auto max-w-6xl px-4 py-16">
  <h2 class="text-center text-2xl font-semibold text-emerald-900">Cảm nhận khách hàng</h2>
  <div class="mt-8 grid gap-6 md:grid-cols-2 lg:grid-cols-3">
    @foreach (var t in Model.Testimonials)
    {
      <blockquote class="rounded border border-gray-200 p-4">
        <p class="text-sm text-gray-700">&ldquo;@t.Quote&rdquo;</p>
        <footer class="mt-3 text-sm font-semibold text-emerald-900">
          @t.CustomerName@(t.Role is null ? "" : $" — {t.Role}")
        </footer>
      </blockquote>
    }
  </div>
</section>
```

- [ ] **Step 7: Run test to verify it passes**

Run: `dotnet test SmokinPanSite.Tests --filter HomeControllerTests`
Expected: `Passed! - Failed: 0, Passed: 1`

- [ ] **Step 8: Run the full test suite to confirm no regressions**

Run: `dotnet test`
Expected: all tests pass.

- [ ] **Step 9: Commit**

```bash
git add SmokinPanSite/Views SmokinPanSite/Models/HomeViewModel.cs SmokinPanSite/Controllers/HomeController.cs SmokinPanSite.Tests
git commit -m "Add shared layout and Trang chủ (Home) page"
```

---

## Task 5: Static content pages (Giới thiệu, Thực đơn, Album ảnh, Bảo mật thông tin)

**Files:**
- Create: `SmokinPanSite/Controllers/AboutController.cs`
- Create: `SmokinPanSite/Views/About/Index.cshtml`
- Create: `SmokinPanSite/Controllers/MenuController.cs`
- Create: `SmokinPanSite/Views/Menu/Index.cshtml`
- Create: `SmokinPanSite/Controllers/GalleryController.cs`
- Create: `SmokinPanSite/Views/Gallery/Index.cshtml`
- Create: `SmokinPanSite/Controllers/PrivacyController.cs`
- Create: `SmokinPanSite/Views/Privacy/Index.cshtml`
- Create: `SmokinPanSite.Tests/Controllers/StaticPagesTests.cs`

**Interfaces:**
- Consumes: `CustomWebApplicationFactory` (Task 4).

- [ ] **Step 1: Write the failing tests for all four pages**

`SmokinPanSite.Tests/Controllers/StaticPagesTests.cs`:

```csharp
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
```

- [ ] **Step 2: Run to verify failure**

Run: `dotnet test SmokinPanSite.Tests --filter StaticPagesTests`
Expected: FAIL — 404 on all four routes (controllers don't exist yet).

- [ ] **Step 3: Giới thiệu (About)**

`SmokinPanSite/Controllers/AboutController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Giới thiệu: triết lý thương hiệu, giải nghĩa tên "Vị An".
// Last modified: 2026-08-12
public class AboutController : Controller
{
    [HttpGet("/gioi-thieu")]
    public IActionResult Index() => View();
}
```

`SmokinPanSite/Views/About/Index.cshtml`:

```cshtml
@{
    ViewData["Title"] = "Giới thiệu";
}

<section class="mx-auto max-w-3xl px-4 py-16">
  <h1 class="text-3xl font-bold text-emerald-900">Về chúng tôi</h1>
  <h2 class="mt-2 text-xl text-emerald-700">Nhà hàng Vị An</h2>

  <p class="mt-6 text-gray-700">
    Tại Vị An, triết lý của chúng tôi rất đơn giản: chia sẻ hương vị và văn hóa thưởng thức cơm Việt tới tất cả mọi người.
    Chúng tôi làm điều này bằng việc sử dụng nguồn nguyên liệu tươi sạch nhất, và chế biến chúng qua đôi tay của những người đầu bếp tận tâm.
  </p>
  <p class="mt-4 text-gray-700">
    Không gian tại nhà hàng cơm Vị An được lấy cảm hứng từ những giá trị truyền thống của Việt Nam kết hợp với những thứ hiện đại
    để tạo nên một cảm giác xưa cũ kết hợp cùng những thứ mới mẻ. Với chủ đạo là gỗ và cây, những thứ gắn liền nhất với thiên nhiên
    sẽ khiến trải nghiệm dùng bữa thực sự khác biệt!
  </p>

  <div class="mt-8 rounded bg-emerald-50 p-6">
    <p class="text-gray-700"><strong>Vị</strong> trong từ hương vị.</p>
    <p class="mt-2 text-gray-700"><strong>An</strong> trong từ Hán Việt có nghĩa là bình an, an yên, bình thản.</p>
    <p class="mt-2 text-gray-700">
      Vị An – chính là ý nghĩa muốn đem đến hương vị an yên, những an lành đến với mọi thực khách khi ghé thăm tại nhà hàng.
    </p>
  </div>

  <p class="mt-6 text-gray-700">
    Nỗ lực của Vị An là mang đến cho mọi thực khách những cảm nhận về văn hóa Việt thông qua ẩm thực của những bữa cơm nhà quen thuộc
    và không gian đặc biệt nơi đây. Chúc Quý khách ngon miệng và mong rằng Vị An sẽ là điểm đến quen thuộc của bạn trong thời gian tới.
    Xin cảm ơn!
  </p>
</section>
```

- [ ] **Step 4: Thực đơn (Menu, stub matching the original)**

`SmokinPanSite/Controllers/MenuController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Thực đơn: stub — bản gốc chưa liệt kê món ăn nào (xem BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class MenuController : Controller
{
    [HttpGet("/thuc-don")]
    public IActionResult Index() => View();
}
```

`SmokinPanSite/Views/Menu/Index.cshtml`:

```cshtml
@{
    ViewData["Title"] = "Thực đơn";
}

<section class="mx-auto max-w-3xl px-4 py-24 text-center">
  <h1 class="text-3xl font-bold text-emerald-900">Thực đơn</h1>
</section>
```

- [ ] **Step 5: Album ảnh (Gallery)**

`SmokinPanSite/Controllers/GalleryController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Album ảnh: 8 nhóm ảnh không gian, 2 cơ sở x 4 khu vực.
// Last modified: 2026-08-12
public class GalleryController : Controller
{
    [HttpGet("/album-anh")]
    public IActionResult Index() => View();
}
```

`SmokinPanSite/Views/Gallery/Index.cshtml`:

```cshtml
@{
    ViewData["Title"] = "Album ảnh";

    var groups = new[]
    {
        ("Album ảnh không gian quán - 37 Quang Trung", "37-quang-trung/tong-quan"),
        ("Không gian tầng 1 - 37 Quang Trung", "37-quang-trung/tang-1"),
        ("Không gian tầng 2 - 37 Quang Trung", "37-quang-trung/tang-2"),
        ("Phòng VIP - 37 Quang Trung", "37-quang-trung/phong-vip"),
        ("Album ảnh không gian quán - 145 Hoàng Cầu", "145-hoang-cau/tong-quan"),
        ("Không gian tầng 1 - 145 Hoàng Cầu", "145-hoang-cau/tang-1"),
        ("Không gian tầng 2 - 145 Hoàng Cầu", "145-hoang-cau/tang-2"),
        ("Phòng VIP - 145 Hoàng Cầu", "145-hoang-cau/phong-vip"),
    };
}

<section class="mx-auto max-w-6xl px-4 py-16">
  <h1 class="text-center text-3xl font-bold text-emerald-900">Không gian quán</h1>
  <div class="mt-8 grid gap-8 md:grid-cols-2">
    @foreach (var (title, slug) in groups)
    {
      <figure>
        <img src="/images/gallery/@(slug).jpg" alt="@title" class="aspect-video w-full rounded object-cover bg-gray-200" />
        <figcaption class="mt-2 text-sm text-gray-600">
          @title — Quý khách vui lòng Click Ảnh để xem rõ chi tiết hơn
        </figcaption>
      </figure>
    }
  </div>
</section>
```

- [ ] **Step 6: Bảo mật thông tin (Privacy)**

`SmokinPanSite/Controllers/PrivacyController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SmokinPanSite.Controllers;

// Trang Bảo mật thông tin: nội dung tĩnh, chỉ link từ Footer.
// Last modified: 2026-08-12
public class PrivacyController : Controller
{
    [HttpGet("/bao-mat-thong-tin")]
    public IActionResult Index() => View();
}
```

`SmokinPanSite/Views/Privacy/Index.cshtml`:

```cshtml
@{
    ViewData["Title"] = "Bảo mật thông tin";
}

<section class="mx-auto max-w-3xl px-4 py-16">
  <h1 class="text-3xl font-bold text-emerald-900">Bảo mật thông tin</h1>
  <p class="mt-4 text-gray-700">
    Xin vui lòng đọc chính sách bảo mật một cách cẩn thận để có được một sự hiểu biết rõ ràng về cách thức thông tin cá nhân
    của bạn được thu thập, sử dụng, bảo vệ hoặc xử lý tại Vị An.
  </p>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Những thông tin cá nhân nào được thu thập?</h2>
  <p class="mt-2 text-gray-700">
    Khi bạn đăng ký nhận bản tin, bạn có thể được yêu cầu cung cấp tên, địa chỉ email hoặc các thông tin khác của bạn để giúp
    Vị An cải thiện việc cung cấp dịch vụ, thông tin khuyến mãi.
  </p>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Khi nào thông tin được thu thập?</h2>
  <p class="mt-2 text-gray-700">Vị An chỉ thu thập thông tin khi bạn đăng ký thành viên, hoặc đăng ký nhận bản tin.</p>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Thông tin được lưu trong bao lâu?</h2>
  <p class="mt-2 text-gray-700">
    Thông tin thành viên được lưu trữ từ khi bạn đăng ký hoặc cung cấp các thông tin này cho Vị An qua các tính năng đăng ký.
    Thông tin thành viên, đăng ký sẽ được lưu trữ đến khi người dùng yêu cầu Vị An hủy các thông tin này.
  </p>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Thông tin của bạn được dùng làm gì?</h2>
  <p class="mt-2 text-gray-700">Vị An có thể sử dụng các thông tin thu thập từ bạn cho các mục đích sau:</p>
  <ul class="mt-2 list-disc pl-6 text-gray-700">
    <li>Nâng cao chất lượng bài viết của Website.</li>
    <li>Để gửi email định kỳ về địa chỉ mail của bạn cho các cập nhật khuyến mại, giảm giá.</li>
  </ul>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Bảo vệ thông tin khách truy cập</h2>
  <p class="mt-2 text-gray-700">Vị An sử dụng chứng chỉ SSL trong kết nối để bảo mật thông tin khách hàng trên website.</p>

  <h2 class="mt-8 text-lg font-semibold text-emerald-900">Các bên thứ ba</h2>
  <p class="mt-2 text-gray-700">Vị An không bán, trao đổi hoặc chuyển giao các thông tin đăng ký của bạn cho bất kỳ bên thứ ba nào.</p>
</section>
```

- [ ] **Step 7: Run tests to verify they pass**

Run: `dotnet test SmokinPanSite.Tests --filter StaticPagesTests`
Expected: `Passed! - Failed: 0, Passed: 4`

- [ ] **Step 8: Commit**

```bash
git add SmokinPanSite/Controllers/AboutController.cs SmokinPanSite/Controllers/MenuController.cs SmokinPanSite/Controllers/GalleryController.cs SmokinPanSite/Controllers/PrivacyController.cs SmokinPanSite/Views/About SmokinPanSite/Views/Menu SmokinPanSite/Views/Gallery SmokinPanSite/Views/Privacy SmokinPanSite.Tests/Controllers/StaticPagesTests.cs
git commit -m "Add static content pages: Gioi thieu, Thuc don, Album anh, Bao mat thong tin"
```

---

## Task 6: Đặt bàn (Booking) form

**Files:**
- Create: `SmokinPanSite/Models/BookingFormViewModel.cs`
- Create: `SmokinPanSite/Controllers/BookingController.cs`
- Create: `SmokinPanSite/Views/Booking/Index.cshtml`
- Create: `SmokinPanSite.Tests/Controllers/BookingControllerTests.cs`

**Interfaces:**
- Consumes: `ApplicationDbContext` (Task 3), `CustomWebApplicationFactory` (Task 4).
- Produces: `POST /dat-ban/dat` — saves a `BookingRequest` row.

- [ ] **Step 1: Write the failing tests**

`SmokinPanSite.Tests/Controllers/BookingControllerTests.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class BookingControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public BookingControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBooking_ReturnsFormWithLocationOptions()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/dat-ban");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Hoàng Cầu", body);
        Assert.Contains("Quang Trung", body);
    }

    [Fact]
    public void ValidModel_PassesDataAnnotationValidation()
    {
        var model = new BookingFormViewModel
        {
            FullName = "Nguyễn Văn A",
            Phone = "0900000000",
            Email = "a@example.com",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 0
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.True(isValid, string.Join(", ", results.Select(r => r.ErrorMessage)));
    }

    [Fact]
    public void MissingFullNameAndInvalidEmail_FailsDataAnnotationValidation()
    {
        var model = new BookingFormViewModel
        {
            FullName = "",
            Phone = "0900000000",
            Email = "not-an-email",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 0
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(BookingFormViewModel.FullName)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(BookingFormViewModel.Email)));
    }

    [Fact]
    public async Task PostSubmit_ValidBooking_SavesToDatabaseAndRedirects()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = scopedFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            ["FullName"] = "Nguyễn Văn A",
            ["Phone"] = "0900000000",
            ["Email"] = "a@example.com",
            ["Branch"] = "HoangCau",
            ["ReservationDate"] = "2026-08-20",
            ["ReservationTime"] = "18:30",
            ["AdultCount"] = "2",
            ["ChildCount"] = "0"
        };

        var response = await client.PostAsync("/dat-ban/dat", new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var scope = scopedFactory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Single(db.BookingRequests);
    }
}
```

Note: `PostSubmit_ValidBooking_SavesToDatabaseAndRedirects` builds a fresh `CustomWebApplicationFactory` (rather than reusing the shared one from `IClassFixture`) so its InMemory database doesn't get asserted against by other tests running in parallel — add `using Microsoft.Extensions.DependencyInjection;` at the top.

- [ ] **Step 2: Run to verify failure**

Run: `dotnet test SmokinPanSite.Tests --filter BookingControllerTests`
Expected: FAIL — compile errors (`BookingFormViewModel` doesn't exist) and 404s.

- [ ] **Step 3: Create the view model**

`SmokinPanSite/Models/BookingFormViewModel.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace SmokinPanSite.Models;

// Dữ liệu form Đặt bàn — validate rồi map sang BookingRequest khi lưu DB.
// Last modified: 2026-08-12
public class BookingFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn cơ sở")]
    public Branch Branch { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày đặt bàn")]
    public DateOnly ReservationDate { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ đặt bàn")]
    public TimeOnly ReservationTime { get; set; }

    [Range(1, 50, ErrorMessage = "Số người lớn phải từ 1 đến 50")]
    public int AdultCount { get; set; } = 1;

    [Range(0, 50, ErrorMessage = "Số trẻ em không hợp lệ")]
    public int ChildCount { get; set; }

    public string? Note { get; set; }
}
```

- [ ] **Step 4: Create the controller**

`SmokinPanSite/Controllers/BookingController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Data;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Đặt bàn: hiển thị form (GET) và lưu yêu cầu vào DB (POST), không gửi email.
// Last modified: 2026-08-12
[Route("dat-ban")]
public class BookingController : Controller
{
    private readonly ApplicationDbContext _db;

    public BookingController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Hiển thị form đặt bàn trống, hoặc thông báo thành công sau khi submit (TempData).
    // Last modified: 2026-08-12
    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new BookingFormViewModel { AdultCount = 1 });
    }

    // Validate và lưu yêu cầu đặt bàn; Post/Redirect/Get để tránh submit lại khi F5.
    // Last modified: 2026-08-12
    [HttpPost("dat")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(BookingFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        _db.BookingRequests.Add(new BookingRequest
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Branch = model.Branch,
            ReservationDate = model.ReservationDate,
            ReservationTime = model.ReservationTime,
            AdultCount = model.AdultCount,
            ChildCount = model.ChildCount,
            Note = model.Note,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["BookingSuccess"] = true;
        return RedirectToAction(nameof(Index));
    }
}
```

- [ ] **Step 5: Create the view**

`SmokinPanSite/Views/Booking/Index.cshtml`:

```cshtml
@model BookingFormViewModel
@{
    ViewData["Title"] = "Đặt bàn";
}

<section class="mx-auto max-w-2xl px-4 py-16">
  <h1 class="text-3xl font-bold text-emerald-900">Đặt bàn</h1>
  <p class="mt-2 text-gray-700">Đặt bàn trước sẽ giúp quý khách lựa chọn được chỗ ngồi ưng ý và sự chuẩn bị chu đáo nhất.</p>

  @if (TempData["BookingSuccess"] is true)
  {
    <div class="mt-6 rounded bg-emerald-100 p-4 text-emerald-800">
      Cảm ơn quý khách! Yêu cầu đặt bàn đã được ghi nhận, nhà hàng sẽ liên hệ xác nhận sớm nhất.
    </div>
  }

  <form asp-controller="Booking" asp-action="Submit" method="post" class="mt-8 space-y-4">
    @Html.AntiForgeryToken()

    <div>
      <label asp-for="FullName" class="block text-sm font-medium text-gray-700">Họ tên</label>
      <input asp-for="FullName" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
      <span asp-validation-for="FullName" class="text-sm text-red-600"></span>
    </div>

    <div class="grid grid-cols-2 gap-4">
      <div>
        <label asp-for="Phone" class="block text-sm font-medium text-gray-700">Số điện thoại</label>
        <input asp-for="Phone" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="Phone" class="text-sm text-red-600"></span>
      </div>
      <div>
        <label asp-for="Email" class="block text-sm font-medium text-gray-700">Email</label>
        <input asp-for="Email" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="Email" class="text-sm text-red-600"></span>
      </div>
    </div>

    <div>
      <label asp-for="Branch" class="block text-sm font-medium text-gray-700">Địa điểm</label>
      <select asp-for="Branch" class="mt-1 w-full rounded border border-gray-300 px-3 py-2">
        <option value="HoangCau">Cơ sở 1: 145 Hoàng Cầu, Q. Đống Đa, Hà Nội</option>
        <option value="QuangTrung">Cơ sở 2: 37 Quang Trung, Q. Hoàn Kiếm, Hà Nội</option>
      </select>
    </div>

    <div class="grid grid-cols-2 gap-4">
      <div>
        <label asp-for="ReservationDate" class="block text-sm font-medium text-gray-700">Ngày</label>
        <input asp-for="ReservationDate" type="date" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="ReservationDate" class="text-sm text-red-600"></span>
      </div>
      <div>
        <label asp-for="ReservationTime" class="block text-sm font-medium text-gray-700">Giờ</label>
        <input asp-for="ReservationTime" type="time" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="ReservationTime" class="text-sm text-red-600"></span>
      </div>
    </div>

    <div class="grid grid-cols-2 gap-4">
      <div>
        <label asp-for="AdultCount" class="block text-sm font-medium text-gray-700">Người lớn</label>
        <input asp-for="AdultCount" type="number" min="1" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="AdultCount" class="text-sm text-red-600"></span>
      </div>
      <div>
        <label asp-for="ChildCount" class="block text-sm font-medium text-gray-700">Trẻ em</label>
        <input asp-for="ChildCount" type="number" min="0" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="ChildCount" class="text-sm text-red-600"></span>
      </div>
    </div>

    <div>
      <label asp-for="Note" class="block text-sm font-medium text-gray-700">Ghi chú</label>
      <textarea asp-for="Note" rows="3" class="mt-1 w-full rounded border border-gray-300 px-3 py-2"></textarea>
    </div>

    <p class="text-sm text-gray-500">
      Quý khách vui lòng đến trước thời gian đặt 15 phút để nhà hàng phục vụ quý khách được tốt nhất. Cảm ơn quý khách!
    </p>

    <button type="submit" class="rounded bg-emerald-800 px-6 py-3 text-white hover:bg-emerald-700">Gửi yêu cầu đặt bàn</button>
  </form>
</section>
```

- [ ] **Step 6: Run tests to verify they pass**

Run: `dotnet test SmokinPanSite.Tests --filter BookingControllerTests`
Expected: `Passed! - Failed: 0, Passed: 4`

- [ ] **Step 7: Commit**

```bash
git add SmokinPanSite/Models/BookingFormViewModel.cs SmokinPanSite/Controllers/BookingController.cs SmokinPanSite/Views/Booking SmokinPanSite.Tests/Controllers/BookingControllerTests.cs
git commit -m "Add Dat ban (Booking) form with SQL Server-backed submission"
```

---

## Task 7: Liên hệ (Contact) form

**Files:**
- Create: `SmokinPanSite/Models/ContactFormViewModel.cs`
- Create: `SmokinPanSite/Controllers/ContactController.cs`
- Create: `SmokinPanSite/Views/Contact/Index.cshtml`
- Create: `SmokinPanSite.Tests/Controllers/ContactControllerTests.cs`

**Interfaces:**
- Consumes: `ApplicationDbContext` (Task 3), `CustomWebApplicationFactory` (Task 4).
- Produces: `POST /lien-he/gui` — saves a `ContactMessage` row.

This mirrors Task 6's pattern exactly (same TDD flow: write failing tests, then ViewModel, then Controller, then View).

- [ ] **Step 1: Write the failing tests**

`SmokinPanSite.Tests/Controllers/ContactControllerTests.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class ContactControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ContactControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetContact_ReturnsRestaurantInfoAndForm()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/lien-he");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("nhahangvian@gmail.com", body);
    }

    [Fact]
    public void MissingMessage_FailsDataAnnotationValidation()
    {
        var model = new ContactFormViewModel
        {
            FullName = "Trần Thị B",
            Phone = "0911111111",
            Email = "b@example.com",
            Message = ""
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ContactFormViewModel.Message)));
    }

    [Fact]
    public async Task PostSubmit_ValidMessage_SavesToDatabaseAndRedirects()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = scopedFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            ["FullName"] = "Trần Thị B",
            ["Phone"] = "0911111111",
            ["Email"] = "b@example.com",
            ["Message"] = "Nhà hàng có nhận đặt tiệc 20 người không ạ?"
        };

        var response = await client.PostAsync("/lien-he/gui", new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var scope = scopedFactory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Single(db.ContactMessages);
    }
}
```

- [ ] **Step 2: Run to verify failure**

Run: `dotnet test SmokinPanSite.Tests --filter ContactControllerTests`
Expected: FAIL — compile error / 404s.

- [ ] **Step 3: Create the view model**

`SmokinPanSite/Models/ContactFormViewModel.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace SmokinPanSite.Models;

// Dữ liệu form Liên hệ — validate rồi map sang ContactMessage khi lưu DB.
// Last modified: 2026-08-12
public class ContactFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung")]
    public string Message { get; set; } = string.Empty;
}
```

- [ ] **Step 4: Create the controller**

`SmokinPanSite/Controllers/ContactController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Data;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Liên hệ: hiển thị thông tin nhà hàng + form (GET), lưu tin nhắn vào DB (POST), không gửi email.
// Last modified: 2026-08-12
[Route("lien-he")]
public class ContactController : Controller
{
    private readonly ApplicationDbContext _db;

    public ContactController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new ContactFormViewModel());
    }

    // Validate và lưu tin nhắn liên hệ; Post/Redirect/Get để tránh submit lại khi F5.
    // Last modified: 2026-08-12
    [HttpPost("gui")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        _db.ContactMessages.Add(new ContactMessage
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Message = model.Message,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["ContactSuccess"] = true;
        return RedirectToAction(nameof(Index));
    }
}
```

- [ ] **Step 5: Create the view**

`SmokinPanSite/Views/Contact/Index.cshtml`:

```cshtml
@model ContactFormViewModel
@{
    ViewData["Title"] = "Liên hệ";
}

<section class="mx-auto max-w-2xl px-4 py-16">
  <h1 class="text-3xl font-bold text-emerald-900">Liên hệ</h1>
  <p class="mt-2 text-gray-700">Rất vui khi được nhận thông tin của quý khách</p>

  <div class="mt-6 rounded bg-gray-50 p-4 text-sm text-gray-700">
    <p><strong>Vị An – Cơm ngon tròn vị</strong></p>
    <p class="mt-2">Cơ sở 1: 145 Hoàng Cầu, Q. Đống Đa, Hà Nội — Hotline: 0904 816 145</p>
    <p>Cơ sở 2: 37 Quang Trung, Q. Hoàn Kiếm, Hà Nội — Hotline: 0867 100 337</p>
    <p class="mt-2">Email: nhahangvian@gmail.com</p>
    <p>Website: https://nhahangvian.com</p>
  </div>

  @if (TempData["ContactSuccess"] is true)
  {
    <div class="mt-6 rounded bg-emerald-100 p-4 text-emerald-800">
      Cảm ơn quý khách! Tin nhắn đã được gửi, nhà hàng sẽ phản hồi sớm nhất.
    </div>
  }

  <form asp-controller="Contact" asp-action="Submit" method="post" class="mt-8 space-y-4">
    @Html.AntiForgeryToken()

    <div>
      <label asp-for="FullName" class="block text-sm font-medium text-gray-700">Họ tên</label>
      <input asp-for="FullName" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
      <span asp-validation-for="FullName" class="text-sm text-red-600"></span>
    </div>

    <div class="grid grid-cols-2 gap-4">
      <div>
        <label asp-for="Phone" class="block text-sm font-medium text-gray-700">Số điện thoại</label>
        <input asp-for="Phone" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="Phone" class="text-sm text-red-600"></span>
      </div>
      <div>
        <label asp-for="Email" class="block text-sm font-medium text-gray-700">Email</label>
        <input asp-for="Email" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
        <span asp-validation-for="Email" class="text-sm text-red-600"></span>
      </div>
    </div>

    <div>
      <label asp-for="Message" class="block text-sm font-medium text-gray-700">Nội dung</label>
      <textarea asp-for="Message" rows="4" class="mt-1 w-full rounded border border-gray-300 px-3 py-2"></textarea>
      <span asp-validation-for="Message" class="text-sm text-red-600"></span>
    </div>

    <button type="submit" class="rounded bg-emerald-800 px-6 py-3 text-white hover:bg-emerald-700">Gửi liên hệ</button>
  </form>
</section>
```

- [ ] **Step 6: Run tests to verify they pass**

Run: `dotnet test SmokinPanSite.Tests --filter ContactControllerTests`
Expected: `Passed! - Failed: 0, Passed: 3`

- [ ] **Step 7: Commit**

```bash
git add SmokinPanSite/Models/ContactFormViewModel.cs SmokinPanSite/Controllers/ContactController.cs SmokinPanSite/Views/Contact SmokinPanSite.Tests/Controllers/ContactControllerTests.cs
git commit -m "Add Lien he (Contact) form with SQL Server-backed submission"
```

---

## Task 8: Admin auth infrastructure (Cookie Authentication + password hasher)

**Files:**
- Create: `SmokinPanSite/Options/AdminCredentialsOptions.cs`
- Modify: `SmokinPanSite/Program.cs`
- Create: `SmokinPanSite.Tests/AdminPasswordHasherTests.cs`

**Interfaces:**
- Produces: `AdminCredentialsOptions` (bound from config section `"AdminCredentials"`, `Username` + `PasswordHash`), `IPasswordHasher<object>` registered in DI — both consumed by Task 9's login action.
- Produces: `dotnet run -- hash-password <password>` CLI utility to generate the initial admin password hash.

- [ ] **Step 1: Write the failing test for password hashing round-trip**

`SmokinPanSite.Tests/AdminPasswordHasherTests.cs`:

```csharp
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace SmokinPanSite.Tests;

public class AdminPasswordHasherTests
{
    [Fact]
    public void HashPassword_ThenVerify_Succeeds()
    {
        var hasher = new PasswordHasher<object>();
        var hash = hasher.HashPassword(new object(), "Correct-Horse-Battery-Staple");

        var result = hasher.VerifyHashedPassword(new object(), hash, "Correct-Horse-Battery-Staple");

        Assert.Equal(PasswordVerificationResult.Success, result);
    }

    [Fact]
    public void HashPassword_ThenVerifyWithWrongPassword_Fails()
    {
        var hasher = new PasswordHasher<object>();
        var hash = hasher.HashPassword(new object(), "Correct-Horse-Battery-Staple");

        var result = hasher.VerifyHashedPassword(new object(), hash, "wrong-password");

        Assert.Equal(PasswordVerificationResult.Failed, result);
    }
}
```

- [ ] **Step 2: Run to verify it fails**

Run: `dotnet test SmokinPanSite.Tests --filter AdminPasswordHasherTests`
Expected: FAIL — `PasswordHasher<T>` not referenced yet (missing `using`/project doesn't need a package, it ships in the ASP.NET Core shared framework, but the test project must target `Microsoft.NET.Sdk.Web`-compatible framework refs — see Step 3).

- [ ] **Step 3: Ensure the test project can see `Microsoft.AspNetCore.Identity`**

Since `SmokinPanSite.Tests` already references `SmokinPanSite` (an `Microsoft.NET.Sdk.Web` project), the `Microsoft.AspNetCore.Identity` namespace (part of the shared framework) is already available transitively. No package install needed. Re-run:

Run: `dotnet test SmokinPanSite.Tests --filter AdminPasswordHasherTests`
Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 4: Create the options class**

`SmokinPanSite/Options/AdminCredentialsOptions.cs`:

```csharp
namespace SmokinPanSite.Options;

// Cấu hình tài khoản admin duy nhất — Username + PasswordHash lấy từ user-secrets, không commit plaintext.
// Last modified: 2026-08-12
public class AdminCredentialsOptions
{
    public const string SectionName = "AdminCredentials";

    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
```

- [ ] **Step 5: Wire up Cookie Authentication, options binding, and the password hasher in `Program.cs`**

Add these `using` statements near the top of `SmokinPanSite/Program.cs`:

```csharp
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using SmokinPanSite.Options;
```

Add this CLI branch as the very first lines inside `Program.cs`, before `var builder = WebApplication.CreateBuilder(args);`:

```csharp
if (args.Length == 2 && args[0] == "hash-password")
{
    var hasher = new PasswordHasher<object>();
    Console.WriteLine(hasher.HashPassword(new object(), args[1]));
    return;
}
```

Add before `builder.Build()`:

```csharp
builder.Services.Configure<AdminCredentialsOptions>(
    builder.Configuration.GetSection(AdminCredentialsOptions.SectionName));
builder.Services.AddSingleton<IPasswordHasher<object>, PasswordHasher<object>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
    });
builder.Services.AddAuthorization();
```

Add after `app.UseRouting()` and before `app.MapControllerRoute(...)`/`app.UseAuthorization()` (the MVC template already calls `app.UseAuthorization()` once — insert `app.UseAuthentication();` immediately before that existing line):

```csharp
app.UseAuthentication();
```

- [ ] **Step 6: Generate the initial admin password hash and store it in user secrets**

```bash
cd SmokinPanSite
dotnet user-secrets init
dotnet run -- hash-password "ChangeThisPassword123!"
```

Copy the printed hash, then:

```bash
dotnet user-secrets set "AdminCredentials:Username" "admin"
dotnet user-secrets set "AdminCredentials:PasswordHash" "<paste the printed hash here>"
cd ..
```

- [ ] **Step 7: Run the full test suite to confirm no regressions**

Run: `dotnet test`
Expected: all tests pass.

- [ ] **Step 8: Commit**

```bash
git add SmokinPanSite/Options SmokinPanSite/Program.cs SmokinPanSite.Tests/AdminPasswordHasherTests.cs
git commit -m "Add Cookie Authentication and admin password hasher infrastructure"
```

---

## Task 9: Admin login/logout

**Files:**
- Create: `SmokinPanSite/Models/AdminLoginViewModel.cs`
- Create: `SmokinPanSite/Controllers/AdminAccountController.cs`
- Create: `SmokinPanSite/Views/AdminAccount/Login.cshtml`
- Create: `SmokinPanSite/Views/Shared/_AdminLayout.cshtml`
- Create: `SmokinPanSite.Tests/Controllers/AdminAccountControllerTests.cs`

**Interfaces:**
- Consumes: `AdminCredentialsOptions`, `IPasswordHasher<object>` (Task 8).
- Produces: authenticated Cookie session — consumed by `[Authorize]` on Task 10's controllers.

- [ ] **Step 1: Write the failing tests**

`SmokinPanSite.Tests/Controllers/AdminAccountControllerTests.cs`:

```csharp
using System.Net;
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
        const string testHash = "AQAAAAIAAYagAAAAEAplaceholder"; // replaced with a real hash in Step 2 below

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
}
```

- [ ] **Step 2: Generate a real password hash for the test above**

Run: `dotnet run --project SmokinPanSite -- hash-password test-password-123`

Copy the printed hash and replace the `testHash` placeholder value in `AdminAccountControllerTests.cs` (the `"AQAAAAIAAYagAAAAEAplaceholder"` string) with the real printed value — this is test fixture data, not a plan placeholder; every hash is unique per run because `PasswordHasher` salts randomly, so this step must be done by hand once the code exists.

Also add a passing-case test now that a real hash is available, appended to the same test class:

```csharp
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
```

- [ ] **Step 3: Run to verify failure**

Run: `dotnet test SmokinPanSite.Tests --filter AdminAccountControllerTests`
Expected: FAIL — 404s (`AdminAccountController` doesn't exist yet).

- [ ] **Step 4: Create the view model**

`SmokinPanSite/Models/AdminLoginViewModel.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace SmokinPanSite.Models;

// Dữ liệu form đăng nhập admin.
// Last modified: 2026-08-12
public class AdminLoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string Password { get; set; } = string.Empty;
}
```

- [ ] **Step 5: Create the controller**

`SmokinPanSite/Controllers/AdminAccountController.cs`:

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SmokinPanSite.Models;
using SmokinPanSite.Options;

namespace SmokinPanSite.Controllers;

// Đăng nhập/đăng xuất cho tài khoản admin duy nhất (Cookie Authentication).
// Last modified: 2026-08-12
[Route("admin")]
public class AdminAccountController : Controller
{
    private readonly AdminCredentialsOptions _credentials;
    private readonly IPasswordHasher<object> _passwordHasher;

    public AdminAccountController(IOptions<AdminCredentialsOptions> credentials, IPasswordHasher<object> passwordHasher)
    {
        _credentials = credentials.Value;
        _passwordHasher = passwordHasher;
    }

    [HttpGet("login")]
    public IActionResult Login() => View(new AdminLoginViewModel());

    // Kiểm tra username + password hash, thiết lập cookie xác thực nếu đúng.
    // Last modified: 2026-08-12
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usernameMatches = string.Equals(model.Username, _credentials.Username, StringComparison.Ordinal);
        var passwordResult = _passwordHasher.VerifyHashedPassword(new object(), _credentials.PasswordHash, model.Password);

        if (!usernameMatches || passwordResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Sai tài khoản hoặc mật khẩu");
            return View(model);
        }

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, model.Username) },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "AdminBookings");
    }

    // Xoá cookie xác thực admin.
    // Last modified: 2026-08-12
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
```

- [ ] **Step 6: Create a minimal admin layout and the login view**

`SmokinPanSite/Views/Shared/_AdminLayout.cshtml`:

```cshtml
<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>@ViewData["Title"] | Admin Vị An</title>
  <link rel="stylesheet" href="~/css/site.css" />
</head>
<body class="bg-gray-100 text-gray-800">
  <div class="mx-auto max-w-5xl px-4 py-8">
    @RenderBody()
  </div>
</body>
</html>
```

`SmokinPanSite/Views/AdminAccount/Login.cshtml`:

```cshtml
@model AdminLoginViewModel
@{
    ViewData["Title"] = "Đăng nhập Admin";
    Layout = "_AdminLayout";
}

<div class="mx-auto max-w-sm rounded bg-white p-6 shadow">
  <h1 class="text-xl font-semibold text-emerald-900">Đăng nhập Admin</h1>

  <div asp-validation-summary="ModelOnly" class="mt-2 text-sm text-red-600"></div>

  <form asp-controller="AdminAccount" asp-action="Login" method="post" class="mt-4 space-y-4">
    @Html.AntiForgeryToken()

    <div>
      <label asp-for="Username" class="block text-sm font-medium text-gray-700">Tên đăng nhập</label>
      <input asp-for="Username" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
    </div>
    <div>
      <label asp-for="Password" class="block text-sm font-medium text-gray-700">Mật khẩu</label>
      <input asp-for="Password" type="password" class="mt-1 w-full rounded border border-gray-300 px-3 py-2" />
    </div>

    <button type="submit" class="w-full rounded bg-emerald-800 px-4 py-2 text-white hover:bg-emerald-700">Đăng nhập</button>
  </form>
</div>
```

- [ ] **Step 7: Run tests to verify they pass**

Run: `dotnet test SmokinPanSite.Tests --filter AdminAccountControllerTests`
Expected: `Passed! - Failed: 0, Passed: 3`

- [ ] **Step 8: Commit**

```bash
git add SmokinPanSite/Models/AdminLoginViewModel.cs SmokinPanSite/Controllers/AdminAccountController.cs SmokinPanSite/Views/AdminAccount SmokinPanSite/Views/Shared/_AdminLayout.cshtml SmokinPanSite.Tests/Controllers/AdminAccountControllerTests.cs
git commit -m "Add admin login/logout with Cookie Authentication"
```

---

## Task 10: Admin bookings & contacts list

**Files:**
- Create: `SmokinPanSite/Controllers/AdminBookingsController.cs`
- Create: `SmokinPanSite/Views/AdminBookings/Index.cshtml`
- Create: `SmokinPanSite/Controllers/AdminContactsController.cs`
- Create: `SmokinPanSite/Views/AdminContacts/Index.cshtml`
- Create: `SmokinPanSite.Tests/Controllers/AdminListControllersTests.cs`

**Interfaces:**
- Consumes: `ApplicationDbContext` (Task 3), Cookie Authentication (Task 8/9).

- [ ] **Step 1: Write the failing tests**

`SmokinPanSite.Tests/Controllers/AdminListControllersTests.cs`:

```csharp
using System.Net;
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
```

- [ ] **Step 2: Run to verify failure**

Run: `dotnet test SmokinPanSite.Tests --filter AdminListControllersTests`
Expected: FAIL — routes return 404 instead of a redirect (controllers don't exist yet).

- [ ] **Step 3: Create the bookings list controller and view**

`SmokinPanSite/Controllers/AdminBookingsController.cs`:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;

namespace SmokinPanSite.Controllers;

// Danh sách yêu cầu đặt bàn cho admin xem, mới nhất trước.
// Last modified: 2026-08-12
[Authorize]
[Route("admin/bookings")]
public class AdminBookingsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminBookingsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var bookings = await _db.BookingRequests
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(bookings);
    }
}
```

`SmokinPanSite/Views/AdminBookings/Index.cshtml`:

```cshtml
@model IReadOnlyList<BookingRequest>
@{
    ViewData["Title"] = "Yêu cầu đặt bàn";
    Layout = "_AdminLayout";
}

<h1 class="text-xl font-semibold text-emerald-900">Yêu cầu đặt bàn</h1>

<table class="mt-4 w-full border-collapse bg-white text-sm shadow">
  <thead>
    <tr class="border-b bg-gray-50 text-left">
      <th class="px-4 py-2">Ngày gửi</th>
      <th class="px-4 py-2">Họ tên</th>
      <th class="px-4 py-2">SĐT</th>
      <th class="px-4 py-2">Cơ sở</th>
      <th class="px-4 py-2">Ngày/Giờ đặt</th>
      <th class="px-4 py-2">Số khách</th>
    </tr>
  </thead>
  <tbody>
    @foreach (var b in Model)
    {
      <tr class="border-b">
        <td class="px-4 py-2">@b.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")</td>
        <td class="px-4 py-2">@b.FullName</td>
        <td class="px-4 py-2">@b.Phone</td>
        <td class="px-4 py-2">@(b.Branch == Branch.HoangCau ? "145 Hoàng Cầu" : "37 Quang Trung")</td>
        <td class="px-4 py-2">@b.ReservationDate.ToString("dd/MM/yyyy") @b.ReservationTime.ToString("HH:mm")</td>
        <td class="px-4 py-2">@b.AdultCount người lớn, @b.ChildCount trẻ em</td>
      </tr>
    }
  </tbody>
</table>
```

- [ ] **Step 4: Create the contacts list controller and view**

`SmokinPanSite/Controllers/AdminContactsController.cs`:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;

namespace SmokinPanSite.Controllers;

// Danh sách tin nhắn liên hệ cho admin xem, mới nhất trước.
// Last modified: 2026-08-12
[Authorize]
[Route("admin/contacts")]
public class AdminContactsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminContactsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var messages = await _db.ContactMessages
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return View(messages);
    }
}
```

`SmokinPanSite/Views/AdminContacts/Index.cshtml`:

```cshtml
@model IReadOnlyList<ContactMessage>
@{
    ViewData["Title"] = "Tin nhắn liên hệ";
    Layout = "_AdminLayout";
}

<h1 class="text-xl font-semibold text-emerald-900">Tin nhắn liên hệ</h1>

<table class="mt-4 w-full border-collapse bg-white text-sm shadow">
  <thead>
    <tr class="border-b bg-gray-50 text-left">
      <th class="px-4 py-2">Ngày gửi</th>
      <th class="px-4 py-2">Họ tên</th>
      <th class="px-4 py-2">SĐT</th>
      <th class="px-4 py-2">Email</th>
      <th class="px-4 py-2">Nội dung</th>
    </tr>
  </thead>
  <tbody>
    @foreach (var c in Model)
    {
      <tr class="border-b">
        <td class="px-4 py-2">@c.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")</td>
        <td class="px-4 py-2">@c.FullName</td>
        <td class="px-4 py-2">@c.Phone</td>
        <td class="px-4 py-2">@c.Email</td>
        <td class="px-4 py-2">@c.Message</td>
      </tr>
    }
  </tbody>
</table>
```

- [ ] **Step 5: Run tests to verify they pass**

Run: `dotnet test SmokinPanSite.Tests --filter AdminListControllersTests`
Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 6: Commit**

```bash
git add SmokinPanSite/Controllers/AdminBookingsController.cs SmokinPanSite/Views/AdminBookings SmokinPanSite/Controllers/AdminContactsController.cs SmokinPanSite/Views/AdminContacts SmokinPanSite.Tests/Controllers/AdminListControllersTests.cs
git commit -m "Add admin bookings and contacts list pages, protected by Authorize"
```

---

## Task 11: Final wrap-up

**Files:**
- Modify: `docs/PLAN.md`

- [ ] **Step 1: Run the full build**

Run: `dotnet build`
Expected: `Build succeeded.`

- [ ] **Step 2: Run the full test suite**

Run: `dotnet test`
Expected: all tests across every test class pass, zero failures.

- [ ] **Step 3: Rebuild CSS**

```bash
cd SmokinPanSite
npm run build:css
cd ..
```

Expected: `wwwroot/css/site.css` regenerated without errors.

- [ ] **Step 4: Manually smoke-test the app**

```bash
dotnet run --project SmokinPanSite
```

Visit `http://localhost:5000` (or the port printed in the console) and manually click through all 7 public pages plus `/admin/login` → log in with the credentials set in Task 8 Step 6 → confirm `/admin/bookings` and `/admin/contacts` load and reflect any test submissions made through the public forms.

- [ ] **Step 5: Update `docs/PLAN.md`**

Mark every checkbox in "Giai đoạn 2 — Nền tảng dự án" and "Giai đoạn 3 — Xây từng trang" as `✅`. Leave "Giai đoạn 1" (screenshots/CSS/asset extraction), "Giai đoạn 4", and "Giai đoạn 5" as `⬜` — those belong to the follow-up Visual Pixel-Perfect Pass plan.

- [ ] **Step 6: Commit**

```bash
git add docs/PLAN.md
git commit -m "Mark Foundation & Backend plan complete in docs/PLAN.md"
```

---

## Self-Review Notes

- **Spec coverage:** every route, entity, admin behavior, and error-handling rule from `docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md` maps to a task above. Visual pixel-matching (colors, fonts, exact spacing/animations, real downloaded images) is explicitly deferred — see "Global Constraints" — to a follow-up plan written after the extraction work in `docs/PLAN.md` Giai đoạn 1.
- **Placeholder scan:** no `TBD`/`TODO` remain; the one intentional placeholder string (`AQAAAAIAAYagAAAAEAplaceholder` in Task 9) is explicitly called out as fixture data the implementer must replace with a real generated hash in the very next step — not a deferred decision.
- **Type consistency:** `Branch`, `BookingRequest`, `BookingFormViewModel`, `ContactMessage`, `ContactFormViewModel`, `AdminCredentialsOptions`, `ApplicationDbContext` are each defined once (Tasks 3/6/7/8) and referenced with matching names/signatures in every later task.
