# Coding Conventions — SmokinPanSite

Quy ước áp dụng cho toàn bộ dự án. Đọc file này trước khi viết/sửa code.

## Nguyên tắc chung

- Code phải sạch, dễ đọc, đã refactor — không copy-paste lặp lại logic giữa các nơi.
- Không thêm tính năng/abstraction ngoài phạm vi đã chốt trong `docs/superpowers/specs/` và `docs/BUSINESS_REQUIREMENTS.md`.
- Không để code dở dang (half-implemented). Một task coi là xong khi build pass + đúng nghiệp vụ.

## Comment

- **Mỗi hàm/method (trừ hàm quá đơn giản như getter 1 dòng) phải có 1 dòng comment ngay phía trên**, gồm:
  1. Hàm làm gì (ngắn gọn, không mô tả lại code từng dòng)
  2. Ngày sửa cuối cùng — format `// Last modified: YYYY-MM-DD`
- **Không** viết comment kiểu changelog/lịch sử nhiều dòng — chỉ giữ ngày sửa **gần nhất**, ghi đè ngày cũ mỗi lần sửa hàm đó.
- **Không** giải thích lại cái tên biến/hàm đã tự nói lên (VD: không cần comment "lấy tên" phía trên hàm `GetName()`).
- Comment nên giải thích **lý do** (why) khi có ràng buộc ẩn hoặc quyết định không hiển nhiên, không chỉ lặp lại **cái gì** (what).

Ví dụ:

```csharp
// Validate và lưu yêu cầu đặt bàn vào DB, không gửi email.
// Last modified: 2026-08-12
[HttpPost]
public async Task<IActionResult> Submit(BookingRequestViewModel model)
{
    ...
}
```

## Đặt tên

- **C#:** PascalCase cho class/method/property, camelCase cho local variable/parameter, `_camelCase` cho private field.
- **Route/URL:** giữ nguyên tiếng Việt không dấu, gạch nối, khớp bản gốc (VD: `/dat-ban`, `/gioi-thieu`, `/album-anh`).
- **Razor View file:** trùng tên Action (VD: `BookingController.Index()` → `Views/Booking/Index.cshtml`).
- **Partial view:** tiền tố `_` (VD: `_Header.cshtml`, `_Footer.cshtml`, `_CartDrawer.cshtml`).

## Cấu trúc thư mục

```
Controllers/      # HomeController, AboutController, MenuController, BookingController,
                   # GalleryController, ContactController, PrivacyController, Admin/*
Models/            # Entity (BookingRequest, ContactMessage) + ViewModel riêng cho form
Views/             # 1 folder/controller + Shared/ cho _Layout, _Header, _Footer, _CartDrawer, _Lightbox
Data/              # DbContext, EF Core Migrations
wwwroot/
  css/             # site.css (output từ Tailwind build, KHÔNG sửa tay file này)
  images/          # ảnh tải thật từ site gốc, giữ cấu trúc theo trang
  js/               # JS cho carousel, lightbox, cart drawer
Styles/            # input.css (Tailwind source, có sửa tay ở đây)
docs/              # tài liệu: BUSINESS_REQUIREMENTS.md, PLAN.md, CODING_CONVENTIONS.md, specs/
```

## Model & Validation

- Dùng Data Annotations (`[Required]`, `[EmailAddress]`, `[Phone]`) trên ViewModel, không validate thủ công bằng if/else rời rạc.
- Entity (EF Core) và ViewModel (dùng cho form) **tách riêng** — không bind trực tiếp entity vào View.

## Frontend / Tailwind

- Không hardcode giá trị màu/spacing tùy tiện — dùng lại token đã định nghĩa trong `tailwind.config` khớp với site gốc (màu, font, spacing lấy từ `getComputedStyle` lúc trích xuất).
- JS thuần (vanilla) hoặc thư viện nhẹ cho carousel/lightbox — không thêm framework SPA (dự án là MPA, xem design doc).

## Git

- Message ngắn gọn, mô tả **tại sao** thay đổi hơn là liệt kê từng dòng đổi.
- Không commit file build output tạm (`node_modules/`, `bin/`, `obj/`) — thêm vào `.gitignore`.

## Trước khi coi 1 task hoàn thành

1. `dotnet build` pass.
2. `npm run build:css` pass.
3. Đúng với `docs/BUSINESS_REQUIREMENTS.md`.
4. Đã cập nhật `docs/PLAN.md` (đánh dấu việc vừa xong).
