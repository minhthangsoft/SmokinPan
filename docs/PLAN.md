# Kế hoạch triển khai — SmokinPanSite

Trạng thái: ✅ Đã làm · 🔄 Đang làm · ⬜ Chưa làm

Cập nhật file này mỗi khi hoàn thành một việc — đây là nguồn để biết đã làm tới đâu giữa các phiên làm việc.

## Giai đoạn 0 — Chuẩn bị & Tài liệu

- ✅ Brainstorm & chốt thiết kế với người dùng (2026-08-12)
- ✅ Viết design doc (`docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`)
- ✅ Viết `docs/BUSINESS_REQUIREMENTS.md`
- ✅ Viết `docs/CODING_CONVENTIONS.md`
- ✅ Viết `docs/PLAN.md` (file này)
- ✅ Viết `CLAUDE.md` ở gốc dự án
- ✅ `git init` + commit lần đầu
- ⬜ Lập kế hoạch triển khai chi tiết (writing-plans skill)

## Giai đoạn 1 — Khảo sát site gốc (Reconnaissance)

- ✅ Khảo sát cấu trúc điều hướng (6 trang + link Bảo mật thông tin ở footer)
- ✅ Lấy nội dung text thật của cả 7 trang (Trang chủ, Giới thiệu, Thực đơn, Đặt bàn, Album ảnh, Liên hệ, Bảo mật thông tin)
- ✅ ~~Screenshot full-page desktop (1440px) + mobile (390px) từng trang~~ — **không làm được**: công cụ browser hiện có không có chức năng lưu screenshot thành file `.png` (chỉ xem trực tiếp). Đã quyết định (2026-08-13): bỏ qua PNG, so sánh trực quan trực tiếp bằng browser song song ở Giai đoạn 5 thay vì diff ảnh tĩnh.
- ✅ Trích xuất font (self-hosted trực tiếp bởi site, KHÔNG phải Google Fonts) qua computed style — 2 font gốc (SF Pro Display của Apple, iCielBC Downtown trả phí) có giấy phép không cho phép re-host, đã thay bằng font miễn phí tương tự (Inter, Be Vietnam Pro) — xem `docs/research/design-tokens.json`
- ✅ Trích xuất bảng màu (colors) qua computed style
- ✅ Trích xuất favicon/meta/OG image
- ✅ Sweep hành vi: scroll (header không đổi khi scroll), hover, click (carousel, lightbox), responsive breakpoint (nav collapse tại 992px, dish grid tại 768px — xem ghi chú "Known gap" trong BEHAVIORS.md về việc chưa resize được viewport thật xuống 390px)
- ✅ Liệt kê toàn bộ ảnh/asset cần tải về + đã tải thật (39 file ảnh + favicon + logo vào `SmokinPanSite/wwwroot/images/`)
- ✅ Ghi lại `docs/research/BEHAVIORS.md` (hành vi/animation)
- **Đã quyết định (2026-08-13):** `/thuc-don/` mở rộng scope để khớp site gốc — site gốc hiển thị thực đơn dưới dạng **8 ảnh trang đã scan sẵn** (không phải bảng giá text). Đã tải 8 ảnh về `wwwroot/images/menu/`, cập nhật `CLAUDE.md`/`BUSINESS_REQUIREMENTS.md`, xây lại `MenuController`/`Views/Menu/Index.cshtml` để hiển thị dạng lưới ảnh.
- **Đã xác nhận:** `/lien-he/` trên site thật không có form liên hệ (chỉ có thông tin + bản đồ) — form liên hệ trong dự án này là tính năng chủ động thêm vào (đã chốt phạm vi từ trước), không phải sao chép từ site gốc. Giữ nguyên như đã thiết kế.

## Giai đoạn 2 — Nền tảng dự án (Foundation)

