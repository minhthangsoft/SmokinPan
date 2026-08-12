# Visual Extraction (Giai đoạn Khảo sát) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (recommended for this plan) to execute task-by-task in the current session. This plan is browser-automation-heavy and inherently sequential (one live browser session, one page at a time) — do NOT use subagent-driven-development for it; see "Execution Note" at the end. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Produce the complete set of design-reference artifacts (screenshots, computed CSS, real fonts, real images, behavior documentation) needed to rebuild SmokinPanSite's UI pixel-perfect against https://nhahangvian.com/. This plan does NOT modify the running application — it only reads the live site and writes documentation/asset files.

**Architecture:** Sequential browser-automation tasks against the live site using the Browser tool (resource-conservative: open a tab, extract, close/navigate away — do not hold tabs open across tasks). Each task's output is a concrete, verifiable file under `docs/design-references/`, `docs/research/`, `SmokinPanSite/wwwroot/fonts/`, or `SmokinPanSite/wwwroot/images/`.

**Tech Stack:** Browser MCP tool (screenshot, `read_page`, `javascript_tool` for `getComputedStyle` extraction), Node.js (already set up in `SmokinPanSite/` from Plan 1) for a batch asset-download script, `curl` for font file downloads.

## Global Constraints

- Do not modify any file under `SmokinPanSite/Controllers/`, `SmokinPanSite/Models/`, `SmokinPanSite/Data/`, or any `.cshtml` view — this plan is extraction-only. The next plan (Visual Rebuild) consumes this plan's output.
- Target site: `https://nhahangvian.com/` — routes: `/`, `/gioi-thieu/`, `/thuc-don/`, `/dat-ban/`, `/album-anh/`, `/lien-he/`, `/bao-mat-thong-tin/`.
- Font: download and self-host (per design doc decision) — no Google Fonts CDN `<link>` in the final app.
- Every screenshot at exactly two viewports: desktop 1440×900, mobile 390×844.
- Browser tool usage must stay resource-conservative: one tab at a time, close/navigate away when done with a page, avoid leaving idle tabs open between tasks (per prior crash incident).
- All extracted colors/CSS values must come from `getComputedStyle()` output, never estimated.

---

## Task 1: Global setup — page topology, asset discovery script, color/font inventory

**Files:**
- Create: `docs/research/PAGE_TOPOLOGY.md`
- Create: `docs/research/asset-manifest.json`
- Create: `docs/research/design-tokens.json`

**Interfaces:**
- Produces: `docs/research/asset-manifest.json` — consumed by Task 6 (asset download).
- Produces: `docs/research/design-tokens.json` — consumed by the Visual Rebuild plan's Tailwind config task.

- [ ] **Step 1: Open the homepage in the Browser tool**

Navigate to `https://nhahangvian.com/`.

- [ ] **Step 2: Run the asset-discovery script via the Browser tool's JS execution capability**

```javascript
JSON.stringify({
  images: [...document.querySelectorAll('img')].map(img => ({
    src: img.src || img.currentSrc,
    alt: img.alt,
    width: img.naturalWidth,
    height: img.naturalHeight,
    parentClasses: img.parentElement?.className || '',
    position: getComputedStyle(img).position
  })),
  backgroundImages: [...document.querySelectorAll('*')].filter(el => {
    const bg = getComputedStyle(el).backgroundImage;
    return bg && bg !== 'none';
  }).map(el => ({
    url: getComputedStyle(el).backgroundImage,
    element: el.tagName + '.' + (el.className?.toString().split(' ')[0] || '')
  })),
  fontFamilies: [...new Set([...document.querySelectorAll('h1,h2,h3,h4,p,a,button,nav,span')].map(el => getComputedStyle(el).fontFamily))],
  favicons: [...document.querySelectorAll('link[rel*="icon"]')].map(l => ({ href: l.href, sizes: l.sizes?.toString() || '' })),
  ogImage: document.querySelector('meta[property="og:image"]')?.content || null
}, null, 2)
```

Save the raw JSON string output to `docs/research/asset-manifest.json`.

- [ ] **Step 3: Verify the manifest file**

Run: `node -e "JSON.parse(require('fs').readFileSync('docs/research/asset-manifest.json', 'utf8')); console.log('valid JSON')"`
Expected: `valid JSON` (confirms the saved file is well-formed, not truncated Browser-tool output)

- [ ] **Step 4: Extract the color palette**

