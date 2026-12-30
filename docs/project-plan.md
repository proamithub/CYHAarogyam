# CYHAarogyam — Complete Project Architecture & Step-by-Step Plan

## 1. Reference Platform Analysis (`https://aarogyamshriayurveda.com/`)

Reference website ke inspection ke basis par yeh **Aarogyam Shri Ayurveda and Research Centre (Varanasi)** ka patient-first Ayurvedic clinic & Panchakarma platform hai. Iske core goals aur modules:

| Module / Page | Reference Site Content & Scope | New Project (`CYHAarogyam`) Improvements |
|---|---|---|
| **Home Page (`/`)** | 12 sections: Sticky Navbar, Hero (`स्वस्थस्य स्वास्थ्य रक्षणम्` + Meditation/Elements visual), Dark Stats Strip, Top 8 Treatments, Daily Panchakarma Carousel, 6-point "Aarogyam Shri Difference", Google Reviews Carousel, Latest Hindi Insights, 4-Step Treatment Process, 28 FAQs Accordion, Bottom CTA Banner, Footer + Floating `Book Free Consultation` / `Call Us` bar | Pure **DB + Stored Procedure driven** dynamic sections, broken blog images fix, unified experience/address/contact data via `SiteSettings` table, aur ultra-smooth responsive UX |
| **Therapies (`/therapies`)** | 24 therapies across 5 categories (`Panchakarma`, `Pain & Joint`, `Head, Eye & ENT`, `External Ayurveda`, `Consultation`), ₹400–₹4,000 pricing, detail pages with duration, suitability, precautions, FAQs | Category pills + live search (AJAX/API), clean detail pages (`/therapies/{slug}`), instant "Book This Therapy" modal pre-fill |
| **Treatments (`/treatments`)** | 24 treatment programs across 8 categories (Piles/Fissure/Fistula Kshar Sutra, Fatty Liver, Jaundice, Acidity, IBS, Arthritis, Diabetes, Thyroid, PCOD, Skin/Hair, Kidney Stone, Asthma), detail pages | Unified **Treatments & Conditions** browsing (fixing `/diseases` 404 link on reference site) + structured care plan & diet view |
| **Consultation (`/consultation` + Modal)** | Auto-open & CTA-triggered Free Consultation popup (`Full Name`, `Contact Number`, `Call Us`), jabki `/consultation` link 404 deta hai | Working dedicated `/consultation` page **plus** floating modal everywhere, direct DB save via SP (`usp_Consultation_Create`), aur API endpoint for Mobile App |
| **Our Doctors (`/doctor`)** | Filterable UI shell (0 doctors currently listed on live site) | Complete DB-driven Doctor profiles (BAMS/MD qualifications, experience, city, specialization, consultation timings) |
| **Blog (`/blog`)** | 104 bilingual (Hindi + English) articles across 3 topics, Editor's Pick, Table of Contents on detail page | Clean bilingual blog reader (`Noto Sans Devanagari` + crisp typography), TOC, related treatments, zero broken thumbnails |
| **Testimonials (`/testimonials`)** | Empty page on live site (reviews sirf homepage par hardcoded/embedded hain) | Single source of truth: DB-driven patient reviews & Google ratings displayed on both Homepage & `/testimonials` |
| **Shop (`/shop`)** | Empty shop shell on live site | Clean DB-driven Ayurvedic Product Catalog + detail view (Cart/Order/Inquiry-ready schema) |
| **Global Search** | Search bar for products, doctors, therapies, treatments, blogs | Single Stored Procedure (`usp_Global_Search`) powering both Web instant search & Mobile API `/api/v1/search` |

---

## 2. Clean Shared Architecture (Web + API + Future Mobile App — Zero Code Duplication)

- **Zero Inline SQL:** Sirf **SQL Server Stored Procedures** (`CommandType.StoredProcedure` with `Dapper` / `Microsoft.Data.SqlClient`).
- **Repository Pattern + Unit of Work (`IUnitOfWork`):** Har module ka clean repository aur single transaction coordinator.
- **No Mixed / Repeated Code:** Web (`MVC`) aur Mobile (`Web API`) dono **same Service Layer, same Repositories, same Stored Procedures** use karenge.

