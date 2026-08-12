# TestimonialCarousel Specification

## Overview
- Target file: `SmokinPanSite/Views/Home/Index.cshtml` ("Cảm nhận khách hàng" section)
- Source site classes: `client_slides owl-carousel slick-initialized slick-slider slick-dotted` (initialized via Slick despite the leftover `owl-carousel` class name — likely a past migration from Owl Carousel to Slick that never cleaned up the old class)
- Interaction model: click-driven via dot navigation (same Slick pattern as HeroCarousel) — rebuild as vanilla JS.

## Slides
8 testimonials, `display: block` container. Content (name/role/quote) already verbatim in `docs/BUSINESS_REQUIREMENTS.md` and `SmokinPanSite/Controllers/HomeController.cs` — confirmed matching, no changes needed.

Avatar images: `.testimonial_image` class, real URLs in `docs/research/asset-manifest.json` → `home.testimonialAvatars` (8 images, mixed `.jpeg`/`.jpg`/`.webp` formats from source — normalize to `.jpg` on download in Task 6 for consistency, except keep `.webp` as-is since it's already a modern efficient format).

## Rebuild notes
- Plan 1's `HomeController.cs` currently has no avatar images at all (text-only testimonial cards) — Visual Rebuild should add `Testimonial.AvatarUrl` to the `Testimonial` record and render a small circular avatar per card, matching the source site's `testimonial_image` presence.
