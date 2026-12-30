# CYHAarogyam — Authentic Ayurvedic UI/UX & Resilience Upgrade Plan

1. **SQL & Backend Polish:**
   - Update `usp_Doctor_GetList` to match `Slug` as well (fixes Global Search -> Doctor navigation).
   - Add dedicated `/doctors/{slug}` profile page + dynamic City filter from DB.
   - Render `Model.Faqs` on `Therapies/Details` and `Treatments/Details`.
   - Add isolated **Sample Fallback Mode** (1–2 sample items per module when SQL Server is offline/unattached, zero changes needed when real SQL DB is attached) + clean "No data found" empty states on all pages.
   - Add **Sample / Demo Admin Login** (`demo@aarogyamshriayurveda.com` / `Demo@123` + 1-click Demo Login button controlled by `AdminAuth:EnableDemoBypass` in `appsettings.Development.json`) so the Admin Panel works even without a database attached.

2. **Authentic Ayurvedic Design System:**
   - Warm Sandalwood Cream (`#FBF8F1`), Tulsi Deep Forest (`#1B4332`), Healing Herb Teal (`#2F6D6F`), Saffron Gold (`#C68B2C`), Terracotta (`#B55D3D`).
   - Heritage Serif headings (`Cormorant Garamond` / `Fraunces`) + `Plus Jakarta Sans` + `Noto Sans Devanagari`.
   - Translucent Lotus/Mandala watermarks, scroll-aware Floating Bar (zero Stats Strip overlap), Back-to-Top Leaf button.

3. **Modern Interactive Public UX:**
   - Interactive **Know Your Dosha (Prakriti)** 4-step self-check on Home + `/prakriti-check`.
   - Blog Reading Progress Bar, `A- / A+` font size toggle, WhatsApp/Copy link share.
   - Shop Multi-Item WhatsApp / Clinic Inquiry Tray + savings `%` badges.
   - Global Search outside-click & Escape close + smooth FAQ toggle preserving exact count.

4. **Admin Ayurvedic UX Upgrade:**
   - Matching Sandalwood + Deep Tulsi Forest theme on Login, Register & Dashboard.
   - Dashboard Leads & Channel SVG/CSS breakdown bars.
   - 4-Tab Grouped Site Settings (`Brand & Hero`, `Contact & Hours`, `Trust Stats`, `Social Links`).
   - Blog Quick-Format Toolbar (`+ TOC Heading`, `Bullet List`, `Highlight Tip`, `Paragraph`).
