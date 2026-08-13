# ContactForm Specification (Liên hệ page)

## Important finding: the live site has no contact form
Live-checked `/lien-he/` on 2026-08-13 (both viewport scroll passes, full page). The real page only has: a restaurant info block (2 branches, hotline, email, website — matches `docs/BUSINESS_REQUIREMENTS.md`) and a Google Maps embed. There is **no form** on the real page at all — `document.querySelectorAll('form')` on this route returns only the header search box.

This does not change scope: `CLAUDE.md`'s locked scope and `docs/BUSINESS_REQUIREMENTS.md`'s "Trang Liên hệ" section already commit to building a real contact form that saves to `ContactMessage` (an intentional addition beyond the pixel-clone, decided during the 2026-08-12 brainstorm — same category as the Admin area, which also doesn't exist on the original site). No form styling can be extracted from the live page for this specific form, though.

## Styling recommendation
Reuse the exact field/button styling already extracted from the real **Đặt bàn** form (`docs/research/components/booking-form.spec.md`), since both are WPCF7-style forms elsewhere on the site and share the same visual language (input: `padding: 8px 16px`, `border: 0.8px solid rgb(206,212,218)`, `border-radius: 6px`, `font-size: 19.2px`; submit button: `btn-submit.png`-style background, `color: rgb(228,204,172)`, `padding: 15px 40px 15px 30px`, `border-radius: 6px`, `font-size: 32px` — rebuilt as a real CSS button per that spec's licensing note, not the site's PNG).

## Fields (per `docs/BUSINESS_REQUIREMENTS.md`)
- Họ tên (fullname, required)
- SĐT (phone, required)
- Email (required)
- Nội dung tin nhắn (message, required)
