# Nghiệp vụ website — Smokin'Pan (Món ngon trên chảo nóng)

Tài liệu này mô tả nghiệp vụ thực tế của từng trang/chức năng. Cập nhật file này khi nghiệp vụ thay đổi — đây là nguồn sự thật (source of truth) về "website phải làm gì", tách biệt với `PLAN.md` (theo dõi tiến độ) và `CODING_CONVENTIONS.md` (quy ước code).

**Lịch sử:** Website ban đầu dựng bằng cách clone kỹ thuật nhahangvian.com (Vị An) làm khung mẫu (2026-08-12). Ngày 2026-08-13, đổi toàn bộ nội dung/thương hiệu sang **Smokin'Pan** — nhà hàng thật của người dùng, dữ liệu lấy từ trang Facebook chính chủ https://www.facebook.com/smokinpan (đã xác nhận quyền quản trị) + xác nhận trực tiếp từ người dùng.

## Thông tin nhà hàng (dùng chung mọi trang — Header/Footer)

- Tên: Smokin'Pan - Món ngon trên chảo nóng
- Địa chỉ: B2-R3-22, Vincom Mega Mall Royal City, Thanh Xuân, Hà Nội (**1 cơ sở duy nhất** — khác Vị An có 2 cơ sở, ảnh hưởng tới trang Đặt bàn/Album ảnh, xem bên dưới)
- Hotline: 096 454 52 58
- Giờ mở cửa: 8h30 – 21h00, tất cả các ngày trong tuần
- Mạng xã hội: Facebook (facebook.com/smokinpan)
- Slogan/mô tả: "Smokin'Pan – nơi hội tụ hương vị bùng nổ trên từng chảo nóng! Với những món ăn được chế biến trực tiếp trên chảo gang nóng hổi và hấp dẫn."

## Trang chủ (`/`)

- Hero: ảnh không gian quán thật (khai trương) + tên/slogan quán
- Section "Về chúng tôi": mô tả thương hiệu thật lấy từ bài đăng Facebook chính chủ (12/3/2025)
- Section "Món đặc trưng": lưới 4 món ăn có ảnh thật — Spaghetti sốt bò băm, Gà kim chi phô mai, Cơm burger sinh đôi sốt teriyaki, Cơm bò thái lát & trứng (mỗi món có ảnh + tên, **không có giá** — xem ghi chú trang Thực đơn)
- Section "Không gian quán": ảnh/carousel không gian thật (quán mới khai trương, 1 cơ sở)
- Section "Cảm nhận khách hàng": **chỉ có 1 đánh giá thật** (khác Vị An có 8) — hiển thị dạng thẻ đơn, không cần carousel

## Trang Giới thiệu (`/gioi-thieu`)

- Nội dung thương hiệu thật (bài đăng Facebook 12/3/2025): concept "món ăn chế biến và phục vụ ngay trên chảo nóng", phong cách hiện đại kết hợp tinh tế từng món ăn
- Gallery ảnh không gian quán thật — click ảnh để phóng to (lightbox, tái sử dụng component đã có)

## Trang Thực đơn (`/thuc-don`)

- **Quyết định 2026-08-13:** chỉ có 4 món ăn có ảnh rõ ràng từ Facebook (Spaghetti sốt bò băm, Gà kim chi phô mai, Cơm burger sinh đôi sốt teriyaki, Cơm bò thái lát & trứng) — có quan sát được bảng menu điện tử (TV) tại quán với nhiều danh mục hơn (Burger gà, Bò beefsteak, Cá hồi thơm lừng, Gà với thịt heo, Cơm chay, Gỏi thêm, Nước uống...) nhưng ảnh chụp xa/nhỏ, không đọc được giá chính xác — **không tự bịa giá**.
- Hiển thị dạng lưới ảnh 4 món đã có, không giá. Có thể bổ sung đầy đủ menu sau khi người dùng cung cấp dữ liệu giá.

## Trang Đặt bàn (`/dat-ban`)

- Form gồm: Thời gian đặt bàn (ngày + giờ), Số người lớn, Số trẻ em, Thông tin người đặt (họ tên, SĐT, email), Ghi chú.
- **Đã bỏ trường "chọn cơ sở"** (Smokin'Pan chỉ có 1 địa điểm, khác Vị An 2 cơ sở) — form gửi thẳng tới địa chỉ duy nhất.
- **Quy tắc:** Họ tên, SĐT, email, ngày/giờ là bắt buộc. Ghi chú không bắt buộc.
- Submit hợp lệ → lưu vào bảng `BookingRequest` → hiển thị thông báo thành công, **không gửi email**.
- Submit lỗi → hiển thị lỗi inline dưới từng field, giữ nguyên dữ liệu đã nhập.

## Trang Album ảnh (`/album-anh`)

- **Đã đổi cấu trúc** so với bản Vị An (8 nhóm ảnh theo 2 cơ sở × 4 khu vực) — Smokin'Pan chỉ có 1 cơ sở, mới khai trương, hiện có 2 ảnh không gian thật (ảnh khai trương với biển hiệu, ảnh khu vực có bảng menu điện tử). Hiển thị dạng lưới ảnh đơn giản, không chia nhóm theo cơ sở.
- Click ảnh để phóng to (lightbox, dùng chung component với trang Giới thiệu)

## Trang Liên hệ (`/lien-he`)

- Hiển thị lại thông tin nhà hàng (địa chỉ, hotline, giờ mở cửa)
- Form liên hệ: họ tên, SĐT, email, nội dung tin nhắn (bắt buộc)
- Submit hợp lệ → lưu vào bảng `ContactMessage` → thông báo thành công, **không gửi email**

## Trang Bảo mật thông tin (`/bao-mat-thong-tin`)

- Trang tĩnh, chỉ link từ Footer (không có trong menu chính)
- Nội dung giữ nguyên cấu trúc 6 mục hỏi-đáp đã dựng trước đó (nội dung chính sách chung, không đặc thù theo tên thương hiệu) — chỉ đổi tên thương hiệu nhắc tới trong bài (nếu có) từ "Vị An" sang "Smokin'Pan".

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
- Không có CMS để chỉnh sửa nội dung trang qua giao diện admin (nội dung tĩnh trong code/view).
- Không tự bịa giá món ăn khi chưa có dữ liệu giá chính xác.
