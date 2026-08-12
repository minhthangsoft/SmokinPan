# Behaviors — nhahangvian.com

## Site-wide
- Site is WordPress-based, images lazy-loaded via `data-src`/`data-bg` attributes (real URL) with an inline SVG placeholder as the initial `src`/background.
- Carousel library: **Slick Carousel** (jQuery plugin) — used for hero, homepage "Về chúng tôi" mini-gallery, "Không gian nhà hàng", and testimonials. All click-driven via dot navigation; no evidence of scroll-triggered fade-in animations (`data-aos`/`.wow`/`data-animation` — 0 matches found).
- Header: `position: static`, no sticky/shrink/shadow-on-scroll behavior anywhere (confirmed via computed style diff at scrollY 0 vs 500px on the homepage).

## Trang chủ
- **Hero carousel:** 3 slides, click-driven via dots. Slide 1 has 3 circular "MICHELIN 2024/2025/2026" badge overlays + "Vị An vinh dự có mặt trong danh sách MICHELIN SELECTED 2026" text. Other slides have large display-font overlay text (e.g. "Đậm đà" + "HƯƠNG VỊ CƠM VIỆT").
- **"Về chúng tôi" mini-carousel:** a separate, smaller 5-image carousel embedded within the About text section on the homepage (class `slick-about`) — same 5 images as the full `/gioi-thieu/` page gallery (shared asset, not a separate download).
- **"Không gian nhà hàng" carousel:** 3 images (class `slick-3-item`), click-driven. Source-site alt-text bug: images are alt-tagged "Gỏi cuốn tôm 1/2/3" (dish alt text, mismatched — a pre-existing content bug on the live site, not something to intentionally replicate; use accurate alt text like "Không gian nhà hàng 1/2/3" in the rebuild).
- **Testimonial carousel:** 8 slides, click-driven, class shows both `owl-carousel` and `slick-initialized` (leftover class from a past library migration — Slick is what's actually active).
- **Dish grid:** static, no interaction. Bootstrap `col-6 col-md-3` responsive split (2-col below 768px, 4-col at/above) — already matches Plan 1's Tailwind `md:grid-cols-4` choice.

## Font rendering (site-wide)
- Display/brand font (`iCielBC Downtown`, commercial — substituted with **Be Vietnam Pro**): used for nav links (24px/500) AND headings/h1 (confirmed on "Vị An – Cơm ngon tròn vị", 32px/500) — broader role than initially assumed from Task 1's nav-only sample.
- Body font (`SFProDisplay`, Apple-restricted — substituted with **Inter**): body text, weights 500/800/900 + 500-italic.

## Giới thiệu
- **Photo gallery lightbox:** click-driven, library is **LightGallery** (`.lg-container`/`.lg-outer`/`.lg-backdrop` DOM, `lg` icon font). Verified live: click opens with black opaque backdrop + prev/next/close controls; close button works cleanly.
- **Gallery grid layout:** asymmetric masonry (1 big photo + two 1-over-2 sub-grids) — see `docs/research/components/gallery-grid.spec.md`. 7 real photos, `hover-cursor-zoom-in` on each.
- No separate carousel on this page — the gallery grid is static, only the lightbox is interactive.

## Album ảnh
- Same lightbox mechanism as Giới thiệu (`hover-cursor-zoom-in` class + `data-src` lazy-load pattern identical) — reuses the shared Lightbox component, not re-verified by a second live click-test since the DOM signature is identical.
- Each of the 8 groups (2 branches × 4 areas) appears to have its own mini-gallery of multiple photos on the live site; this rebuild's scope (per `docs/superpowers/specs/2026-08-12-nhahangvian-clone-design.md`) only needs one representative photo per group to match the existing `GalleryController.cs` structure — full per-group sub-galleries are not in scope.

## Đặt bàn, Liên hệ, Thực đơn, Bảo mật thông tin
- Not yet swept — covered in Task 5.

## Responsive Breakpoints
- Not yet swept — covered in Task 7.
