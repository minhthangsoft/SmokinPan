# GalleryGrid Specification (Giới thiệu page)

## Overview
- Target file: `SmokinPanSite/Views/About/Index.cshtml` (photo gallery section)
- Interaction model: click any photo → opens shared Lightbox component (`lightbox.spec.md`)

## Layout (masonry-style, asymmetric grid, real URLs in `docs/research/asset-manifest.json` → `gioiThieu.galleryImages`)
- `item-album-1`: `col-lg-4`, one large photo, `padding-bottom: 129.1%` (aspect-ratio trick via padding hack — modern rebuild should use CSS `aspect-ratio` instead)
- `item-album-2-3-4`: `col-lg-4` wrapper containing 3 sub-photos — `item-album-2` full-width top (`col-12 h-third-two`), `item-album-3` + `item-album-4` side-by-side below (`col-6 h-100` each)
- `item-album-5-6-7`: `col-lg-4` wrapper, same 1-over-2 sub-layout as the middle column (`item-album-5` full-width, `item-album-6` + `item-album-7` side-by-side)

Net effect: 3 equal-width columns (desktop), left column = 1 big photo, middle/right columns = 1 photo on top + 2 photos side-by-side below. All photos `hover-cursor-zoom-in` background-image divs (class `item-new-bg back-img`), lazy-loaded via `data-src`.

## Rebuild notes
- Use a CSS grid (`grid-template-columns: repeat(3, 1fr)`) with the middle/right columns as nested sub-grids (`grid-template-rows: 1fr 1fr`, bottom row split 2 columns) to reproduce this exact 1-big + (1-over-2)×2 asymmetric layout without the padding-percentage aspect-ratio hack — use `aspect-ratio` CSS property instead.