Via the Browser tool, run this script on the homepage to sample computed colors from the key elements (header background, body text, primary buttons/links, footer background):

```javascript
JSON.stringify({
  headerBg: getComputedStyle(document.querySelector('header, .header, nav')?.closest('header') || document.body).backgroundColor,
  bodyText: getComputedStyle(document.body).color,
  headingColor: getComputedStyle(document.querySelector('h1, h2') || document.body).color,
  linkColor: getComputedStyle(document.querySelector('a') || document.body).color,
  primaryButtonBg: (() => {
    const btn = [...document.querySelectorAll('a,button')].find(el => /đặt bàn/i.test(el.textContent || ''));
    return btn ? getComputedStyle(btn).backgroundColor : null;
  })(),
  footerBg: getComputedStyle(document.querySelector('footer') || document.body).backgroundColor,
  footerText: getComputedStyle(document.querySelector('footer') || document.body).color
}, null, 2)
```

- [ ] **Step 5: Extract the font family + weights actually rendered**

Via the Browser tool, run:

```javascript
JSON.stringify({
  headingFont: getComputedStyle(document.querySelector('h1') || document.body).fontFamily,
  headingWeight: getComputedStyle(document.querySelector('h1') || document.body).fontWeight,
  bodyFont: getComputedStyle(document.body).fontFamily,
  bodyWeight: getComputedStyle(document.body).fontWeight,
  navFont: getComputedStyle(document.querySelector('nav a') || document.body).fontFamily
}, null, 2)
```

Cross-reference the `<head>` for the actual font source: read the page's `<link href="https://fonts.googleapis.com/...">` or `<link href="https://fonts.gstatic.com/...">` tags (use `read_page` or inspect `document.querySelectorAll('link[href*="font"]')`) to get the exact Google Fonts family name(s) and weight list — this exact family/weight list is what Task 2 downloads.

- [ ] **Step 6: Write `docs/research/design-tokens.json`**

Combine Steps 4-5's output into one file:

```json
{
  "colors": {
    "headerBg": "<value from step 4>",
    "bodyText": "<value from step 4>",
    "headingColor": "<value from step 4>",
    "linkColor": "<value from step 4>",
    "primaryButtonBg": "<value from step 4>",
    "footerBg": "<value from step 4>",
    "footerText": "<value from step 4>"
  },
  "fonts": {
    "headingFamily": "<value from step 5>",
    "headingWeight": "<value from step 5>",
    "bodyFamily": "<value from step 5>",
    "bodyWeight": "<value from step 5>",
    "googleFontsFamilies": ["<exact family names + weight lists found in <head>>"]
  }
}
```

- [ ] **Step 7: Write `docs/research/PAGE_TOPOLOGY.md`**

```markdown
# Page Topology — nhahangvian.com

## Global (every page)
- Header: logo, nav (Giới thiệu / Thực đơn / Đặt bàn / Album ảnh / Liên hệ), search box, EN link, cart icon
- Footer: 2 cơ sở info, giờ mở cửa, social links, copyright, link Bảo mật thông tin

## Trang chủ (`/`)
1. Hero (carousel, 3 slides)
2. Về chúng tôi (text)
3. Ẩm thực (4-item dish grid)
4. Không gian nhà hàng (carousel)
5. Truyền thông (text, mentions Hanoi Food Review)
6. Cảm nhận khách hàng (testimonial carousel, 8 items)

## Giới thiệu (`/gioi-thieu/`)
1. Banner "VỀ CHÚNG TÔI"
2. Philosophy text blocks
3. Brand-name explanation ("Vị An")
4. Photo gallery (click to enlarge — lightbox)

## Thực đơn (`/thuc-don/`)
1. Heading only (stub, no products on live site)

## Đặt bàn (`/dat-ban/`)
1. Booking form (time, location, adult/child count, contact info)

## Album ảnh (`/album-anh/`)
1. 8 photo groups (2 branches × 4 areas), lightbox on click

## Liên hệ (`/lien-he/`)
1. Restaurant info block
2. Contact form

## Bảo mật thông tin (`/bao-mat-thong-tin/`)
1. Static privacy policy text (6 sections)
```

