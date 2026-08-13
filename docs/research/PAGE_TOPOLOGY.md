# Page Topology — nhahangvian.com

## Global (every page)
- Header (bg `#6E453B`): logo, nav (Giới thiệu / Thực đơn / Đặt bàn / Album ảnh / Liên hệ — 24px, weight 500, white text, nav font), search box, EN link, cart icon
- Footer (bg `#64473F`): 2 cơ sở info, giờ mở cửa, social icon buttons (white circle, brand-color icon), copyright, link Bảo mật thông tin
- Primary CTA buttons: bg `#6E453B`, white text, `border-radius: 6px`
- Site built on WordPress with lazy-loaded images (`data-src`/`data-bg` attributes hold real URLs, `src`/inline style hold SVG placeholders) — extraction scripts must read the `data-*` attributes, not `src`/`background-image` directly, unless the element has already scrolled into view.

## Trang chủ (`/`)
1. Hero (carousel, 3 slides — `Banner-Michelin-01`, `Banner-Michelin-02`, `Dam-da-huong-vi-viet-025`)
2. Về chúng tôi (text)
3. Ẩm thực (4-item dish grid — Gà nướng thảo mộc, Cá quả nướng riềng mẻ, Nem rán, Gỏi cuốn tôm; class `am_thuc_img`)
4. Không gian nhà hàng (carousel, class `slick-3-item` — confirms this uses the Slick carousel jQuery plugin, 3 images)
5. Truyền thông (text + 1 image, mentions Hanoi Food Review)
6. Cảm nhận khách hàng (testimonial carousel, 8 items, class `testimonial_image` for avatars)

## Giới thiệu (`/gioi-thieu/`)
1. Banner "VỀ CHÚNG TÔI" (image: `gioi-thieu-ve-vian.png`)
2. Philosophy text blocks
3. Brand-name explanation ("Vị An")
4. Photo gallery (4 photos found: `HAN00061`, `HAN00028`, `HAN00052`, a drone shot — click to enlarge, lightbox)

## Thực đơn (`/thuc-don/`)
1. Heading only (stub, no products on live site — WooCommerce-based but empty)

## Đặt bàn (`/dat-ban/`)
1. Booking form (time, location, adult/child count, contact info)

## Album ảnh (`/album-anh/`)
1. 8 photo groups (2 branches × 4 areas), lightbox on click — not yet swept (Task 4)

## Liên hệ (`/lien-he/`)
1. Restaurant info block
2. Contact form

## Bảo mật thông tin (`/bao-mat-thong-tin/`)
1. Static privacy policy text (6 sections)

## Technical notes for Visual Rebuild
- **Carousel library:** the "Không gian nhà hàng" section's `slick-3-item` classes confirm the site uses **Slick Carousel** (jQuery plugin). Since Plan 1 already loads jQuery (for form validation), a vanilla-JS reimplementation is still preferred per `docs/CODING_CONVENTIONS.md` ("không thêm framework SPA" + prefer vanilla) rather than adding the Slick dependency — match its *visual behavior* (slide transition, arrow/dot nav), not its exact library.
- **Fonts:** original site's fonts (`SFProDisplay`, `iCielBC Downtown`) are commercially licensed and are NOT being re-hosted — see `docs/research/design-tokens.json` for the approved free substitutes (Inter, Be Vietnam Pro).