```mermaid
flowchart TD
    Web["CYHAarogyam.Web (ASP.NET Core MVC UI)"] --> Services["CYHAarogyam.Services (Shared Business Logic)"]
    Mobile["Future Mobile App (Flutter / React Native / MAUI)"] --> API["CYHAarogyam.API (REST JSON + JWT + Swagger)"]
    API --> Services
    Services --> UoW["CYHAarogyam.Data (UnitOfWork + SP Repositories)"]
    UoW --> Core["CYHAarogyam.Core (Entities, DTOs, Interfaces)"]
    Web --> Core
    API --> Core
    UoW --> SQL[("SQL Server — Stored Procedures Only")]
```

---

## 3. Solution Folder Structure

```text
CYHAarogyam/
├── CYHAarogyam.sln
├── docs/
│   └── project-plan.md
├── database/
│   ├── 01_Tables/
│   ├── 02_StoredProcedures/
│   └── 03_SeedData/
└── src/
    ├── CYHAarogyam.Core/
    ├── CYHAarogyam.Data/
    ├── CYHAarogyam.Services/
    ├── CYHAarogyam.API/
    └── CYHAarogyam.Web/
```

---

## 4. UI / UX & Visual "Good Feel" Design System

- **Primary Healing Teal:** `#2F6D6F` / `#3F7A7C` (CTAs, active tabs, headline highlights)
- **Deep Pine Slate:** `#132A2E` / `#162930` (Stats strip, Difference highlight card, CTA banner, Footer)
- **Soft Mint-Sage Canvas:** `#EEF7F3` -> `#FFFFFF` radial hero gradient aur `#F8FAFC` card surfaces
- **Warm Parchment Accent:** `#F6F3DC` (Consultation modal info panel, editorial callouts)
- **Action Green:** `#00A859` (Call Us / WhatsApp actions)
- **Typography:** `Plus Jakarta Sans` / `Inter` + `Noto Sans Devanagari`

---

## 5. SQL Server & Stored Procedure Plan (Zero Inline SQL)

- **Tables:** `Categories`, `Therapies`, `Treatments`, `Doctors`, `BlogPosts`, `Testimonials`, `Products`, `Faqs`, `ConsultationRequests`, `SiteSettings`
- **Stored Procedures (`usp_*`):**
  - `usp_System_HealthCheck`
  - `usp_Home_GetDashboardData`
  - `usp_Category_GetByModule`
  - `usp_Faq_GetByModule`
  - `usp_SiteSetting_GetAll`
  - `usp_Global_Search`
  - `usp_Therapy_GetList`, `usp_Therapy_GetBySlug`
  - `usp_Treatment_GetList`, `usp_Treatment_GetBySlug`
  - `usp_Doctor_GetList`, `usp_Doctor_GetBySlug`
  - `usp_Blog_GetList`, `usp_Blog_GetBySlug`
  - `usp_Testimonial_GetList`
  - `usp_Product_GetList`, `usp_Product_GetBySlug`
  - `usp_Consultation_Create`, `usp_Consultation_GetRecent`

---

## 6. Step-by-Step Execution Roadmap

1. **Step 1 — Solution & Folder Creation:** `.sln`, 5 projects (`Core`, `Data`, `Services`, `API`, `Web`), DI, `BaseRepository`, `UnitOfWork`.
2. **Step 2 — SQL Server Database & Stored Procedures:** Tables, `usp_*` Stored Procedures, aur reference website ka Ayurveda seed data.
3. **Step 3 — Repositories, Unit of Work & Shared Services:** Saare repositories aur shared business services implement karna.
4. **Step 4 — Master Layout, Design System & Home Page:** `_Layout.cshtml`, Navigation, Consultation Modal, Footer, aur 12-section Home Page.
5. **Step 5 — Core Clinical Modules:** `/therapies`, `/treatments` (plus detail pages), `/consultation`, aur Live Global Search.
6. **Step 6 — Editorial & Catalog Modules:** `/doctors`, `/blog`, `/testimonials`, aur `/shop`.
7. **Step 7 — REST API (`CYHAarogyam.API`) for Mobile App:** Saare `/api/v1/*` endpoints aur integration docs.
8. **Step 8 — Optional Admin Panel & Final Polish:** Leads/content management aur full verification.