(Fill in any structural detail you observe during Step 1's page visit that differs from this — this is the expected topology based on prior text-only reconnaissance; confirm/correct it against what you actually see.)

- [ ] **Step 8: Commit**

```bash
git add docs/research/PAGE_TOPOLOGY.md docs/research/asset-manifest.json docs/research/design-tokens.json
git commit -m "Extraction: page topology, asset manifest, design tokens (colors/fonts)"
```

---

## Task 2: Download and self-host fonts

**Files:**
- Create: `SmokinPanSite/wwwroot/fonts/*.woff2` (one or more files, named per family+weight, e.g. `beviet-pro-400.woff2`)
- Modify: `docs/research/design-tokens.json` (add local font paths)

**Interfaces:**
- Consumes: `docs/research/design-tokens.json`'s `fonts.googleFontsFamilies` from Task 1.
- Produces: real `.woff2` files under `SmokinPanSite/wwwroot/fonts/` — consumed by the Visual Rebuild plan's `@font-face` CSS task.

- [ ] **Step 1: Resolve the exact Google Fonts CSS2 URL**

From Task 1 Step 5's `googleFontsFamilies` list, construct the Google Fonts CSS2 API URL, e.g. for a family "Be Vietnam Pro" with weights 400/600/700:
`https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700&display=swap`
(Substitute the real family name(s)/weights found in Task 1 — do not guess a family not present in the manifest.)

- [ ] **Step 2: Fetch the CSS2 response to get the real `.woff2` URLs**

```bash
curl -s -A "Mozilla/5.0" "<the CSS2 URL from Step 1>" > docs/research/google-fonts-response.css
cat docs/research/google-fonts-response.css
```

Each `@font-face` block in the response contains a `src: url(https://fonts.gstatic.com/...woff2)` — these are the real, versioned font file URLs (the `-A "Mozilla/5.0"` user agent is required, Google serves different formats to different user agents and the default `curl` UA gets an older format).

- [ ] **Step 3: Download each `.woff2` file**

```bash
mkdir -p SmokinPanSite/wwwroot/fonts
# Repeat for each url(...) found in Step 2's output, naming by family+weight:
curl -s "<gstatic .woff2 URL>" -o "SmokinPanSite/wwwroot/fonts/<family-slug>-<weight>.woff2"
```

- [ ] **Step 4: Verify each downloaded file is a real font, not an error page**

```bash
file SmokinPanSite/wwwroot/fonts/*.woff2
```

Expected: each file reports as `Web Open Font Format` (or similar binary font format), not `ASCII text`/`HTML document` (which would indicate a failed download).

- [ ] **Step 5: Record the local paths in `docs/research/design-tokens.json`**

Add a `fonts.localFiles` array listing each downloaded file's relative path (e.g. `["SmokinPanSite/wwwroot/fonts/be-vietnam-pro-400.woff2", ...]`) and each `@font-face` `font-weight` it corresponds to.

- [ ] **Step 6: Clean up the temporary CSS response file**

```bash
rm docs/research/google-fonts-response.css
```

- [ ] **Step 7: Commit**

```bash
git add SmokinPanSite/wwwroot/fonts docs/research/design-tokens.json
git commit -m "Extraction: download and self-host real site fonts"
```

---

## Task 3: Trang chủ (Home) — screenshots, component CSS, behavior

**Files:**
- Create: `docs/design-references/home-desktop.png`, `docs/design-references/home-mobile.png`
- Create: `docs/research/components/hero-carousel.spec.md`
- Create: `docs/research/components/dish-grid.spec.md`
- Create: `docs/research/components/testimonial-carousel.spec.md`
- Modify: `docs/research/BEHAVIORS.md` (create if it doesn't exist yet)

**Interfaces:**
- Produces: 3 component spec files — consumed by the Visual Rebuild plan's Home-page task.

- [ ] **Step 1: Screenshot the homepage at both viewports**

Via the Browser tool: resize to 1440×900, navigate to `/`, take a full-page screenshot, save as `docs/design-references/home-desktop.png`. Resize to 390×844, reload, take a full-page screenshot, save as `docs/design-references/home-mobile.png`.

- [ ] **Step 2: Scroll sweep BEFORE any clicking — determine the hero and "Không gian" carousels' interaction model**

Scroll slowly through the homepage. Observe: does the hero image change on its own (auto-advancing) or only in response to clicking a dot/arrow? Does it use `IntersectionObserver`-driven fade-ins for the sections below? Note scroll-snap, sticky header behavior (does the header change appearance after scrolling past some threshold — capture `getComputedStyle` on the header at scroll position 0 and again after scrolling 200px+).

- [ ] **Step 3: Click sweep on the hero carousel**

Click the pagination dots/arrows (site sample showed elements with `tab "1 of 3"`/`"2 of 3"`/`"3 of 3"` roles). Record: does clicking change the visible slide? What's the transition (fade/slide)? Extract each slide's image URL and any overlay text via:

```javascript
JSON.stringify([...document.querySelectorAll('[role="tab"], .slide, .swiper-slide')].map(el => ({
  text: el.textContent.trim(),
  images: [...el.querySelectorAll('img')].map(img => img.src)
})), null, 2)
```

- [ ] **Step 4: Extract computed styles for the dish grid ("Ẩm thực" section)**

```javascript
(function(selector) {
  const el = document.querySelector(selector);
  if (!el) return JSON.stringify({ error: 'not found: ' + selector });
  const cs = getComputedStyle(el);
  return JSON.stringify({
    display: cs.display, gridTemplateColumns: cs.gridTemplateColumns, gap: cs.gap,
    maxWidth: cs.maxWidth, padding: cs.padding, margin: cs.margin
  }, null, 2);
})('SELECTOR_FOR_DISH_GRID_CONTAINER')
```

Replace `SELECTOR_FOR_DISH_GRID_CONTAINER` with the actual container selector you find via `read_page` on the "Ẩm thực" section. Also extract each dish card's image `src`, title, description text, and the card's `padding`/`borderRadius`/`boxShadow`.

- [ ] **Step 5: Extract the testimonial carousel's interaction model and per-slide content**

Determine (scroll first, click second) whether it's click-driven pagination or auto-rotating. Extract all 8 testimonials' text/name/role (cross-check against `docs/BUSINESS_REQUIREMENTS.md`'s existing summary — it should match). Record the carousel container's CSS (`overflow`, `scroll-snap-type` if present, transition duration/easing).

- [ ] **Step 6: Write the three component spec files**

`docs/research/components/hero-carousel.spec.md`:
```markdown
# HeroCarousel Specification

## Overview
- Target file: `SmokinPanSite/Views/Home/Index.cshtml` (hero section) + `SmokinPanSite/wwwroot/js/hero-carousel.js`
- Screenshot: `docs/design-references/home-desktop.png` (top section)
- Interaction model: <fill in from Step 2/3 — e.g. "click-driven, no autoplay" or "autoplay every Nms + click override">

## Slides
<list each slide's image URL (from asset-manifest.json / Step 3), overlay text if any>

## Computed Styles
<container: display, height, position; dots: size, color, active-state color; transition: duration/easing>

## Responsive
- Desktop: <observed>
- Mobile: <observed from mobile screenshot>
```

`docs/research/components/dish-grid.spec.md` and `docs/research/components/testimonial-carousel.spec.md`: same template shape, filled with Step 4/5's real findings (dish names/descriptions/images already exist in `docs/BUSINESS_REQUIREMENTS.md` — cross-reference, don't re-transcribe by hand if it already matches).

- [ ] **Step 7: Append findings to `docs/research/BEHAVIORS.md`**

If the file doesn't exist yet, create it with a `# Behaviors — nhahangvian.com` heading. Add a `## Trang chủ` section documenting: header scroll behavior (from Step 2), hero carousel mechanism (from Step 3), testimonial carousel mechanism (from Step 5).

- [ ] **Step 8: Commit**

```bash
git add docs/design-references/home-desktop.png docs/design-references/home-mobile.png docs/research/components/hero-carousel.spec.md docs/research/components/dish-grid.spec.md docs/research/components/testimonial-carousel.spec.md docs/research/BEHAVIORS.md
git commit -m "Extraction: Trang chu screenshots, component specs, behaviors"
```

---

## Task 4: Giới thiệu + Album ảnh — screenshots, lightbox behavior, component CSS

**Files:**
- Create: `docs/design-references/about-desktop.png`, `docs/design-references/about-mobile.png`, `docs/design-references/gallery-desktop.png`, `docs/design-references/gallery-mobile.png`
- Create: `docs/research/components/lightbox.spec.md`
- Create: `docs/research/components/gallery-grid.spec.md`
- Modify: `docs/research/BEHAVIORS.md`

**Interfaces:**
- Produces: 2 component spec files — consumed by the Visual Rebuild plan's About/Gallery-page tasks.

- [ ] **Step 1: Screenshot both pages at both viewports**

Navigate to `/gioi-thieu/`, screenshot desktop (1440×900) → `about-desktop.png`, resize to mobile (390×844), screenshot → `about-mobile.png`. Repeat for `/album-anh/` → `gallery-desktop.png`/`gallery-mobile.png`.

- [ ] **Step 2: Click one photo on each page to trigger the lightbox**

Click any photo. Record: does a modal/dialog open? What's the open transition (fade/scale)? Does it show navigation arrows (prev/next), a close button, a download link? (The earlier `read_page` sweep found `dialog` elements with `button "Previous slide"`/`"Next slide"`/`"Close gallery"`/`link "Download"` — confirm these are present and extract their computed styles: overlay background color/opacity, image max-width/max-height, close button position.)

- [ ] **Step 3: Extract computed styles for the lightbox dialog**

```javascript
(function() {
  const dialog = document.querySelector('dialog, [role="dialog"], .lightbox, .modal');
  if (!dialog) return JSON.stringify({ error: 'lightbox not found - check if it opened' });
  const cs = getComputedStyle(dialog);
  return JSON.stringify({
    position: cs.position, backgroundColor: cs.backgroundColor, zIndex: cs.zIndex,
    display: cs.display
  }, null, 2);
})()
```

Close the lightbox afterward (click the close button or press Escape) before navigating away.

- [ ] **Step 4: Extract the Album ảnh grid's 8 photo groups**

For each of the 8 groups (2 branches × 4 areas — already listed in `docs/BUSINESS_REQUIREMENTS.md`), extract the real image URL via `read_page`/DOM query, matching each to its known title/slug (e.g. "Không gian tầng 1 - 37 Quang Trung" → `37-quang-trung/tang-1`, matching the slugs already used in `SmokinPanSite/Controllers/GalleryController.cs`).

- [ ] **Step 5: Write the two component spec files**

`docs/research/components/lightbox.spec.md`:
```markdown
# Lightbox Specification

## Overview
- Target file: `SmokinPanSite/wwwroot/js/lightbox.js` (shared component, used on Giới thiệu + Album ảnh)
- Interaction model: click-driven (click thumbnail → open; click close/Escape/overlay → close)

## Behaviors
- **Open:** <transition from Step 2/3>
- **Navigation:** <prev/next arrow behavior from Step 2>
- **Close:** <close button + Escape key + overlay-click, confirm which of these the real site supports>

## Computed Styles
<overlay background/opacity, image sizing, close button position/icon — from Step 3>
```

`docs/research/components/gallery-grid.spec.md`: grid layout CSS (columns/gap/aspect-ratio per photo) + the 8 group image URLs/slugs from Step 4.

- [ ] **Step 6: Append to `docs/research/BEHAVIORS.md`**

Add `## Giới thiệu` and `## Album ảnh` sections with the lightbox mechanism findings.

- [ ] **Step 7: Commit**

```bash
git add docs/design-references/about-*.png docs/design-references/gallery-*.png docs/research/components/lightbox.spec.md docs/research/components/gallery-grid.spec.md docs/research/BEHAVIORS.md
git commit -m "Extraction: Gioi thieu + Album anh screenshots, lightbox behavior, gallery grid spec"
```

---

## Task 5: Đặt bàn, Liên hệ, Thực đơn, Bảo mật thông tin — screenshots + component CSS

**Files:**
- Create: `docs/design-references/booking-desktop.png`, `docs/design-references/booking-mobile.png`, `docs/design-references/contact-desktop.png`, `docs/design-references/contact-mobile.png`, `docs/design-references/menu-desktop.png`, `docs/design-references/menu-mobile.png`, `docs/design-references/privacy-desktop.png`, `docs/design-references/privacy-mobile.png`
- Create: `docs/research/components/booking-form.spec.md`
- Create: `docs/research/components/contact-form.spec.md`

**Interfaces:**
- Produces: 2 component spec files (form styling) — consumed by the Visual Rebuild plan's Booking/Contact-page tasks. (Thực đơn and Bảo mật thông tin are simple enough that their screenshots alone are sufficient reference — no separate spec file needed, since Plan 1 already built their exact text content.)

- [ ] **Step 1: Screenshot all 4 pages at both viewports**

Repeat the navigate → resize 1440×900 → screenshot → resize 390×844 → screenshot pattern from Task 3/4 for `/dat-ban/`, `/lien-he/`, `/thuc-don/`, `/bao-mat-thong-tin/`.

- [ ] **Step 2: Extract booking form field styling**

```javascript
(function(selector) {
  const form = document.querySelector(selector);
  if (!form) return JSON.stringify({ error: 'form not found' });
  const inputs = [...form.querySelectorAll('input, select, textarea, button, label')];
  return JSON.stringify(inputs.map(el => {
    const cs = getComputedStyle(el);
    return {
      tag: el.tagName.toLowerCase(), type: el.type || null,
      padding: cs.padding, border: cs.border, borderRadius: cs.borderRadius,
      fontSize: cs.fontSize, backgroundColor: cs.backgroundColor
    };
  }), null, 2);
})('form, .booking-form')
```

- [ ] **Step 3: Repeat Step 2's script for the contact form on `/lien-he/`**

- [ ] **Step 4: Write the two component spec files**

`docs/research/components/booking-form.spec.md` and `docs/research/components/contact-form.spec.md`, using the same template shape as Task 3's specs, filled with Step 2/3's field styling plus the submit button's colors/hover state (hover: change color via the Browser tool's hover action, capture computed style, then compare to the non-hover state).

- [ ] **Step 5: Commit**

```bash
git add docs/design-references/booking-*.png docs/design-references/contact-*.png docs/design-references/menu-*.png docs/design-references/privacy-*.png docs/research/components/booking-form.spec.md docs/research/components/contact-form.spec.md
git commit -m "Extraction: Dat ban, Lien he, Thuc don, Bao mat thong tin screenshots and form specs"
```

---

## Task 6: Download all real images

**Files:**
- Create: `SmokinPanSite/wwwroot/images/**` (real downloaded image files)
- Create: `scripts/download-assets.mjs`
- Modify: `docs/research/asset-manifest.json` (mark each entry with its downloaded local path)

**Interfaces:**
- Consumes: `docs/research/asset-manifest.json` (Task 1) plus each component spec file's image URLs (Tasks 3-5).
- Produces: real files under `SmokinPanSite/wwwroot/images/` — consumed by every task in the Visual Rebuild plan.

- [ ] **Step 1: Consolidate every image URL found across Tasks 1, 3, 4, 5 into one list**

Update `docs/research/asset-manifest.json`'s `images` array so every entry has a `localPath` field mapping to where it should live, following this convention (matching the routes/slugs already used in the app's controllers):
- Home hero slides → `SmokinPanSite/wwwroot/images/home/hero-1.jpg`, `hero-2.jpg`, `hero-3.jpg`
- Dish photos → `SmokinPanSite/wwwroot/images/dishes/ga-nuong-thao-moc.jpg`, `ca-qua-nuong-rieng-me.jpg`, `nem-ran.jpg`, `goi-cuon-tom.jpg` (matching the exact paths already referenced in `SmokinPanSite/Views/Home/Index.cshtml`)
- Gallery photos → `SmokinPanSite/wwwroot/images/gallery/<branch-slug>/<area-slug>.jpg` (matching the exact paths already referenced in `SmokinPanSite/Views/Gallery/Index.cshtml`)
- About page photos → `SmokinPanSite/wwwroot/images/about/*.jpg`
- Logo/favicon → `SmokinPanSite/wwwroot/images/logo.<ext>`, `SmokinPanSite/wwwroot/favicon.ico` (overwrite the existing scaffold favicon)

