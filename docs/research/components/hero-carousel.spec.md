# HeroCarousel Specification

## Overview
- Target file: `SmokinPanSite/Views/Home/Index.cshtml` (hero section) + `SmokinPanSite/wwwroot/js/hero-carousel.js`
- Interaction model: **click-driven** via dot navigation (Slick Carousel library on source site; rebuild as vanilla JS per `docs/CODING_CONVENTIONS.md` — match visual behavior, not the library). Scroll sweep confirmed no autoplay-on-scroll trigger and no header appearance change while scrolling past the hero (header `position: static`, `box-shadow: none` unchanged at scrollY 500px).

## Slides (3 total, real URLs in `docs/research/asset-manifest.json` → `home.heroSlides`)
1. `home/hero-1.jpg` (source: Banner-Michelin-01) — includes 3 circular badge overlays: "MICHELIN 2024", "MICHELIN 2025", "MICHELIN 2026" (text: "Vị An vinh dự có mặt trong danh sách MICHELIN SELECTED 2026")
2. `home/hero-2.jpg` (source: Banner-Michelin-02)
3. `home/hero-3.jpg` (source: Dam-da-huong-vi-viet-025) — overlay text observed: "Đậm đà" (script/display font) + "HƯƠNG VỊ CƠM VIỆT" (bold caps)

Overlay text is positioned over the image (not baked into the image itself based on DOM structure), right-aligned, in the site's display font.

## Computed Styles
- Navigation: dot indicators (`.slick-dots`), positioned bottom-center of hero
- Slide container: full-width, `overflow: hidden`
- Header stays `position: static` throughout — no sticky/shrink-on-scroll behavior anywhere on the homepage

## Responsive
- Not yet measured at mobile width — covered in Task 7's breakpoint sweep.

## Rebuild notes
- Rebuild as a simple vanilla-JS dot-indicator carousel: array of 3 slide objects (image + optional overlay text/badges), click a dot → fade/slide to that index, no autoplay observed on the live site (confirm again during Visual Rebuild QA — the extraction session did not wait long enough to rule out a slow autoplay interval).
