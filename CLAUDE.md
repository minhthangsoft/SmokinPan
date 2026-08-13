# SmokinPanSite

Website nhà hàng **Smokin'Pan - Món ngon trên chảo nóng** (Vincom Mega Mall Royal City, Thanh Xuân, Hà Nội) bằng **ASP.NET Core MVC (.NET 10) + Tailwind v4 (npm) + EF Core/SQL Server**. Kiến trúc multi-page (MPA), không phải SPA.

**Lịch sử dự án:** Ban đầu dự án được dựng bằng cách clone pixel-perfect https://nhahangvian.com/ (Nhà hàng Vị An) làm khung kỹ thuật/thiết kế mẫu (2026-08-12 → 2026-08-13). Ngày 2026-08-13, quyết định thay toàn bộ nội dung/thương hiệu (tên, logo, màu, ảnh, thực đơn, testimonial, thông tin liên hệ) sang **Smokin'Pan** — trang Facebook thật của người dùng (https://www.facebook.com/smokinpan). Giữ nguyên khung kỹ thuật (layout, carousel, lightbox, form...) đã dựng, chỉ đổi nội dung/thương hiệu.

## Đọc trước khi làm bất cứ việc gì

1. [`docs/BUSINESS_REQUIREMENTS.md`](docs/BUSINESS_REQUIREMENTS.md) — nghiệp vụ từng trang/chức năng (nguồn sự thật về "phải làm gì")
2. [`docs/PLAN.md`](docs/PLAN.md) — việc nào đã làm / đang làm / chưa làm — cập nhật ngay khi hoàn thành việc gì
3. [`docs/CODING_CONVENTIONS.md`](docs/CODING_CONVENTIONS.md) — quy ước code, style comment (mỗi hàm cần 1 dòng comment: chức năng + ngày sửa cuối)
4. [`docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`](docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md) — thiết kế kỹ thuật gốc (kiến trúc, data model, trang/component — vẫn đúng về mặt kỹ thuật, chỉ nội dung branding trong đó đã lỗi thời)

## Thông tin doanh nghiệp thật (Smokin'Pan)

- Tên: Smokin'Pan - Món ngon trên chảo nóng
- Địa chỉ: B2-R3-22, Vincom Mega Mall Royal City, Thanh Xuân, Hà Nội (1 cơ sở duy nhất, khác Vị An có 2 cơ sở)
- SĐT: 096 454 52 58
- Giờ mở cửa: 8h30 - 21h00 hàng ngày
- Facebook: https://www.facebook.com/smokinpan

## Phạm vi đã chốt (không tự ý mở rộng)

- 7 trang: Trang chủ, Giới thiệu, Thực đơn (4 món có ảnh thật, không giá — chưa đủ dữ liệu giá đầy đủ, quyết định 2026-08-13), Đặt bàn, Album ảnh, Liên hệ, Bảo mật thông tin
- Form Đặt bàn & Liên hệ: lưu SQL Server thật, **không** gửi email
- Admin (`/admin/*`): xem danh sách đặt bàn/liên hệ, 1 tài khoản, Cookie Authentication
- **Không** làm: e-commerce/giỏ hàng thật, gửi email, bản tiếng Anh thật, tìm kiếm thật, nhiều admin, CMS

Chi tiết đầy đủ xem `docs/BUSINESS_REQUIREMENTS.md`.