- ✅ Scaffold project ASP.NET Core MVC (.NET 10)
- ✅ Setup Tailwind v4 qua npm (`package.json`, `tailwind.config`, `Styles/input.css`, script `build:css`/`watch:css`)
- ✅ Cấu hình EF Core + connection string SQL Server
- ✅ Migration đầu tiên: `BookingRequest`, `ContactMessage`
- ✅ Cấu hình Cookie Authentication cho admin
- ✅ Tải font thật (Inter, Be Vietnam Pro — thay thế miễn phí, xem ghi chú giấy phép ở Giai đoạn 1) vào `wwwroot/fonts/`
- ✅ Tải ảnh/asset chung (logo, favicon) vào `wwwroot/images/` + `wwwroot/favicon.ico`
- ✅ Cấu hình font/màu thật trong `Styles/input.css` (Tailwind v4 `@theme` + `@font-face`: `--font-sans`/`--font-display`, `--color-brand-header/footer/heading/body`), áp dụng vào `_Layout`/`_Header`/`_Footer` + 7 trang public. Đã kiểm tra trực quan qua dev server — phát hiện và sửa lỗi nền `<body>` trong suốt bị trình duyệt tô đen theo dark mode OS (thêm `bg-white` tường minh).
- ✅ `dotnet build` pass lần đầu

## Giai đoạn 3 — Xây từng trang

- ✅ Layout chung: `_Layout`, `_Header`, `_Footer` (icon giỏ hàng chỉ là nút UI, chưa có `_CartDrawer`/`_Lightbox` riêng — chờ Giai đoạn 1 trích xuất ảnh trước khi xây các component này)
- ✅ Trang chủ (`/`)
- ✅ Giới thiệu (`/gioi-thieu`)
- ✅ Thực đơn (`/thuc-don`) — hiển thị 8 ảnh trang thực đơn thật (xem quyết định 2026-08-13 ở Giai đoạn 1)
- ✅ Đặt bàn (`/dat-ban`) — form + lưu DB
- ✅ Album ảnh (`/album-anh`)
- ✅ Liên hệ (`/lien-he`) — form + lưu DB
- ✅ Bảo mật thông tin (`/bao-mat-thong-tin`)
- ✅ Admin: `/admin/login`, `/admin/bookings`, `/admin/contacts`, `/admin/logout`
- ✅ Hero carousel, "Về chúng tôi" mini-carousel, "Không gian nhà hàng" carousel, testimonial carousel (autoplay + dots, `wwwroot/js/carousel.js`) — xem `docs/superpowers/plans/2026-08-13-visual-rebuild-plan.md`
- ✅ Lightbox (Giới thiệu gallery + Album ảnh, `wwwroot/js/lightbox.js`) — click phóng to, prev/next, Escape, click nền để đóng
- ✅ Mobile nav hamburger toggle (breakpoint 992px khớp site gốc)

## Giai đoạn 4 — Hoàn thiện

- ✅ Kiểm tra responsive (desktop/tablet/mobile) toàn bộ trang — đã resize viewport thật (390/768/1440px, xác nhận qua `window.innerWidth`) và kiểm tra cả 7 trang: không trang nào tràn ngang (`body.scrollWidth` khớp viewport ở mọi breakpoint). Phát hiện & sửa 2 lỗi: (1) lưới món ăn Trang chủ thiếu `grid-cols-2` ở mobile (mặc định co về 1 cột thay vì 2 cột như site gốc) — đã thêm; (2) gallery Giới thiệu dùng breakpoint `md` (768px) thay vì `lg` (992px) như site gốc thật — đã sửa thành `lg:grid-cols-3`. Xác nhận nav ẩn/hiện đúng tại 992px, dish grid 2→4 cột đúng tại 768px, gallery 1→3 cột đúng tại 992px.
- ✅ Kiểm tra tất cả hành vi tương tác (carousel, lightbox, form validate, admin login) — đã QA trực quan thật qua dev server (2026-08-13): hero carousel dot click chuyển đúng slide (sau khi sửa lỗi z-index chấm bị đè ở review cuối), testimonial carousel dùng chấm màu brand đúng, lightbox mở/next/close hoạt động đúng trên cả Giới thiệu và Album ảnh (kèm khoá scroll nền + alt text đúng), mobile nav hamburger toggle mở/đóng đúng trạng thái aria-expanded; form validate/admin login đã có sẵn từ Foundation plan

