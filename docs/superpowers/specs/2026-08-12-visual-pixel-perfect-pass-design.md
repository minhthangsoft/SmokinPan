# Thiết kế: Visual Pixel-Perfect Pass (Plan 2)

**Ngày:** 2026-08-12
**Trạng thái:** Đã duyệt
**Tiếp nối:** `docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md` (Plan 1 — Nền tảng & Backend, đã hoàn thành và merge vào `master`)

## Mục tiêu

Plan 1 đã dựng xong khung ứng dụng (routing, DB, form, admin) chạy đúng nghiệp vụ nhưng dùng theme Tailwind mặc định, ảnh placeholder xám, chưa có carousel/lightbox. Plan 2 khảo sát lại site gốc và build lại giao diện để đạt đúng yêu cầu ban đầu: **pixel-perfect với https://nhahangvian.com/**.

## Kiến trúc & thứ tự thực hiện

Chia làm 2 giai đoạn tuần tự, khả năng cao sẽ là 2 implementation plan riêng (do writing-plans quyết định khi lập kế hoạch chi tiết) vì giai đoạn 2 phụ thuộc hoàn toàn vào dữ liệu do giai đoạn 1 tạo ra:

1. **Giai đoạn Khảo sát (Extraction)** — không sửa code ứng dụng, chỉ tạo tài liệu + tải asset.
2. **Giai đoạn Build lại giao diện (Visual Rebuild)** — dùng dữ liệu từ (1) để sửa Tailwind config, Razor view, thêm JS tương tác.

## Giai đoạn Khảo sát (Extraction)

**Công cụ:** Browser pane hiện có, dùng theo kiểu tiết kiệm tài nguyên (mở → lấy dữ liệu → đóng ngay) do từng gặp sự cố crash khi giữ tab lâu.

**Sản phẩm đầu ra:**
- `docs/design-references/` — screenshot full-page desktop (1440px) + mobile (390px), cả 7 trang
- `docs/research/PAGE_TOPOLOGY.md` — cấu trúc từng trang, phần cố định/sticky, thứ tự section
- `docs/research/BEHAVIORS.md` — hành vi tương tác: carousel (hero, "Không gian nhà hàng"), lightbox (Giới thiệu, Album ảnh), hiệu ứng hover/scroll, breakpoint responsive. Xác định cơ chế bằng cách scroll trước, click sau (tránh nhầm giữa nội dung điều khiển bằng scroll và bằng click)
- `docs/research/components/*.spec.md` — 1 file/component (Header, Footer, HeroCarousel, DishGrid, TestimonialCarousel, GalleryGrid, Lightbox), giá trị CSS chính xác qua `getComputedStyle` (không ước lượng)
- Font thật tải về `wwwroot/fonts/` (tự host, không phụ thuộc Google Fonts CDN)
- Ảnh thật tải về `wwwroot/images/` (món ăn, không gian, gallery, logo, favicon, kể cả ảnh lớp overlay nếu có)
- Bảng màu trích xuất, sẵn sàng đưa vào Tailwind config

## Giai đoạn Build lại giao diện (Visual Rebuild)

**Cập nhật nền tảng CSS:**
- `tailwind.config`/`Styles/input.css`: thay theme mặc định bằng màu sắc, font, spacing thật
- Xoá `wwwroot/lib/bootstrap/*` (không dùng — dọn phần vendor code thừa mà review cuối Plan 1 đã nêu). Giữ `jquery`/`jquery-validation` vì đang phục vụ validate 2 form (Đặt bàn, Liên hệ)

**Build lại từng trang** (thay placeholder bằng ảnh/màu/font thật):
- Trang chủ: hero carousel 3 slide, carousel "Không gian nhà hàng", section "Ẩm thực"/"Truyền thông"/testimonial khớp pixel
- Giới thiệu + Album ảnh: ảnh thật + lightbox phóng to khi click
- Đặt bàn, Liên hệ, Thực đơn, Bảo mật thông tin: tinh chỉnh spacing/màu/font (nội dung/logic giữ nguyên từ Plan 1)
- Icon giỏ hàng: thêm hành vi mở/đóng drawer rỗng (UI-only, khớp hành vi thật của site gốc — trang Thực đơn không có sản phẩm)

**JS tương tác:** Vanilla JS thuần (không thêm framework SPA, theo `docs/CODING_CONVENTIONS.md`) — mỗi component tương tác (carousel, lightbox, cart drawer) một file riêng trong `wwwroot/js/`.

**Responsive:** Áp breakpoint đã khảo sát ở Giai đoạn Khảo sát cho từng trang.

## Testing / QA

- So sánh screenshot trực tiếp với bản gốc ở cả desktop và mobile (Giai đoạn 5 trong `docs/PLAN.md`), ghi nhận và sửa sai lệch còn lại
- Test thủ công mọi hành vi tương tác: carousel tự chuyển/điều hướng, lightbox mở/đóng, cart drawer mở/đóng, responsive tại 3 breakpoint
- `dotnet build` + `npm run build:css` + `dotnet test` (bộ test hiện có của Plan 1 không được phép hỏng) phải pass trước khi coi 1 task xong
- Cập nhật `docs/PLAN.md`: đánh dấu ✅ cho Giai đoạn 1, 4, 5 khi hoàn thành tương ứng

## Ngoài phạm vi (giữ nguyên từ Plan 1)

Không đổi các giới hạn đã chốt: không e-commerce/giỏ hàng thật, không gửi email, không bản tiếng Anh thật, không tìm kiếm thật, không nhiều admin, không CMS. Giao diện admin (`/admin/*`) không cần khớp bản gốc (bản gốc không có khu vực này) — giữ style tối giản hiện tại, chỉ cần rõ ràng dễ dùng.