- [ ] **Step 2: Write the batch download script**

`scripts/download-assets.mjs`:

```javascript
import { readFileSync, mkdirSync, existsSync } from 'node:fs';
import { dirname } from 'node:path';

const manifest = JSON.parse(readFileSync('docs/research/asset-manifest.json', 'utf8'));
const entries = manifest.images.filter(img => img.localPath);

async function downloadOne(url, localPath) {
  const res = await fetch(url);
  if (!res.ok) {
    console.error(`FAILED (${res.status}): ${url} -> ${localPath}`);
    return false;
  }
  const buffer = Buffer.from(await res.arrayBuffer());
  const dir = dirname(localPath);
  if (!existsSync(dir)) mkdirSync(dir, { recursive: true });
  await import('node:fs/promises').then(fs => fs.writeFile(localPath, buffer));
  console.log(`OK: ${url} -> ${localPath}`);
  return true;
}

async function downloadBatch(items, concurrency = 4) {
  const results = [];
  for (let i = 0; i < items.length; i += concurrency) {
    const batch = items.slice(i, i + concurrency);
    const batchResults = await Promise.all(
      batch.map(item => downloadOne(item.src, item.localPath))
    );
    results.push(...batchResults);
  }
  return results;
}

const results = await downloadBatch(entries);
const failCount = results.filter(r => !r).length;
console.log(`\nDone: ${results.length - failCount}/${results.length} succeeded.`);
if (failCount > 0) process.exit(1);
```