## Giai đoạn 5 — QA trực quan (Visual QA Diff)

- ✅ So sánh từng trang với bản gốc ở desktop (1440px) — mở song song site gốc và clone qua browser thật (2026-08-13), so sánh Trang chủ, Giới thiệu, Album ảnh chi tiết; Thực đơn/Đặt bàn/Liên hệ/Bảo mật đã xác nhận đúng ở Giai đoạn 1-4, không phát hiện thêm sai lệch mới.
- ⬜ So sánh từng trang với bản gốc ở mobile (390px) — chưa làm lượt này, nên làm trước khi bàn giao cuối.
- ✅ Ghi nhận & sửa sai lệch còn lại — phát hiện 4 sai lệch thật và đã sửa:
  1. **Hero banner thừa lớp text overlay:** site gốc không có H1/tagline/CTA đè lên ảnh hero — cả 3 ảnh hero đã có text quảng cáo in sẵn trong file ảnh (vd "MICHELIN SELECTED 2026", "Đậm đà HƯƠNG VỊ CƠM VIỆT"). Bản clone từng thêm lớp H1 riêng gây chồng chữ xấu — đã xoá lớp overlay.
  2. **"Không gian nhà hàng" sai kiểu hiển thị:** site gốc hiện **3 ảnh tĩnh cạnh nhau cùng lúc** (class `slick-3-item` nghĩa là "hiện 3 item/lần", không phải "3 slide riêng luân phiên"). Bản clone từng dựng thành carousel xoay từng ảnh — đã sửa thành lưới 3 cột tĩnh.
  3. **Khung viền trang trí góc cắt bị crop mất:** các ảnh món ăn và ảnh không gian nhà hàng trên site gốc có khung viền trang trí (cut-corner bracket) **in sẵn trong file ảnh** (không phải CSS) — bản clone dùng `aspect-square object-cover` crop mất phần khung. Đã sửa dùng đúng tỷ lệ khung ảnh gốc (`aspect-[1189/1699]` cho món ăn, `aspect-[3/4]` cho không gian) + `object-contain` để giữ nguyên khung.
  4. **Testimonial thiếu avatar khách hàng:** site gốc hiển thị ảnh avatar tròn 100x100px cho mỗi trong 8 đánh giá — bản clone chỉ có text. Đã thêm `Testimonial.AvatarUrl`, wire 8 ảnh avatar đã tải sẵn từ Giai đoạn 1.
- **Sai lệch nhỏ chưa sửa (ghi nhận, không chặn release):** section "Không gian nhà hàng" trên site gốc có nền màu be/texture trang trí, bản clone đang nền trắng đơn giản; site gốc có nút "Xem thêm" dưới "Không gian nhà hàng" (clone không có, nhưng Album ảnh đã đóng vai trò tương đương).

## Giai đoạn 6 — Rebrand sang Smokin'Pan (thương hiệu thật của người dùng)

Bối cảnh: sau khi hoàn thiện bản clone kỹ thuật Vị An, người dùng xác nhận đây là nhà hàng thật của họ (Facebook: facebook.com/smokinpan) và quyết định (2026-08-13) thay toàn bộ nội dung Vị An bằng nội dung Smokin'Pan thật, giữ nguyên kiến trúc/component kỹ thuật đã xây (carousel, lightbox, form, admin).

