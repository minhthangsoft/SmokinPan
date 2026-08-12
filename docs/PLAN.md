# Kế hoạch triển khai — SmokinPanSite

Trạng thái: ✅ Đã làm · 🔄 Đang làm · ⬜ Chưa làm

Cập nhật file này mỗi khi hoàn thành một việc — đây là nguồn để biết đã làm tới đâu giữa các phiên làm việc.

## Giai đoạn 0 — Chuẩn bị & Tài liệu

- ✅ Brainstorm & chốt thiết kế với người dùng (2026-08-12)
- ✅ Viết design doc (`docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`)
- ✅ Viết `docs/BUSINESS_REQUIREMENTS.md`
- ✅ Viết `docs/CODING_CONVENTIONS.md`
- ✅ Viết `docs/PLAN.md` (file này)
- ⬜ Viết `CLAUDE.md` ở gốc dự án
- ⬜ `git init` + commit lần đầu
- ⬜ Lập kế hoạch triển khai chi tiết (writing-plans skill)

## Giai đoạn 1 — Khảo sát site gốc (Reconnaissance)

- ✅ Khảo sát cấu trúc điều hướng (6 trang + link Bảo mật thông tin ở footer)
- ✅ Lấy nội dung text thật của cả 7 trang (Trang chủ, Giới thiệu, Thực đơn, Đặt bàn, Album ảnh, Liên hệ, Bảo mật thông tin)
- ⬜ Screenshot full-page desktop (1440px) + mobile (390px) từng trang
- ⬜ Trích xuất font (Google Fonts / self-hosted) qua computed style
- ⬜ Trích xuất bảng màu (colors) qua computed style
- ⬜ Trích xuất favicon/meta/OG image
- ⬜ Sweep hành vi: scroll (header đổi khi scroll?), hover, click (carousel, lightbox, tabs), responsive breakpoint
- ⬜ Liệt kê toàn bộ ảnh/asset (bao gồm ảnh lớp overlay nếu có) cần tải về
- ⬜ Ghi lại `docs/research/BEHAVIORS.md` (hành vi/animation)

## Giai đoạn 2 — Nền tảng dự án (Foundation)

- ✅ Scaffold project ASP.NET Core MVC (.NET 10)
- ✅ Setup Tailwind v4 qua npm (`package.json`, `tailwind.config`, `Styles/input.css`, script `build:css`/`watch:css`)
- ✅ Cấu hình EF Core + connection string SQL Server
- ✅ Migration đầu tiên: `BookingRequest`, `ContactMessage`
- ✅ Cấu hình Cookie Authentication cho admin
- ⬜ Tải font thật, cấu hình trong CSS (chờ Giai đoạn 1 trích xuất font — Tailwind hiện dùng font mặc định)
- ⬜ Tải ảnh/asset chung (logo, favicon) vào `wwwroot/images/` (chờ Giai đoạn 1 trích xuất asset — `wwwroot/images/` chưa tồn tại)
- ✅ `dotnet build` pass lần đầu

## Giai đoạn 3 — Xây từng trang

- ✅ Layout chung: `_Layout`, `_Header`, `_Footer` (icon giỏ hàng chỉ là nút UI, chưa có `_CartDrawer`/`_Lightbox` riêng — chờ Giai đoạn 1 trích xuất ảnh trước khi xây các component này)
- ✅ Trang chủ (`/`)
- ✅ Giới thiệu (`/gioi-thieu`)
- ✅ Thực đơn (`/thuc-don`) — stub
- ✅ Đặt bàn (`/dat-ban`) — form + lưu DB
- ✅ Album ảnh (`/album-anh`)
- ✅ Liên hệ (`/lien-he`) — form + lưu DB
- ✅ Bảo mật thông tin (`/bao-mat-thong-tin`)
- ✅ Admin: `/admin/login`, `/admin/bookings`, `/admin/contacts`, `/admin/logout`

## Giai đoạn 4 — Hoàn thiện

- ⬜ Kiểm tra responsive (desktop/tablet/mobile) toàn bộ trang
- ⬜ Kiểm tra tất cả hành vi tương tác (carousel, lightbox, form validate, admin login)

## Giai đoạn 5 — QA trực quan (Visual QA Diff)

- ⬜ So sánh từng trang với bản gốc ở desktop (1440px)
- ⬜ So sánh từng trang với bản gốc ở mobile (390px)
- ⬜ Ghi nhận & sửa sai lệch còn lại
