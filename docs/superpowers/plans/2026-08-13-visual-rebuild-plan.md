# Visual Rebuild (Giai đoạn 3 hoàn thiện) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (recommended) or superpowers:subagent-driven-development to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rebuild the interactive components documented in `docs/research/components/*.spec.md` and `docs/research/BEHAVIORS.md` (hero/about/space/testimonial carousels, lightbox on Giới thiệu + Album ảnh, mobile nav toggle) so the running app matches the real site's structure and behavior, using the real downloaded images already in `wwwroot/images/`.

**Architecture:** Vanilla JS components (no SPA framework, per `CODING_CONVENTIONS.md`) — one small reusable `carousel.js` (autoplay + dot navigation, initialized by scanning `.carousel` elements) and one reusable `lightbox.js` (click-to-open overlay with prev/next/close/Escape, grouped by `data-lightbox-group`). Both are loaded once in `_Layout.cshtml` and auto-initialize via `querySelectorAll` on page load — no per-page wiring code needed beyond the HTML markup/data attributes.

**Tech Stack:** ASP.NET Core MVC Razor views, Tailwind v4 (`Styles/input.css`), vanilla JS (`wwwroot/js/`).

## Global Constraints

- Mỗi hàm/method cần 1 dòng comment phía trên: chức năng + `// Last modified: YYYY-MM-DD` (từ `CODING_CONVENTIONS.md`).
- JS thuần (vanilla) hoặc thư viện nhẹ cho carousel/lightbox — không thêm framework SPA.
- Không hardcode màu/spacing tùy tiện — dùng token đã định nghĩa (`brand-header`, `brand-footer`, `brand-heading`, `brand-body`, `font-display`, `font-sans` trong `Styles/input.css`'s `@theme` block).
- Route/URL giữ nguyên tiếng Việt không dấu, khớp bản gốc — không đổi route nào trong plan này.
- Entity (EF Core) và ViewModel tách riêng — không áp dụng ở đây (không task nào chạm DB).
- 1 task coi là xong khi: `dotnet build` pass + `npm run build:css` pass + đúng `docs/BUSINESS_REQUIREMENTS.md`/spec liên quan + đã cập nhật `docs/PLAN.md`.
- Dự án **không có bộ test tự động** (không có project Tests, xác nhận qua khảo sát trước khi viết plan này) — "kiểm tra" ở mỗi task nghĩa là build pass + kiểm tra trực quan qua dev server (`mcp__Claude_Browser__preview_start` với cấu hình `smokinpansite` đã có ở `.claude/launch.json`), không phải chạy `pytest`/`dotnet test`.

---

## Task 1: Carousel component + Hero carousel (Trang chủ)

**Files:**
- Create: `SmokinPanSite/wwwroot/js/carousel.js`
- Modify: `SmokinPanSite/Styles/input.css` (thêm `.carousel-slide` show/hide rules)
- Modify: `SmokinPanSite/Views/Shared/_Layout.cshtml` (nạp `carousel.js`)
- Modify: `SmokinPanSite/Models/HomeViewModel.cs` (thêm `HeroSlide` record + `HeroSlides` property)
- Modify: `SmokinPanSite/Controllers/HomeController.cs` (populate `HeroSlides` với 3 ảnh thật)
- Modify: `SmokinPanSite/Views/Home/Index.cshtml` (thay banner text-only bằng hero carousel)

**Interfaces:**
- Produces: `.carousel` / `.carousel-track` / `.carousel-slide` / `.carousel-dots` markup convention + `initCarousel(root)` auto-init pattern — consumed by Task 2 (about/space carousels) and Task 3 (testimonial carousel).
- Produces: `HomeViewModel.HeroSlides : IReadOnlyList<HeroSlide>` — used only within this task's view.

- [ ] **Step 1: Write `SmokinPanSite/Styles/input.css`'s carousel slide visibility rules**

Append to the end of the existing file (after the `@theme` block already present from Giai đoạn 2):

```css

/* Trạng thái ẩn/hiện slide trong carousel (điều khiển bởi carousel.js). Last modified: 2026-08-13 */
.carousel-slide {
  display: none;
}
.carousel-slide.is-active {
  display: block;
}
```

- [ ] **Step 2: Write `SmokinPanSite/wwwroot/js/carousel.js`**

```javascript
// Khởi tạo carousel tự động chuyển slide (autoplay) + chấm điều hướng, dùng chung cho hero/about/space/testimonial.
// Last modified: 2026-08-13
function initCarousel(root) {
  const slides = root.querySelectorAll(".carousel-slide");
  const dotsContainer = root.querySelector(".carousel-dots");
  const autoplayMs = Number(root.dataset.autoplayMs) || 0;
  if (slides.length === 0) return;

  let current = 0;
  let timer = null;

  const dots = [...slides].map((_, index) => {
    const dot = document.createElement("button");
    dot.type = "button";
    dot.setAttribute("aria-label", `Slide ${index + 1}`);
    dot.className = "h-2 w-2 rounded-full bg-white/50 transition-colors";
    dot.addEventListener("click", () => goTo(index));
    dotsContainer?.appendChild(dot);
    return dot;
  });

  function show(index) {
    slides.forEach((slide, i) => slide.classList.toggle("is-active", i === index));
    dots.forEach((dot, i) => dot.classList.toggle("!bg-white", i === index));
    current = index;
  }

  function goTo(index) {
    show(index);
    resetTimer();
  }

  function resetTimer() {
    if (timer) clearInterval(timer);
    if (autoplayMs > 0 && slides.length > 1) {
      timer = setInterval(() => show((current + 1) % slides.length), autoplayMs);
    }
  }

  show(0);
  resetTimer();
}

document.querySelectorAll(".carousel").forEach(initCarousel);
```

- [ ] **Step 3: Load `carousel.js` in `_Layout.cshtml`**

In `SmokinPanSite/Views/Shared/_Layout.cshtml`, add the script tag right after the existing jQuery `<script>` line (before `@await RenderSectionAsync("Scripts", required: false)`):

```html
  <script src="~/lib/jquery/dist/jquery.min.js"></script>
  <script src="~/js/carousel.js"></script>
  @await RenderSectionAsync("Scripts", required: false)
```

- [ ] **Step 4: Add `HeroSlide` record and `HeroSlides` property to `HomeViewModel.cs`**

In `SmokinPanSite/Models/HomeViewModel.cs`, add the record and property (keep existing `DishHighlight`/`Testimonial`/`Dishes`/`Testimonials`):

```csharp
namespace SmokinPanSite.Models;

public record HeroSlide(string ImageUrl, string Alt);

public record DishHighlight(string Name, string Description, string ImageUrl);

public record Testimonial(string Quote, string CustomerName, string? Role);

public class HomeViewModel
{
    public IReadOnlyList<HeroSlide> HeroSlides { get; init; } = [];
    public IReadOnlyList<DishHighlight> Dishes { get; init; } = [];
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = [];
}
```

- [ ] **Step 5: Populate `HeroSlides` in `HomeController.cs`**

In `SmokinPanSite/Controllers/HomeController.cs`, add `HeroSlides = [...]` as the first property in the `HomeViewModel` initializer (before `Dishes`):

```csharp
        var model = new HomeViewModel
        {
            HeroSlides =
            [
                new HeroSlide("/images/home/hero-1.jpg", "Vị An đạt Michelin Selected"),
                new HeroSlide("/images/home/hero-2.jpg", "Vị An đạt Michelin Selected"),
                new HeroSlide("/images/home/hero-3.jpg", "Đậm đà hương vị cơm Việt"),
            ],
            Dishes =
```

(Chỉ thêm khối `HeroSlides`, giữ nguyên toàn bộ `Dishes`/`Testimonials` đã có.)

- [ ] **Step 6: Replace the text-only banner in `Home/Index.cshtml` with the hero carousel**

Replace this existing block:

```html
<section class="bg-brand-header/5 px-4 py-16 text-center">
  <h1 class="font-display text-3xl font-bold text-brand-heading md:text-5xl">Vị An – Cơm ngon tròn vị</h1>
  <p class="mt-4 text-lg text-brand-body">Nhà hàng cơm Việt, quán cơm gia đình ngon tại Hà Nội.</p>
  <a href="/dat-ban" class="mt-8 inline-block rounded bg-brand-header px-6 py-3 text-white hover:opacity-90">Đặt bàn</a>
</section>
```

With:

```html
<section class="carousel relative" data-autoplay-ms="6500">
  <div class="carousel-track">
    @foreach (var slide in Model.HeroSlides)
    {
      <div class="carousel-slide">
        <img src="@slide.ImageUrl" alt="@slide.Alt" class="h-[70vh] w-full object-cover" />
      </div>
    }
  </div>
  <div class="carousel-dots absolute bottom-6 left-1/2 flex -translate-x-1/2 gap-2"></div>
  <div class="absolute inset-0 flex flex-col items-center justify-center bg-black/20 px-4 text-center">
    <h1 class="font-display text-3xl font-bold text-white md:text-5xl">Vị An – Cơm ngon tròn vị</h1>
    <p class="mt-4 text-lg text-white">Nhà hàng cơm Việt, quán cơm gia đình ngon tại Hà Nội.</p>
    <a href="/dat-ban" class="mt-8 inline-block rounded-md bg-brand-header px-6 py-3 text-white hover:opacity-90">Đặt bàn</a>
  </div>
</section>
```

- [ ] **Step 7: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: cả hai lệnh pass, 0 error.

- [ ] **Step 8: Manual browser check**

Dùng `mcp__Claude_Browser__preview_start` với `{"name": "smokinpansite"}`, mở `/`. Xác nhận: 3 ảnh hero thật hiển thị luân phiên tự động (đợi ~7s thấy đổi ảnh không cần click), 3 chấm điều hướng ở dưới, click chấm thứ 2/3 chuyển đúng ảnh, tiêu đề "Vị An – Cơm ngon tròn vị" hiện đè lên ảnh với nền tối mờ dễ đọc.

- [ ] **Step 9: Commit**

```bash
git add SmokinPanSite/wwwroot/js/carousel.js SmokinPanSite/Styles/input.css SmokinPanSite/Views/Shared/_Layout.cshtml SmokinPanSite/Models/HomeViewModel.cs SmokinPanSite/Controllers/HomeController.cs SmokinPanSite/Views/Home/Index.cshtml
git commit -m "Add reusable carousel component and wire it to the hero banner"
```

---

## Task 2: "Về chúng tôi" mini carousel + "Không gian nhà hàng" carousel (Trang chủ)

**Files:**
- Modify: `SmokinPanSite/Models/HomeViewModel.cs` (thêm `CarouselImage` record + `AboutImages`/`SpaceImages` properties)
- Modify: `SmokinPanSite/Controllers/HomeController.cs` (populate 2 danh sách ảnh)
- Modify: `SmokinPanSite/Views/Home/Index.cshtml` (thêm carousel vào section "Về chúng tôi", thêm section "Không gian nhà hàng" mới)

**Interfaces:**
- Consumes: `.carousel`/`initCarousel` pattern từ Task 1 — không cần sửa `carousel.js`.
- Produces: `HomeViewModel.AboutImages`, `HomeViewModel.SpaceImages : IReadOnlyList<CarouselImage>`.

- [ ] **Step 1: Add `CarouselImage` record and 2 properties to `HomeViewModel.cs`**

```csharp
namespace SmokinPanSite.Models;

public record HeroSlide(string ImageUrl, string Alt);

public record CarouselImage(string ImageUrl, string Alt);

public record DishHighlight(string Name, string Description, string ImageUrl);

public record Testimonial(string Quote, string CustomerName, string? Role);

public class HomeViewModel
{
    public IReadOnlyList<HeroSlide> HeroSlides { get; init; } = [];
    public IReadOnlyList<CarouselImage> AboutImages { get; init; } = [];
    public IReadOnlyList<CarouselImage> SpaceImages { get; init; } = [];
    public IReadOnlyList<DishHighlight> Dishes { get; init; } = [];
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = [];
}
```

- [ ] **Step 2: Populate `AboutImages` and `SpaceImages` in `HomeController.cs`**

Thêm 2 khối sau `HeroSlides`, trước `Dishes`:

```csharp
            AboutImages =
            [
                new CarouselImage("/images/about/banner.jpg", "Về chúng tôi 1"),
                new CarouselImage("/images/about/photo-han00061.jpg", "Về chúng tôi 2"),
                new CarouselImage("/images/about/photo-han00028.jpg", "Về chúng tôi 3"),
                new CarouselImage("/images/about/photo-han00052.jpg", "Về chúng tôi 4"),
                new CarouselImage("/images/about/photo-drone.jpg", "Về chúng tôi 5"),
            ],
            SpaceImages =
            [
                // Site gốc gắn nhầm alt "Gỏi cuốn tôm" cho 3 ảnh này (lỗi nội dung cũ, xem docs/research/BEHAVIORS.md) — dùng alt đúng thay vì lặp lại lỗi.
                new CarouselImage("/images/home/khong-gian-1.jpg", "Không gian nhà hàng 1"),
                new CarouselImage("/images/home/khong-gian-2.jpg", "Không gian nhà hàng 2"),
                new CarouselImage("/images/home/khong-gian-3.jpg", "Không gian nhà hàng 3"),
            ],
```

- [ ] **Step 3: Add the mini carousel into the "Về chúng tôi" section**

Replace this existing block in `Home/Index.cshtml`:

```html
<section class="mx-auto max-w-4xl px-4 py-16">
  <h2 class="text-center font-display text-2xl font-semibold text-brand-heading">Về chúng tôi</h2>
  <p class="mt-4 text-gray-700">
    Tại Vị An, triết lý của chúng tôi rất đơn giản: chia sẻ hương vị và văn hóa thưởng thức cơm Việt tới tất cả mọi người.
    Chúng tôi làm điều này bằng việc sử dụng nguồn nguyên liệu tươi sạch nhất, và chế biến chúng qua đôi tay của những người đầu bếp tận tâm.
  </p>
</section>
```

With:

```html
<section class="mx-auto grid max-w-5xl gap-8 px-4 py-16 md:grid-cols-2 md:items-center">
  <div>
    <h2 class="font-display text-2xl font-semibold text-brand-heading">Về chúng tôi</h2>
    <p class="mt-4 text-gray-700">
      Tại Vị An, triết lý của chúng tôi rất đơn giản: chia sẻ hương vị và văn hóa thưởng thức cơm Việt tới tất cả mọi người.
      Chúng tôi làm điều này bằng việc sử dụng nguồn nguyên liệu tươi sạch nhất, và chế biến chúng qua đôi tay của những người đầu bếp tận tâm.
    </p>
  </div>
  <div class="carousel relative overflow-hidden rounded" data-autoplay-ms="5000">
    <div class="carousel-track">
      @foreach (var img in Model.AboutImages)
      {
        <div class="carousel-slide">
          <img src="@img.ImageUrl" alt="@img.Alt" class="aspect-video w-full object-cover" />
        </div>
      }
    </div>
    <div class="carousel-dots absolute bottom-3 left-1/2 flex -translate-x-1/2 gap-2"></div>
  </div>
</section>
```

- [ ] **Step 4: Add the new "Không gian nhà hàng" carousel section**

Insert this new section in `Home/Index.cshtml` right after the "Ẩm thực" `</section>` and before the "Truyền thông" `<section>`:

```html
<section class="mx-auto max-w-4xl px-4 py-16">
  <h2 class="text-center font-display text-2xl font-semibold text-brand-heading">Không gian nhà hàng</h2>
  <div class="carousel relative mt-8 overflow-hidden rounded" data-autoplay-ms="5000">
    <div class="carousel-track">
      @foreach (var img in Model.SpaceImages)
      {
        <div class="carousel-slide">
          <img src="@img.ImageUrl" alt="@img.Alt" class="aspect-video w-full object-cover" />
        </div>
      }
    </div>
    <div class="carousel-dots absolute bottom-3 left-1/2 flex -translate-x-1/2 gap-2"></div>
  </div>
</section>
```

- [ ] **Step 5: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 6: Manual browser check**

Mở `/`, cuộn xuống. Xác nhận: carousel "Về chúng tôi" (5 ảnh, cạnh đoạn text) tự động chuyển, section "Không gian nhà hàng" mới xuất hiện giữa "Ẩm thực" và "Truyền thông" với carousel 3 ảnh tự động chuyển.

- [ ] **Step 7: Commit**

```bash
git add SmokinPanSite/Models/HomeViewModel.cs SmokinPanSite/Controllers/HomeController.cs SmokinPanSite/Views/Home/Index.cshtml
git commit -m "Add About mini-carousel and new Khong gian nha hang carousel section"
```

---

## Task 3: Testimonial carousel (Trang chủ)

**Files:**
- Modify: `SmokinPanSite/Views/Home/Index.cshtml` (đổi grid tĩnh 8 testimonial thành carousel 1 thẻ/slide, autoplay)

**Interfaces:**
- Consumes: `.carousel`/`initCarousel` pattern từ Task 1, `HomeViewModel.Testimonials` đã có sẵn.

**Ghi chú phạm vi:** Site gốc hiển thị testimonial carousel nhưng số slide-hiển-thị-cùng-lúc trên desktop chưa xác nhận được (xem `docs/research/BEHAVIORS.md`'s "Known gap"). Plan này dùng carousel 1 thẻ/slide trên mọi breakpoint — đơn giản hơn bản gốc có thể có, nhưng đúng với dữ liệu đã xác nhận (autoplay, 8 testimonial).

- [ ] **Step 1: Replace the static testimonial grid with a carousel**

Replace this existing block in `Home/Index.cshtml`:

```html
<section class="mx-auto max-w-6xl px-4 py-16">
  <h2 class="text-center font-display text-2xl font-semibold text-brand-heading">Cảm nhận khách hàng</h2>
  <div class="mt-8 grid gap-6 md:grid-cols-2 lg:grid-cols-3">
    @foreach (var t in Model.Testimonials)
    {
      <blockquote class="rounded border border-gray-200 p-4">
        <p class="text-sm text-gray-700">&ldquo;@t.Quote&rdquo;</p>
        <footer class="mt-3 text-sm font-semibold text-brand-heading">
          @t.CustomerName@(t.Role is null ? "" : $" — {t.Role}")
        </footer>
      </blockquote>
    }
  </div>
</section>
```

With:

```html
<section class="mx-auto max-w-2xl px-4 py-16">
  <h2 class="text-center font-display text-2xl font-semibold text-brand-heading">Cảm nhận khách hàng</h2>
  <div class="carousel relative mt-8" data-autoplay-ms="5500">
    <div class="carousel-track">
      @foreach (var t in Model.Testimonials)
      {
        <div class="carousel-slide">
          <blockquote class="rounded border border-gray-200 p-6 text-center">
            <p class="text-gray-700">&ldquo;@t.Quote&rdquo;</p>
            <footer class="mt-3 text-sm font-semibold text-brand-heading">
              @t.CustomerName@(t.Role is null ? "" : $" — {t.Role}")
            </footer>
          </blockquote>
        </div>
      }
    </div>
    <div class="carousel-dots mt-4 flex justify-center gap-2"></div>
  </div>
</section>
```

Lưu ý: `.carousel-dots` ở đây không dùng `bg-white` (nền trắng không hợp vì carousel này nằm trên nền trắng, không phải ảnh). Sửa `carousel.js`'s dot màu mặc định cho phù hợp cả 2 ngữ cảnh — xem Step 2.

- [ ] **Step 2: Make dot color a data attribute instead of hardcoded white**

Trong `SmokinPanSite/wwwroot/js/carousel.js`, sửa dòng tạo dot để đọc màu từ `data-dot-color` (mặc định `white` cho carousel trên nền ảnh, có thể override thành `brand` cho carousel trên nền trắng):

Thay:
```javascript
    dot.className = "h-2 w-2 rounded-full bg-white/50 transition-colors";
```
Bằng:
```javascript
    const isLight = root.dataset.dotColor === "brand";
    dot.className = `h-2 w-2 rounded-full transition-colors ${isLight ? "bg-brand-header/30" : "bg-white/50"}`;
```

Và thay:
```javascript
    dots.forEach((dot, i) => dot.classList.toggle("!bg-white", i === index));
```
Bằng:
```javascript
    const activeClass = root.dataset.dotColor === "brand" ? "!bg-brand-header" : "!bg-white";
    dots.forEach((dot, i) => dot.classList.toggle(activeClass, i === index));
```

- [ ] **Step 3: Add `data-dot-color="brand"` to the testimonial carousel**

Trong `Home/Index.cshtml`, sửa dòng carousel testimonial ở Step 1 thành:

```html
  <div class="carousel relative mt-8" data-autoplay-ms="5500" data-dot-color="brand">
```

- [ ] **Step 4: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 5: Manual browser check**

Mở `/`, cuộn tới "Cảm nhận khách hàng". Xác nhận: hiện 1 testimonial/lần, tự động chuyển sau ~5.5s, chấm điều hướng màu nâu (không phải trắng) hiển thị rõ trên nền trắng, click chấm chuyển đúng testimonial. Quay lại hero carousel ở đầu trang xác nhận chấm vẫn màu trắng như trước (không bị ảnh hưởng bởi thay đổi này).

- [ ] **Step 6: Commit**

```bash
git add SmokinPanSite/wwwroot/js/carousel.js SmokinPanSite/Views/Home/Index.cshtml
git commit -m "Convert testimonial grid to an autoplay carousel with theme-aware dot color"
```

---

## Task 4: Lightbox component + Giới thiệu gallery grid

**Files:**
- Create: `SmokinPanSite/wwwroot/js/lightbox.js`
- Modify: `SmokinPanSite/Views/Shared/_Layout.cshtml` (nạp `lightbox.js`)
- Create: `SmokinPanSite/Models/AboutViewModel.cs`
- Modify: `SmokinPanSite/Controllers/AboutController.cs` (trả về `AboutViewModel` với 7 ảnh gallery)
- Modify: `SmokinPanSite/Views/About/Index.cshtml` (thêm gallery grid bất đối xứng theo `docs/research/components/gallery-grid.spec.md`)

**Interfaces:**
- Produces: `.lightbox-trigger` / `data-lightbox-group` / `data-lightbox-src` markup convention — consumed by Task 5 (Album ảnh).
- Produces: `AboutViewModel.GalleryPhotos : IReadOnlyList<GalleryPhoto>` (đúng 7 phần tử, thứ tự cố định theo layout masonry — xem `docs/research/components/gallery-grid.spec.md`).

- [ ] **Step 1: Write `SmokinPanSite/wwwroot/js/lightbox.js`**

```javascript
// Lightbox phóng to ảnh khi click, điều hướng prev/next trong cùng group, đóng bằng nút/phím Escape/click nền.
// Last modified: 2026-08-13
(function () {
  let currentGroup = [];
  let currentIndex = 0;
  let overlay = null;

  function buildOverlay() {
    const el = document.createElement("div");
    el.className = "fixed inset-0 z-[100] hidden items-center justify-center bg-black";
    el.innerHTML = `
      <button type="button" class="lightbox-close absolute right-4 top-4 text-3xl text-white" aria-label="Đóng">&times;</button>
      <button type="button" class="lightbox-prev absolute left-4 text-4xl text-white" aria-label="Ảnh trước">&#8249;</button>
      <img class="lightbox-image max-h-[90vh] max-w-[90vw] object-contain" alt="" />
      <button type="button" class="lightbox-next absolute right-4 text-4xl text-white" aria-label="Ảnh sau">&#8250;</button>
    `;
    document.body.appendChild(el);
    el.querySelector(".lightbox-close").addEventListener("click", close);
    el.querySelector(".lightbox-prev").addEventListener("click", () => step(-1));
    el.querySelector(".lightbox-next").addEventListener("click", () => step(1));
    el.addEventListener("click", (e) => {
      if (e.target === el) close();
    });
    return el;
  }

  function open(group, index) {
    currentGroup = group;
    currentIndex = index;
    if (!overlay) overlay = buildOverlay();
    overlay.classList.remove("hidden");
    overlay.classList.add("flex");
    render();
  }

  function render() {
    overlay.querySelector(".lightbox-image").src = currentGroup[currentIndex];
  }

  function step(delta) {
    currentIndex = (currentIndex + delta + currentGroup.length) % currentGroup.length;
    render();
  }

  function close() {
    overlay.classList.add("hidden");
    overlay.classList.remove("flex");
  }

  document.addEventListener("keydown", (e) => {
    if (!overlay || overlay.classList.contains("hidden")) return;
    if (e.key === "Escape") close();
    if (e.key === "ArrowLeft") step(-1);
    if (e.key === "ArrowRight") step(1);
  });

  document.querySelectorAll(".lightbox-trigger").forEach((trigger) => {
    const groupName = trigger.dataset.lightboxGroup;
    const groupEls = [...document.querySelectorAll(`.lightbox-trigger[data-lightbox-group="${groupName}"]`)];
    const group = groupEls.map((el) => el.dataset.lightboxSrc);
    trigger.addEventListener("click", () => open(group, groupEls.indexOf(trigger)));
  });
})();
```

- [ ] **Step 2: Load `lightbox.js` in `_Layout.cshtml`**

Trong `SmokinPanSite/Views/Shared/_Layout.cshtml`, thêm ngay sau dòng `carousel.js` đã thêm ở Task 1:

```html
  <script src="~/js/carousel.js"></script>
  <script src="~/js/lightbox.js"></script>
```

- [ ] **Step 3: Create `SmokinPanSite/Models/AboutViewModel.cs`**

```csharp
namespace SmokinPanSite.Models;

public record GalleryPhoto(string ImageUrl, string Alt);

public class AboutViewModel
{
    public IReadOnlyList<GalleryPhoto> GalleryPhotos { get; init; } = [];
}
```

- [ ] **Step 4: Populate `AboutController.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using SmokinPanSite.Models;

namespace SmokinPanSite.Controllers;

// Trang Giới thiệu: triết lý thương hiệu, giải nghĩa tên "Vị An", gallery ảnh không gian.
// Last modified: 2026-08-13
public class AboutController : Controller
{
    [HttpGet("/gioi-thieu")]
    public IActionResult Index()
    {
        var model = new AboutViewModel
        {
            // Thứ tự khớp layout masonry bất đối xứng: [0]=ảnh lớn bên trái, [1..3]=cột giữa, [4..6]=cột phải.
            GalleryPhotos =
            [
                new GalleryPhoto("/images/about/gallery-1.jpg", "Không gian nhà hàng Vị An 1"),
                new GalleryPhoto("/images/about/gallery-2.jpg", "Không gian nhà hàng Vị An 2"),
                new GalleryPhoto("/images/about/photo-drone.jpg", "Không gian nhà hàng Vị An 3"),
                new GalleryPhoto("/images/about/gallery-4.jpg", "Không gian nhà hàng Vị An 4"),
                new GalleryPhoto("/images/about/gallery-5.jpg", "Không gian nhà hàng Vị An 5"),
                new GalleryPhoto("/images/about/photo-han00052.jpg", "Không gian nhà hàng Vị An 6"),
                new GalleryPhoto("/images/about/gallery-7.jpg", "Không gian nhà hàng Vị An 7"),
            ]
        };
        return View(model);
    }
}
```

- [ ] **Step 5: Add `@model` directive and gallery grid to `About/Index.cshtml`**

Thêm dòng đầu tiên của file (trước `@{`):

```html
@model AboutViewModel
```

Thêm khối gallery này vào cuối `<section>` hiện có, ngay trước `</section>` đóng (sau đoạn text "Nỗ lực của Vị An..."):

```html
  <h2 class="mt-12 text-center font-display text-2xl font-semibold text-brand-heading">Không gian nhà hàng</h2>
  <div class="mt-8 grid gap-4 md:grid-cols-3">
    <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[0].ImageUrl">
      <img src="@Model.GalleryPhotos[0].ImageUrl" alt="@Model.GalleryPhotos[0].Alt" class="h-full w-full rounded object-cover" />
    </div>
    <div class="grid grid-rows-2 gap-4">
      <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[1].ImageUrl">
        <img src="@Model.GalleryPhotos[1].ImageUrl" alt="@Model.GalleryPhotos[1].Alt" class="h-full w-full rounded object-cover" />
      </div>
      <div class="grid grid-cols-2 gap-4">
        <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[2].ImageUrl">
          <img src="@Model.GalleryPhotos[2].ImageUrl" alt="@Model.GalleryPhotos[2].Alt" class="h-full w-full rounded object-cover" />
        </div>
        <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[3].ImageUrl">
          <img src="@Model.GalleryPhotos[3].ImageUrl" alt="@Model.GalleryPhotos[3].Alt" class="h-full w-full rounded object-cover" />
        </div>
      </div>
    </div>
    <div class="grid grid-rows-2 gap-4">
      <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[4].ImageUrl">
        <img src="@Model.GalleryPhotos[4].ImageUrl" alt="@Model.GalleryPhotos[4].Alt" class="h-full w-full rounded object-cover" />
      </div>
      <div class="grid grid-cols-2 gap-4">
        <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[5].ImageUrl">
          <img src="@Model.GalleryPhotos[5].ImageUrl" alt="@Model.GalleryPhotos[5].Alt" class="h-full w-full rounded object-cover" />
        </div>
        <div class="lightbox-trigger cursor-pointer" data-lightbox-group="gioi-thieu" data-lightbox-src="@Model.GalleryPhotos[6].ImageUrl">
          <img src="@Model.GalleryPhotos[6].ImageUrl" alt="@Model.GalleryPhotos[6].Alt" class="h-full w-full rounded object-cover" />
        </div>
      </div>
    </div>
  </div>
```

- [ ] **Step 6: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 7: Manual browser check**

Mở `/gioi-thieu`. Xác nhận: gallery 7 ảnh hiển thị đúng layout (1 ảnh lớn bên trái, 2 cột bên phải mỗi cột 1 ảnh trên + 2 ảnh dưới). Click ảnh bất kỳ → overlay đen mở ra, ảnh phóng to. Click mũi tên phải/trái chuyển ảnh trong nhóm (7 ảnh). Nhấn Escape đóng overlay. Click nền đen (ngoài ảnh) đóng overlay.

- [ ] **Step 8: Commit**

```bash
git add SmokinPanSite/wwwroot/js/lightbox.js SmokinPanSite/Views/Shared/_Layout.cshtml SmokinPanSite/Models/AboutViewModel.cs SmokinPanSite/Controllers/AboutController.cs SmokinPanSite/Views/About/Index.cshtml
git commit -m "Add reusable lightbox component and Gioi thieu gallery grid"
```

---

## Task 5: Lightbox trên Album ảnh

**Files:**
- Modify: `SmokinPanSite/Views/Gallery/Index.cshtml` (bọc ảnh hiện có bằng `.lightbox-trigger`)

**Interfaces:**
- Consumes: `.lightbox-trigger`/`data-lightbox-group`/`data-lightbox-src` pattern từ Task 4 — không sửa `lightbox.js`.

- [ ] **Step 1: Wrap each gallery image with a lightbox trigger**

Replace nội dung `@foreach` hiện có trong `SmokinPanSite/Views/Gallery/Index.cshtml`:

```html
    @foreach (var group in Model.Groups)
    {
      <figure>
        <img src="/images/gallery/@(group.ImageSlug).jpg" alt="@group.Title" class="aspect-video w-full rounded object-cover bg-gray-200" />
        <figcaption class="mt-2 text-sm text-gray-600">
          @group.Title — Quý khách vui lòng Click Ảnh để xem rõ chi tiết hơn
        </figcaption>
      </figure>
    }
```

With:

```html
    @foreach (var group in Model.Groups)
    {
      <figure>
        <div class="lightbox-trigger cursor-pointer" data-lightbox-group="album-anh" data-lightbox-src="/images/gallery/@(group.ImageSlug).jpg">
          <img src="/images/gallery/@(group.ImageSlug).jpg" alt="@group.Title" class="aspect-video w-full rounded object-cover bg-gray-200" />
        </div>
        <figcaption class="mt-2 text-sm text-gray-600">
          @group.Title — Quý khách vui lòng Click Ảnh để xem rõ chi tiết hơn
        </figcaption>
      </figure>
    }
```

- [ ] **Step 2: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 3: Manual browser check**

Mở `/album-anh`. Click 1 ảnh bất kỳ trong 8 nhóm → overlay mở, phóng to đúng ảnh vừa click. Mũi tên trái/phải chuyển qua 8 ảnh (theo đúng thứ tự nhóm trên trang: 37 Quang Trung tổng quan/tầng 1/tầng 2/VIP, rồi 145 Hoàng Cầu tổng quan/tầng 1/tầng 2/VIP). Đóng bằng nút X.

- [ ] **Step 4: Commit**

```bash
git add SmokinPanSite/Views/Gallery/Index.cshtml
git commit -m "Wire lightbox onto Album anh gallery images"
```

---

## Task 6: Mobile nav toggle (hamburger menu)

**Files:**
- Create: `SmokinPanSite/wwwroot/js/nav-toggle.js`
- Modify: `SmokinPanSite/Views/Shared/_Layout.cshtml` (nạp `nav-toggle.js`)
- Modify: `SmokinPanSite/Views/Shared/_Header.cshtml` (thêm nút hamburger + sửa layout nav cho mobile)

**Interfaces:**
- Không có interface chia sẻ với task khác — độc lập.

- [ ] **Step 1: Write `SmokinPanSite/wwwroot/js/nav-toggle.js`**

```javascript
// Bật/tắt menu điều hướng trên mobile (dưới breakpoint lg = 992px, khớp navbar-expand-lg của site gốc).
// Last modified: 2026-08-13
(function () {
  const toggle = document.getElementById("nav-toggle");
  const nav = document.getElementById("main-nav");
  if (!toggle || !nav) return;

  toggle.addEventListener("click", () => {
    const isOpen = nav.classList.toggle("flex");
    nav.classList.toggle("hidden", !isOpen);
    toggle.setAttribute("aria-expanded", String(isOpen));
  });
})();
```

- [ ] **Step 2: Load `nav-toggle.js` in `_Layout.cshtml`**

Thêm ngay sau dòng `lightbox.js` đã thêm ở Task 4:

```html
  <script src="~/js/lightbox.js"></script>
  <script src="~/js/nav-toggle.js"></script>
```

- [ ] **Step 3: Restructure `_Header.cshtml` for mobile toggle**

Replace toàn bộ nội dung `<header>` hiện có bằng:

```html
<header class="sticky top-0 z-50 bg-brand-header font-display text-white">
  <div class="mx-auto flex max-w-6xl flex-wrap items-center justify-between px-4 py-4">
    <a href="/"><img src="/images/logo.png" alt="Vị An - Cơm ngon tròn vị" class="h-10 w-auto" /></a>
    <nav id="main-nav" class="order-3 hidden w-full flex-col gap-4 pt-4 lg:order-none lg:flex lg:w-auto lg:flex-row lg:gap-6 lg:pt-0" aria-label="Điều hướng chính">
      <a href="/gioi-thieu" class="hover:opacity-80">Giới thiệu</a>
      <a href="/thuc-don" class="hover:opacity-80">Thực đơn</a>
      <a href="/dat-ban" class="hover:opacity-80">Đặt bàn</a>
      <a href="/album-anh" class="hover:opacity-80">Album ảnh</a>
      <a href="/lien-he" class="hover:opacity-80">Liên hệ</a>
    </nav>
    <div class="flex items-center gap-4">
      <form role="search" class="hidden lg:block">
        <input type="text" name="q" placeholder="Tìm kiếm" class="rounded bg-white/20 px-3 py-1 text-sm text-white placeholder-white/70" />
      </form>
      <button type="button" id="cart-toggle" aria-label="Giỏ hàng" class="relative text-xl">🛒</button>
      <button type="button" id="nav-toggle" aria-label="Mở menu" aria-expanded="false" aria-controls="main-nav" class="text-2xl lg:hidden">☰</button>
    </div>
  </div>
</header>
```

- [ ] **Step 4: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 5: Manual browser check**

Dùng `mcp__Claude_Browser__resize_window` set về 390×844 (mobile), mở `/`. Xác nhận: nav 5 mục ẩn, chỉ thấy nút ☰. Click ☰ → menu 5 mục xuất hiện dưới header (xếp dọc). Click ☰ lần nữa → menu ẩn lại. Resize về 1440×900 (desktop) → nav 5 mục hiện ngang bình thường, nút ☰ biến mất (vì `lg:hidden`).

- [ ] **Step 6: Commit**

```bash
git add SmokinPanSite/wwwroot/js/nav-toggle.js SmokinPanSite/Views/Shared/_Layout.cshtml SmokinPanSite/Views/Shared/_Header.cshtml
git commit -m "Add mobile nav hamburger toggle matching real site's 992px breakpoint"
```

---

## Task 7: Form field styling refinement (Đặt bàn + Liên hệ)

**Files:**
- Modify: `SmokinPanSite/Views/Booking/Index.cshtml`
- Modify: `SmokinPanSite/Views/Contact/Index.cshtml`

**Interfaces:**
- Không có interface chia sẻ — độc lập, chỉ đổi class Tailwind.

**Lý do:** `docs/research/components/booking-form.spec.md` ghi nhận input/select thật có `padding: 8px 16px` (= Tailwind `py-2 px-4`) và `border-radius: 6px` (= Tailwind `rounded-md`, không phải `rounded` mặc định = 4px). Hiện tại 2 form dùng `px-3` (12px) và `rounded` (4px) — lệch nhẹ so với bản gốc.

- [ ] **Step 1: Fix padding and border-radius on every input/select/textarea in `Booking/Index.cshtml`**

Tìm và thay **tất cả** 6 chỗ có `class="mt-1 w-full rounded border border-gray-300 px-3 py-2"` (FullName, Phone, Email, Branch select, ReservationDate, ReservationTime, AdultCount, ChildCount, Note — 9 field) thành:

```html
class="mt-1 w-full rounded-md border border-gray-300 px-4 py-2"
```

(Dùng tìm-thay toàn file, vì cùng 1 class string lặp lại cho mọi field.)

- [ ] **Step 2: Fix submit button border-radius**

Thay:
```html
    <button type="submit" class="rounded bg-brand-header px-6 py-3 text-white hover:opacity-90">Gửi yêu cầu đặt bàn</button>
```
Bằng:
```html
    <button type="submit" class="rounded-md bg-brand-header px-6 py-3 text-white hover:opacity-90">Gửi yêu cầu đặt bàn</button>
```

- [ ] **Step 3: Apply the same 2 fixes to `Contact/Index.cshtml`**

Thay tất cả `class="mt-1 w-full rounded border border-gray-300 px-3 py-2"` thành `class="mt-1 w-full rounded-md border border-gray-300 px-4 py-2"` (3 field: FullName, Phone, Email, Message — 4 chỗ), và:

```html
    <button type="submit" class="rounded-md bg-brand-header px-6 py-3 text-white hover:opacity-90">Gửi liên hệ</button>
```

- [ ] **Step 4: Build and verify**

```bash
cd SmokinPanSite
dotnet build
npm run build:css
```
Expected: pass, 0 error.

- [ ] **Step 5: Manual browser check**

Mở `/dat-ban` và `/lien-he`. Xác nhận trực quan: các ô input bo góc rõ hơn (6px thay vì 4px), padding ngang rộng hơn một chút so với trước — không có field nào bị lệch layout hay tràn.

- [ ] **Step 6: Commit**

```bash
git add SmokinPanSite/Views/Booking/Index.cshtml SmokinPanSite/Views/Contact/Index.cshtml
git commit -m "Match form field padding/border-radius to extracted booking-form spec"
```

---

## Task 8: Cập nhật docs/PLAN.md

**Files:**
- Modify: `docs/PLAN.md`

- [ ] **Step 1: Mark Giai đoạn 3's remaining items and Giai đoạn 4's interaction check as done**

Trong `docs/PLAN.md`, phần "Giai đoạn 3", thêm dòng mới sau danh sách 7 trang hiện có:

```markdown
- ✅ Hero carousel, "Về chúng tôi" mini-carousel, "Không gian nhà hàng" carousel, testimonial carousel (autoplay + dots, `wwwroot/js/carousel.js`) — xem `docs/superpowers/plans/2026-08-13-visual-rebuild-plan.md`
- ✅ Lightbox (Giới thiệu gallery + Album ảnh, `wwwroot/js/lightbox.js`) — click phóng to, prev/next, Escape, click nền để đóng
- ✅ Mobile nav hamburger toggle (breakpoint 992px khớp site gốc)
```

Trong phần "Giai đoạn 4 — Hoàn thiện", đánh dấu:

```markdown
- ✅ Kiểm tra tất cả hành vi tương tác (carousel, lightbox, form validate, admin login) — carousel/lightbox/nav-toggle đã kiểm tra thủ công qua browser ở từng task của Visual Rebuild plan; form validate/admin login đã có sẵn từ Foundation plan
```

- [ ] **Step 2: Commit**

```bash
git add docs/PLAN.md
git commit -m "Mark Giai doan 3 interactive components and Giai doan 4 interaction check complete"
```

---

## Self-Review Notes

- **Spec coverage:** hero-carousel.spec.md → Task 1; dish-grid.spec.md → đã implement từ Giai đoạn 3 gốc, không cần task riêng; testimonial-carousel.spec.md → Task 3; lightbox.spec.md → Task 4/5; gallery-grid.spec.md → Task 4; booking-form.spec.md/contact-form.spec.md → Task 7; "Về chúng tôi"/"Không gian nhà hàng" carousel (từ BEHAVIORS.md, không có file spec riêng vì phát hiện muộn trong khảo sát) → Task 2; mobile nav breakpoint (từ BEHAVIORS.md) → Task 6. Không có mục nào trong `docs/research/` bị bỏ sót.
- **Placeholder scan:** không còn `TBD`/`TODO`/"tương tự Task N" — mọi step đều có code đầy đủ, kể cả các đoạn "thay X thành Y" đều trích nguyên văn cả 2 phía.
- **Type/interface consistency:** `HeroSlide`, `CarouselImage`, `GalleryPhoto` đều là `record` 2 tham số `(string ImageUrl, string Alt)` nhất quán; `.carousel`/`.carousel-track`/`.carousel-slide`/`.carousel-dots` dùng đúng tên class xuyên suốt Task 1-3; `.lightbox-trigger`/`data-lightbox-group`/`data-lightbox-src` dùng đúng tên xuyên suốt Task 4-5.
- **Không đụng vào:** DB/Migrations, Controllers xử lý form submit (Booking/Contact `Submit` action), Admin area — đúng phạm vi "Giai đoạn 3 hoàn thiện visual", không phải backend.