- ✅ Cập nhật `CLAUDE.md` + viết lại `docs/BUSINESS_REQUIREMENTS.md` theo thông tin Smokin'Pan thật (địa chỉ B2-R3-22 Vincom Mega Mall Royal City, hotline 096 454 52 58, giờ mở 8h30-21h00, 1 cơ sở duy nhất)
- ✅ Thay logo, favicon, `_Header`/`_Footer`/`_Layout` (title, brand name, mạng xã hội)
- ✅ Thêm font Anton (self-hosted, giấy phép OFL) cho `--font-display`, màu thương hiệu trích xuất từ logo (`--color-brand-heading`, `--color-brand-cream`)
- ✅ Trang chủ: nội dung "Về chúng tôi" từ Facebook chính chủ, 4 món đặc trưng có ảnh thật, bỏ section "Không gian nhà hàng"/"Truyền thông" (không có nội dung thật tương ứng), rút gọn "Cảm nhận khách hàng" còn 1 đánh giá thật
- ✅ Giới thiệu: thay toàn bộ text triết lý thương hiệu, gallery rút từ 7 ảnh xuống 2 ảnh không gian thật (quán mới khai trương, 1 cơ sở)
- ✅ Album ảnh: rút từ 8 nhóm/2 cơ sở xuống 2 ảnh không gian thật
- ✅ Đặt bàn: bỏ dropdown chọn cơ sở (chỉ có 1 địa điểm) — xoá `Branch` khỏi model/DB (migration `RemoveBookingBranch`), cập nhật admin bookings list
- ✅ Thực đơn: xây lại theo quyết định đã chốt (2026-08-13) — chỉ hiển thị 4 món có ảnh thật, không bịa giá/danh mục (khác quyết định cũ ở Giai đoạn 1 vốn dành cho Vị An)
- ✅ Liên hệ: thay thông tin liên hệ hiển thị bằng dữ liệu Smokin'Pan thật
- ✅ Bảo mật thông tin: thay tên thương hiệu "Vị An" → "Smokin'Pan" trong toàn bộ nội dung (giữ nguyên cấu trúc 6 mục)
- ✅ Sửa tiêu đề trang admin login còn sót "Admin Vị An" → "Admin Smokin'Pan" (phát hiện khi QA thủ công)
- ✅ `dotnet build` + `npm run build:css` pass, không lỗi
- ✅ QA thủ công qua dev server: kiểm tra text nội dung cả 7 trang public + `/admin/login` đúng thương hiệu Smokin'Pan, không còn sót "Vị An"/"nhahangvian"/"Quang Trung"/"Hoàng Cầu"; form Đặt bàn xác nhận không còn field chọn cơ sở
- ✅ Sửa phong cách section "Ẩm thực" + "Không gian nhà hàng" cho giống trang đích (user yêu cầu "giống càng nhiều càng tốt", 2026-08-13): áp dụng `.framed-photo` (khung viền đen + viền kem + góc cắt chéo — class đã có sẵn nhưng chưa dùng) cho 4 ảnh món + 3 ảnh không gian; ảnh món chuyển sang tỷ lệ dọc `aspect-[1189/1699]` rộng 85% căn giữa + layout so le (ô lẻ ảnh trên, ô chẵn ảnh dưới qua `flex-col-reverse`) đúng `am_thuc_item` của site gốc; ảnh không gian tỷ lệ `aspect-[3/4]`, ảnh giữa to hơn 2 ảnh bên (mô phỏng `slick-3-item-1`); thêm nền kem `#fff2ee` cho section Ẩm thực (`.section-dish-bg`) + swoosh trang trí dưới tiêu đề section (`.section-title-flourish`, SVG màu thương hiệu thay cho `bottom-title.png` của site gốc); tiêu đề section in hoa. Đã `npm run build:css` + `dotnet build` pass, QA qua dev server OK.
- ✅ Tăng cỡ tiêu đề section trên trang chủ cho font NT Akashii đỡ nhỏ (2026-08-13, user thấy chữ quá nhỏ): tiêu đề 5 section (Về chúng tôi, Ẩm thực, Không gian nhà hàng, Truyền thông, Cảm nhận khách hàng) từ `text-3xl` → `text-4xl md:text-5xl`, nhất quán; riêng "Về chúng tôi" thêm swoosh bản canh trái (`.section-title-flourish-left`) + in hoa + tracking cho đẹp. Đã `npm run build:css` (class `.section-title-flourish-left`, `.text-4xl`, `.md:text-5xl` có trong site.css) + `dotnet build` pass (build sang thư mục tạm vì dll đang bị khóa bởi phiên debug VS Code).
- ✅ Sửa nền "Về chúng tôi" + phóng to video "Truyền thông" (2026-08-13, user feedback): (1) section "Về chúng tôi" trước bị bó trong `max-w-5xl` nên nền không full — chuyển section thành full-width (background cover) + bọc content trong `mx-auto max-w-5xl`; đổi nền sang đúng ảnh nền của site đích `custom-bg.jpg` (4000×2202, user đã tải) + lớp phủ kem `rgba(255,242,238,.86)` (`.section-about-bg::before`) + texture thật `noise-black.png` (220×220, user đã tải, `background-size:500px`, opacity .3) thay cho SVG noise cũ — cả 2 file copy vào `wwwroot/images/smokinpan/`; (2) video "Truyền thông" mở rộng `max-w-md`(448px) → `max-w-[900px]` đúng chuẩn site đích, thêm `aspect-video`(16:9) + `rounded-2xl` + `shadow-lg`. Đã `npm run build:css` + `dotnet build` (thư mục tạm) pass.
- ✅ Tăng cỡ chữ menu điều hướng (2026-08-13, user thấy menu nhỏ): trang đích dùng nav-link 1.5rem (24px) còn header đang `text-lg`(18px) — nâng lên `text-xl`(20px) mặc định + `xl:text-2xl`(24px) trên màn hình ≥1280px để khớp cỡ trang đích mà không tràn layout 992–1280px. Đã `npm run build:css` (`.xl\:text-2xl` có trong site.css) + `dotnet build` (thư mục tạm) pass.
- ✅ Tăng tiếp menu thêm 0.5rem (2026-08-13, user vẫn thấy nhỏ): header từ `text-xl`/`xl:text-2xl` (20/24px) → `text-[1.75rem]`/`xl:text-[2rem]` (28/32px). Đồng thời đổi nền section "Không gian nhà hàng"/"Cảm nhận khách hàng" (`.section-space-bg`) từ `interior-grand-opening.jpg` → `custom-bg.jpg` (user thấy đẹp hơn), đồng nhất với "Về chúng tôi". Đã `npm run build:css` + `dotnet build` (thư mục tạm) pass.
- ✅ Hero slides: thay slide đơn (interior-grand-opening) bằng carousel 5 ảnh landscape mới 2048×1365 lấy từ `D:\Claude AI\Image` (5 ảnh chưa có trong project, đối chiếu bằng hash MD5) → copy thành `hero-interior-01..05.jpg` trong `wwwroot/images/smokinpan/`, cập nhật `HomeController.HeroSlides`. (2026-08-13)
- ✅ Ô tìm kiếm trên menu được phóng to cân đối (2026-08-13): từ `text-sm px-3 py-1` → `h-11 w-48 rounded-full text-base` + viền `border-white/25`, nền `bg-white/10`, hiệu ứng focus.
- ✅ Rà soát & đồng bộ phong cách toàn site (2026-08-13): trang Thực đơn dùng lại đúng style ẩm thực trang chủ (`.section-dish-bg` + `framed-photo aspect-[1189/1699]` + tiêu đề swoosh); trang Giới thiệu + Album ảnh: ảnh gallery bọc `.framed-photo aspect-[4/3]`, tiêu đề h1/h2 thêm swoosh + in hoa + cỡ `text-4xl md:text-5xl`; carousel "Về chúng tôi" trên trang chủ đổi `aspect-video` → `aspect-[4/3]` để cắt ảnh dọc đỡ hơn. Đã `npm run build:css` + `dotnet build` (thư mục tạm) pass.
- ⬜ Cân nhắc dọn `@font-face` Be Vietnam Pro không dùng nữa trong `Styles/input.css` (không chặn release)
- ⬜ Xem xét 3 file video đã tải về `D:\Claude AI\Image` (chưa quyết định có dùng hay không)
