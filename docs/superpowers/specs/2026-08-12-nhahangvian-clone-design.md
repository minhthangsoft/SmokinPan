# Thiết kế: Clone website nhahangvian.com bằng ASP.NET Core MVC

**Ngày:** 2026-08-12
**Trạng thái:** Đã duyệt

## Mục tiêu

Clone pixel-perfect toàn bộ giao diện website https://nhahangvian.com/ (Nhà hàng Vị An — nhà hàng cơm Việt tại Hà Nội, 2 cơ sở: 145 Hoàng Cầu & 37 Quang Trung) bằng ASP.NET Core MVC, có backend thật cho form đặt bàn/liên hệ (không chỉ là mockup UI).

## Kiến trúc & Tech Stack

- **Framework:** ASP.NET Core MVC, .NET 10 (LTS)
- **Kiểu ứng dụng:** Multi-Page Application (MPA) — mỗi trang có route/URL riêng, server render Razor View đầy đủ cho từng request. Khớp với kiến trúc gốc (site WordPress, cũng là MPA).
- **CSS:** Tailwind v4, build qua npm/Node.js (`package.json` với `tailwindcss` + `@tailwindcss/cli`), có script `build:css` (production, minify) và `watch:css` (dev). Output vào `wwwroot/css/site.css`.
- **Database:** SQL Server, truy cập qua EF Core (Code-First, Migrations).
- **Admin auth:** ASP.NET Core Cookie Authentication, 1 tài khoản admin duy nhất (không dùng Identity đầy đủ — chỉ 1 người dùng, tránh over-engineering). Credentials cấu hình trong `appsettings.json`/user-secrets, không hardcode trong code.
- **Assets:** Ảnh/icon/font tải thật từ site gốc về `wwwroot/images/`, `wwwroot/fonts/` — không dùng ảnh placeholder.

## Data Model (EF Core Code-First)

```
BookingRequest
- Id (PK)
- FullName (string, required)
- Phone (string, required)
- Email (string, required, format validated)
- Branch (enum: HoangCau | QuangTrung)
- ReservationDate (DateOnly)
- ReservationTime (TimeOnly)
- AdultCount (int)
- ChildCount (int)
- Note (string, optional)
- CreatedAt (DateTimeOffset, auto)

ContactMessage
- Id (PK)
- FullName (string, required)
- Phone (string, required)
- Email (string, required, format validated)
- Message (string, required)
- CreatedAt (DateTimeOffset, auto)
```

Hai cơ sở (Hoàng Cầu, Quang Trung) là dữ liệu tĩnh (enum), không cần bảng riêng vì nội dung không đổi và không có yêu cầu quản lý qua admin.

## Cấu trúc trang & component

### Layout dùng chung
- `_Layout.cshtml` — khung trang chung
- `_Header` (partial) — logo, nav 5 mục (Giới thiệu / Thực đơn / Đặt bàn / Album ảnh / Liên hệ), ô tìm kiếm (chỉ UI), nút "EN" (chỉ hiển thị, không có bản tiếng Anh thật), icon giỏ hàng mở `_CartDrawer`
- `_Footer` (partial) — 2 cơ sở (địa chỉ + hotline + link Google Maps), giờ mở cửa, social icons, copyright, link "Bảo mật thông tin"
- `_CartDrawer` (partial) — UI-only, luôn rỗng (site gốc không có sản phẩm ở Thực đơn nên không cần logic giỏ hàng thật)
- `_Lightbox` (partial + JS) — component phóng to ảnh, dùng chung cho Giới thiệu + Album ảnh

### 7 trang

| Route | Controller/Action | Nội dung chính |
|---|---|---|
| `/` | `HomeController.Index` | HeroCarousel (3 slide), tóm tắt "Về chúng tôi", lưới 4 món "Ẩm thực", carousel "Không gian nhà hàng", mục "Truyền thông", carousel 8 đánh giá khách hàng |
| `/gioi-thieu` | `AboutController.Index` | Banner giới thiệu, các đoạn triết lý thương hiệu, giải nghĩa tên "Vị An", gallery ảnh nhà hàng (lightbox) |
| `/thuc-don` | `MenuController.Index` | Trang stub giống hệt bản gốc — chỉ tiêu đề, chưa có món (khớp thực trạng site gốc) |
| `/dat-ban` | `BookingController.Index` (GET) / `Submit` (POST) | Form đặt bàn → validate → lưu `BookingRequest` → thông báo thành công |
| `/album-anh` | `GalleryController.Index` | 8 nhóm ảnh (2 cơ sở × 4 khu: tổng quan/tầng 1/tầng 2/phòng VIP), lightbox |
| `/lien-he` | `ContactController.Index` (GET) / `Submit` (POST) | Thông tin liên hệ + form liên hệ → validate → lưu `ContactMessage` |
| `/bao-mat-thong-tin` | `PrivacyController.Index` | Trang chính sách bảo mật (nội dung thật lấy từ site gốc lúc trích xuất) |

### Khu vực Admin (bảo vệ bằng Cookie Authentication)
- `/admin/login` — form đăng nhập
- `/admin/bookings` — bảng danh sách yêu cầu đặt bàn, mới nhất trước
- `/admin/contacts` — bảng danh sách liên hệ
- `/admin/logout`
- `[Authorize]` chặn truy cập nếu chưa đăng nhập → redirect `/admin/login`

## Form & Error Handling

- Validate cả client-side (HTML5 + JS nhẹ) lẫn server-side (Data Annotations trên model).
- Lỗi hiển thị inline dưới từng field, giữ nguyên dữ liệu đã nhập khi submit lỗi.
- CSRF: dùng antiforgery token chuẩn của ASP.NET Core cho mọi form POST.
- Admin chưa đăng nhập truy cập route `/admin/*` → tự động redirect `/admin/login`, không lộ lỗi 401 thô.

## Testing / Verification

- `dotnet build` + `npm run build:css` phải pass trước khi coi 1 task là xong.
- Sau khi build xong từng trang, so sánh trực quan (screenshot) với bản gốc để chỉnh sai lệch (theo Phase 5 của quy trình clone-website: Visual QA Diff).
- Test thủ công: submit form đặt bàn/liên hệ với dữ liệu hợp lệ và không hợp lệ, kiểm tra admin login/logout và hiển thị danh sách.

## Ngoài phạm vi (Out of scope)

- Không xây dựng e-commerce/giỏ hàng thật (site gốc không có sản phẩm).
- Không gửi email khi có đặt bàn/liên hệ mới.
- Không có bản tiếng Anh (EN) thật, không có tìm kiếm thật.
- Không có multi-admin/phân quyền (chỉ 1 tài khoản admin).
- Không có CMS chỉnh nội dung qua admin (nội dung tĩnh, giống hệt bản gốc).

## Quy trình tài liệu & coding convention (theo yêu cầu người dùng)

- `CLAUDE.md` (gốc dự án) — tự động được đọc đầu mỗi phiên làm việc, tóm tắt dự án + trỏ tới các file dưới đây.
- `docs/BUSINESS_REQUIREMENTS.md` — nghiệp vụ chi tiết từng trang/chức năng.
- `docs/PLAN.md` — checklist việc: Đã làm / Đang làm / Chưa làm, cập nhật liên tục.
- `docs/CODING_CONVENTIONS.md` — quy ước code, style comment.
- Mỗi hàm phải có 1 dòng comment: chức năng của hàm + ngày sửa cuối cùng (không ghi lịch sử đầy đủ, chỉ ngày sửa gần nhất).
