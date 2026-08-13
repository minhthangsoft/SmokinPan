# DishGrid Specification

## Overview
- Target file: `SmokinPanSite/Views/Home/Index.cshtml` ("Ẩm thực" section)
- Screenshot: none saved (Browser pane can't persist files — see session note); confirmed visually during extraction session.
- Interaction model: static grid, no interaction.

## Layout
- Container: `display: flex` (Bootstrap `.row`), 4 cards
- Card: `col-6 col-md-3` (Bootstrap grid — 2-column on mobile/tablet, 4-column ≥768px), `padding: 0 12px`
- Card image class on source site: `am_thuc_img`

## Content (verbatim, already in `docs/BUSINESS_REQUIREMENTS.md` — cross-referenced, matches)
1. Gà nướng thảo mộc — image `dishes/ga-nuong-thao-moc.jpg`
2. Cá quả nướng riềng mẻ — image `dishes/ca-qua-nuong-rieng-me.jpg`
3. Nem rán — image `dishes/nem-ran.jpg`
4. Gỏi cuốn tôm — image `dishes/goi-cuon-tom.jpg`

## Rebuild notes
- Existing Plan-1 implementation already uses a 4-column `md:grid-cols-4` Tailwind grid with the correct content — this spec confirms the responsive column split (2-col below 768px, 4-col at/above) matches Bootstrap's `col-6 col-md-3`, so Plan 1's Tailwind breakpoint choice (`md:` = 768px) is already correct, just needs real images swapped in for the current `bg-gray-200` placeholders.