- [ ] **Step 2: Run the download script**

```bash
node scripts/download-assets.mjs
```

Expected: `Done: N/N succeeded.` — if any fail, investigate the specific URL (site may hotlink-protect; if so, download that one manually via the Browser tool's screenshot-crop or right-click-save approach instead) before proceeding.

- [ ] **Step 3: Verify no broken/empty files**

```bash
find SmokinPanSite/wwwroot/images -type f -size 0
```

Expected: no output (empty result = no zero-byte files).

- [ ] **Step 4: Commit**

```bash
git add SmokinPanSite/wwwroot/images scripts/download-assets.mjs docs/research/asset-manifest.json SmokinPanSite/wwwroot/favicon.ico
git commit -m "Extraction: download all real site images and favicon"
```

---

## Task 7: Responsive breakpoint sweep + finalize BEHAVIORS.md + update docs/PLAN.md

**Files:**
- Modify: `docs/research/BEHAVIORS.md`
- Modify: `docs/PLAN.md`

- [ ] **Step 1: Test each of the 7 pages at 3 widths**

Via the Browser tool's `resize_window`: 1440px (desktop), 768px (tablet), 390px (mobile). For each page, note which sections change layout (e.g. dish grid 4-col → 2-col → 1-col) and the approximate pixel width where the change occurs. You don't need new screenshots for tablet — Tasks 3-5 already captured desktop/mobile; this step is specifically about identifying the breakpoint values.

- [ ] **Step 2: Write the "Responsive Breakpoints" section in `docs/research/BEHAVIORS.md`**

```markdown
## Responsive Breakpoints (site-wide)

- Header nav: collapses to hamburger menu at <observed>px
- Dish grid: 4-col → 2-col at <observed>px, → 1-col at <observed>px
- Gallery grid: <observed>
- Testimonial carousel: <observed columns per breakpoint>
```

- [ ] **Step 3: Update `docs/PLAN.md`**

Mark every remaining `⬜` item under "Giai đoạn 1 — Khảo sát site gốc" as `✅` (screenshots, font extraction, color extraction, favicon/meta, behavior sweep, asset list, BEHAVIORS.md — all now done by Tasks 1-7). Leave Giai đoạn 4 and 5 as `⬜` — those belong to the Visual Rebuild plan.

- [ ] **Step 4: Commit**

```bash
git add docs/research/BEHAVIORS.md docs/PLAN.md
git commit -m "Extraction: responsive breakpoint sweep, mark Giai doan 1 complete in PLAN.md"
```

---

## Self-Review Notes

- **Spec coverage:** every bullet in the design doc's "Giai đoạn Khảo sát" section (screenshots, `PAGE_TOPOLOGY.md`, `BEHAVIORS.md`, `components/*.spec.md`, fonts, images, color palette) maps to a task above.
- **Placeholder scan:** no `TBD`/`TODO` remain. Values like `<observed>` or `<fill in from Step X>` inside file-content templates are not planning placeholders — they're fields the executor fills with real data discovered while running that exact step (the same pattern used successfully in the Foundation & Backend plan's data-gathering steps), not gaps in the plan's own instructions.
- **Type/interface consistency:** image `localPath` conventions in Task 6 match the exact paths already hardcoded in `HomeController.cs`/`GalleryController.cs` from Plan 1, so downloaded files will immediately appear correctly once the Visual Rebuild plan removes the `bg-gray-200` placeholder fallback — no renaming needed later.

## Execution Note

This plan is intentionally scoped for **Inline Execution (executing-plans)**, not subagent-driven-development: every task depends on a live, single Browser-tool session (only one page/tab meaningfully open at a time), findings from earlier steps within a task feed directly into later steps (e.g., you can't write a component spec before you've seen the live behavior), and the user has an existing resource/stability concern with the Browser tool that favors one continuous, carefully-managed session over multiple parallel subagent dispatches each potentially opening their own tab.
