# SmokinPanSite

Clone pixel-perfect website https://nhahangvian.com/ (Nhà hàng Vị An) bằng **ASP.NET Core MVC (.NET 10) + Tailwind v4 (npm) + EF Core/SQL Server**. Kiến trúc multi-page (MPA), không phải SPA.

## Đọc trước khi làm bất cứ việc gì

1. [`docs/BUSINESS_REQUIREMENTS.md`](docs/BUSINESS_REQUIREMENTS.md) — nghiệp vụ từng trang/chức năng (nguồn sự thật về "phải làm gì")
2. [`docs/PLAN.md`](docs/PLAN.md) — việc nào đã làm / đang làm / chưa làm — cập nhật ngay khi hoàn thành việc gì
3. [`docs/CODING_CONVENTIONS.md`](docs/CODING_CONVENTIONS.md) — quy ước code, style comment (mỗi hàm cần 1 dòng comment: chức năng + ngày sửa cuối)
4. [`docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`](docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md) — thiết kế kỹ thuật đầy đủ (kiến trúc, data model, trang/component)

## Phạm vi đã chốt (không tự ý mở rộng)

- 7 trang: Trang chủ, Giới thiệu, Thực đơn (đầy đủ danh mục/món/giá — khớp site gốc hiện tại, quyết định 2026-08-13, không phải giỏ hàng/đặt món thật), Đặt bàn, Album ảnh, Liên hệ, Bảo mật thông tin
- Form Đặt bàn & Liên hệ: lưu SQL Server thật, **không** gửi email
- Admin (`/admin/*`): xem danh sách đặt bàn/liên hệ, 1 tài khoản, Cookie Authentication
- **Không** làm: e-commerce/giỏ hàng thật, gửi email, bản tiếng Anh thật, tìm kiếm thật, nhiều admin, CMS

Chi tiết đầy đủ xem `docs/BUSINESS_REQUIREMENTS.md`.
