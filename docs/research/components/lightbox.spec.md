# Lightbox Specification

## Overview
- Target file: `SmokinPanSite/wwwroot/js/lightbox.js` (shared component, used on Giới thiệu + Album ảnh)
- Source site library: **LightGallery** (confirmed via `.lg-container`/`.lg-backdrop`/`.lg-outer`/`.lg-content`/`.lg-inner` DOM structure and an "lg" icon font). Rebuild as vanilla JS per `docs/CODING_CONVENTIONS.md` — match the visual/interaction behavior, don't add the LightGallery dependency.
- Interaction model: click-driven. Trigger elements have class `hover-cursor-zoom-in` (confirms `cursor: zoom-in` on hover as an affordance hint).

## Behaviors (verified live by clicking a real photo and inspecting the opened state)
- **Open:** click any gallery photo → `.lg-outer` gains `lg-visible lg-components-open` classes, backdrop (`.lg-backdrop`) fades to `opacity: 1`, `background-color: rgb(0, 0, 0)` (solid black, fully opaque once open).
- **Navigation:** Previous/Next buttons present (`.lg-prev`/`.lg-next`) — confirmed via `document.querySelector` (not yet click-tested for the transition animation itself; assume standard fade/slide between images, refine during Visual Rebuild QA if it looks off).
- **Close:** confirmed working via `.lg-close` button click — closes cleanly, removes `lg-visible`.

## Computed Styles
- Backdrop: `background-color: rgb(0, 0, 0)`, `opacity: 1` when open
- Image displayed via `<img>` inside `.lg-current`, `src` set to the real (non-lazy) URL directly

## Rebuild notes
- Vanilla-JS equivalent: on click of any `.gallery-photo` element, create/show a full-screen fixed-position overlay (`position: fixed; inset: 0; background: black;`), display the clicked image centered, wire up prev/next (cycle through the same page's photo array) and close (click backdrop, click close button, or Escape key — confirm Escape works on rebuild, wasn't explicitly tested against the live site this session).
