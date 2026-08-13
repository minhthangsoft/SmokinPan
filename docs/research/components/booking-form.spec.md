# BookingForm Specification (Đặt bàn page)

## Overview
- Target file: `SmokinPanSite/Views/Booking/Index.cshtml`
- Real site: WordPress Contact Form 7 (`.wpcf7-form`), field names: `bookingtime`, `diadiem`, `quantity`, `quantity_child`, `fullname`, `phone`, `message`

## Fields
| Field | Type | Placeholder/Options | Notes |
|---|---|---|---|
| `bookingtime` | text | "Giờ đặt bàn" | plain text input, likely a datetime picker widget on focus (not verified — no JS picker library detected in this pass) |
| `diadiem` | select | "Cơ sở 1: 145 Hoàng Cầu, Q. Đống Đa, Hà Nội" / "Cơ sở 2: 37 Quang Trung, Q. Hoàn Kiếm, Hà Nội" | 2 branch options |
| `quantity` | number | — | adult count |
| `quantity_child` | number | — | child count |
| `fullname` | text | — | |
| `phone` | tel/text | — | |
| `message` | textarea | "Lưu ý", rows=3 | optional notes |

## Computed Styles
- Input/select common: `padding: 8px 16px`, `border: 0.8px solid rgb(206,212,218)`, `border-radius: 6px`, `font-size: 19.2px`, `background-color: white`
- `bookingtime` width ≈ 306px, `diadiem` width ≈ 526px, `quantity` width ≈ 196px (form uses a mixed-width row layout, not full equal-width grid)
- **Submit button** (`value="Xác nhận đặt bàn"`): NOT a solid-color button — `background-color: transparent`, styled entirely via `background-image: url(btn-submit.png)` (a themed button-shaped PNG graphic), `color: rgb(228,204,172)` (cream/tan text), `font-size: 32px`, `padding: 15px 40px 15px 30px`, `border-radius: 6px`, no border. **This is also the same button graphic used site-wide for form submits (booking + contact) — matches the `btn-submit.png` background-image entry already recorded in `docs/research/asset-manifest.json`.**

## Rebuild notes
- Since `btn-submit.png` can't be redistributed without checking its license (same caution as the font decision — verify before reusing verbatim), the rebuild should recreate this as a real CSS button (solid background, matching color/radius/padding) rather than relying on the site's PNG asset, unless that PNG is confirmed license-clear to reuse.
