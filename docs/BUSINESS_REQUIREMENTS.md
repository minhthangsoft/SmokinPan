# Nghiệp vụ website — Nhà hàng Vị An (clone nhahangvian.com)

Tài liệu này mô tả nghiệp vụ thực tế của từng trang/chức năng. Cập nhật file này khi nghiệp vụ thay đổi — đây là nguồn sự thật (source of truth) về "website phải làm gì", tách biệt với `PLAN.md` (theo dõi tiến độ) và `CODING_CONVENTIONS.md` (quy ước code).

## Thông tin nhà hàng (dùng chung mọi trang — Header/Footer)

- Tên: Vị An – Cơm ngon tròn vị
- Cơ sở 1: 145 Hoàng Cầu, Q. Đống Đa, Hà Nội — Hotline: 0904 816 145
- Cơ sở 2: 37 Quang Trung, Q. Hoàn Kiếm, Hà Nội — Hotline: 0867 100 337
- Email: nhahangvian@gmail.com
- Giờ mở cửa: Sáng 10h–14h, Chiều 18h–22h, tất cả các ngày trong tuần
- Có chỗ để xe ô tô tại nhà hàng
- Mạng xã hội: Facebook (facebook.com/nhahangvian), TikTok (@nhahangvian)

## Trang chủ (`/`)

- Hero carousel 3 slide (ảnh + có thể có text overlay)
- Section "Về chúng tôi": giới thiệu ngắn + triết lý nhà hàng
- Section "Ẩm thực": lưới 4 món ăn đặc trưng (Gà nướng thảo mộc, Cá quả nướng riềng mẻ, Nem rán, Gỏi cuốn tôm) — mỗi món có ảnh + mô tả ngắn
- Section "Không gian nhà hàng": carousel ảnh không gian quán
- Section "Truyền thông": nhắc tới các bài review (VD: Hanoi Food Review)
- Section "Cảm nhận khách hàng": carousel 8 đánh giá thật từ khách (tên, nghề nghiệp, nội dung)

## Trang Giới thiệu (`/gioi-thieu`)

- Banner "VỀ CHÚNG TÔI"
- Các đoạn văn giới thiệu triết lý, không gian, nguyên liệu
- Đoạn giải nghĩa tên thương hiệu: "Vị" (hương vị) + "An" (bình an, an yên)
- Gallery ảnh nhà hàng — **click ảnh để phóng to (lightbox)**

## Trang Thực đơn (`/thuc-don`)

- **Cập nhật 2026-08-13:** site gốc đã có thực đơn đầy đủ (khác với thực trạng "stub" khảo sát ngày 2026-08-12) — quyết định mở rộng scope để khớp site gốc.
- **Nghiệp vụ thật của site gốc:** thực đơn được trình bày dưới dạng **8 ảnh trang thực đơn đã scan/thiết kế sẵn** (không phải bảng giá dạng text/HTML) — clone hiển thị lại đúng 8 ảnh này theo dạng lưới ảnh (2 cột), không dựng bảng giá bằng text.
- Site gốc dùng nền tảng có giỏ hàng (WooCommerce) nhưng không có sản phẩm nào hiển thị dạng sản phẩm thật → clone chỉ giữ UI icon giỏ hàng ở header (rỗng), **không xây dựng logic e-commerce/checkout thật**.

## Trang Đặt bàn (`/dat-ban`)

- Form gồm: Thời gian đặt bàn (ngày + giờ), Địa điểm (chọn 1 trong 2 cơ sở), Số người lớn, Số trẻ em, Thông tin người đặt (họ tên, SĐT, email), Ghi chú.
- **Quy tắc:** Họ tên, SĐT, email, ngày/giờ, địa điểm là bắt buộc. Ghi chú không bắt buộc.
- Submit hợp lệ → lưu vào bảng `BookingRequest` → hiển thị thông báo thành công, **không gửi email**.
- Submit lỗi → hiển thị lỗi inline dưới từng field, giữ nguyên dữ liệu đã nhập.
- Text nhắc nhở hiển thị trên form: "Quý khách vui lòng đến trước thời gian đặt 15 phút để nhà hàng phục vụ quý khách được tốt nhất."

## Trang Album ảnh (`/album-anh`)

- 8 nhóm ảnh, chia theo 2 cơ sở × 4 khu vực mỗi cơ sở:
  - Cơ sở 37 Quang Trung: Tổng quan, Tầng 1, Tầng 2, Phòng VIP
  - Cơ sở 145 Hoàng Cầu: Tổng quan, Tầng 1, Tầng 2, Phòng VIP
- Click ảnh để phóng to (lightbox, dùng chung component với trang Giới thiệu)

## Trang Liên hệ (`/lien-he`)

- Hiển thị lại thông tin nhà hàng (2 cơ sở, hotline, email, website)
- Form liên hệ: họ tên, SĐT, email, nội dung tin nhắn (bắt buộc)
- Submit hợp lệ → lưu vào bảng `ContactMessage` → thông báo thành công, **không gửi email**

## Trang Bảo mật thông tin (`/bao-mat-thong-tin`)

- Trang tĩnh, chỉ link từ Footer (không có trong menu chính)
- Nội dung thật (lấy từ site gốc 2026-08-12), gồm mở đầu + 6 mục hỏi-đáp:
  1. Những thông tin cá nhân nào được thu thập? — tên, email khi đăng ký nhận bản tin
  2. Khi nào thông tin được thu thập? — khi đăng ký thành viên/bản tin
  3. Thông tin được lưu trong bao lâu? — đến khi người dùng yêu cầu hủy
  4. Thông tin của bạn được dùng làm gì? — nâng cao chất lượng bài viết; gửi email khuyến mại định kỳ
  5. Bảo vệ thông tin khách truy cập — dùng chứng chỉ SSL
  6. Các bên thứ ba — không bán/trao đổi/chuyển giao thông tin cho bên thứ ba
- Nội dung đầy đủ (verbatim) đặt trong View `Views/Privacy/Index.cshtml`, không cần bảng DB riêng (trang tĩnh).

## Khu vực Admin (`/admin/*`)

- **Không public**, chỉ nhà hàng/người quản trị dùng để xem yêu cầu khách gửi.
- `/admin/login`: đăng nhập bằng 1 tài khoản duy nhất (cấu hình sẵn, không có đăng ký).
- `/admin/bookings`: xem danh sách yêu cầu đặt bàn, sắp xếp mới nhất trước.
- `/admin/contacts`: xem danh sách liên hệ, sắp xếp mới nhất trước.
- `/admin/logout`: đăng xuất.
- Truy cập `/admin/*` khi chưa đăng nhập → tự động chuyển hướng về `/admin/login`.

## Rõ ràng KHÔNG làm (đã thống nhất với người dùng)

- Không có e-commerce/giỏ hàng thật, không có thanh toán.
- Không gửi email tự động khi có đặt bàn/liên hệ mới.
- Không có bản tiếng Anh (nút "EN" chỉ hiển thị, không có nội dung tiếng Anh thật).
- Không có chức năng tìm kiếm thật.
- Không có nhiều tài khoản admin / phân quyền.
- Không có CMS để chỉnh sửa nội dung trang qua giao diện admin (nội dung tĩnh trong code/view, giống hệt bản gốc).
