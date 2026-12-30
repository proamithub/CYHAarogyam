# CYHAarogyam — Complete Admin Panel Plan

Is Admin Panel se aap **poori website aur Mobile REST API ka har ek content, booking lead, setting aur page** ek hi jagah se manage kar sakenge — bina kisi code change ya inline SQL ke.

---

## 1. Architecture & Code Discipline (Simple & Zero Duplication)

- **Area Structure:** `CYHAarogyam.Web/Areas/Admin/`
- **Zero Inline SQL:** Har Auth, Dashboard aur CRUD operation `dbo.usp_Admin_*` Stored Procedures se chalega.
- **Repository & Unit of Work:** `IAdminRepository` (`AdminRepository.cs`) via `IUnitOfWork.Admin`.
- **Shared Services:** `IAdminAuthService` aur `IAdminService` (`CYHAarogyam.Services`).
- **Security:** Cookie Authentication (`AdminCookie`) + PBKDF2 Password Hash + `/Admin/Leads` protected behind login.

---

## 2. Login, Register & Security (`/Admin/Auth/...`)

1. **Admin Login (`/Admin/Auth/Login`)** — Email, Password, Remember Me, last login tracking.
2. **Admin Register (`/Admin/Auth/Register`)** — First user automatically active `SuperAdmin`; subsequent staff registrations require Invite Code (`AdminAuth:InviteCode`).
3. **Change Password & Sign Out** — Topbar profile menu se access.

---

## 3. Admin Dashboard (`/Admin`)

- Single SP `usp_Admin_GetDashboardSummary` returning live KPIs (Pending/Total Leads, Web vs MobileApp, In-Person vs Online, Therapies, Treatments, Doctors, Hindi/English Blogs, Testimonials, Products, FAQs) + recent bookings with 1-click status update + quick-create shortcuts.

---

## 4. Full Management Modules

- `/Admin/Leads` — Consultation requests filter, status update (`Pending`, `Confirmed`, `Completed`, `Cancelled`), staff notes, delete.
- `/Admin/Categories` — Shared categories across `Therapy`, `Treatment`, `Blog`, `Product`.
- `/Admin/Therapies` — Full CRUD + Image upload/SVG picker + `IsFeaturedDaily`.
- `/Admin/Treatments` — Full CRUD + Image upload/SVG picker + `IsFeaturedTop`.
- `/Admin/Doctors` — Full CRUD + Photo upload/SVG picker + `IsFeatured`.
- `/Admin/Blogs` — Full CRUD + Hindi/English (`hi`/`en`) + `IsEditorsPick` + `IsFeaturedHome`.
- `/Admin/Testimonials` — Full CRUD + `1–5` star ratings + `IsFeaturedHome`.
- `/Admin/Products` — Full CRUD + Price/MRP + `InStock` toggle.
- `/Admin/Faqs` — Full CRUD across `Home`, `Therapy`, `Treatment`.
- `/Admin/Settings` — SiteSettings & Home Hero/Contact/Stats/Social links editor.
- `/Admin/Users` — Registered admin/staff list, role & active toggles.
