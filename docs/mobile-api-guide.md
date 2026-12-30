# CYHAarogyam Mobile & Integration REST API (`/api/v1`)

All endpoints share the exact same `CYHAarogyam.Services` business logic, `UnitOfWork`, and SQL Server Stored Procedures used by `CYHAarogyam.Web` — zero duplicated queries or business rules.

## Standard Response Envelope (`ApiResponse<T>`)
```json
{
  "success": true,
  "message": "Success",
  "data": { },
  "errors": null
}
```

## Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| `GET` | `/api/v1/health` | Service readiness check |
| `GET` | `/api/v1/health/db` | Live SQL Stored Procedure (`usp_System_HealthCheck`) verification |
| `GET` | `/api/v1/home` | Full mobile home screen payload (Settings, Top Treatments, Daily Therapies, Reviews, Blogs, FAQs) |
| `GET` | `/api/v1/home/settings` | Clinic hours, address, phone, WhatsApp, and social links |
| `GET` | `/api/v1/therapies` | Paginated therapies (`?category=&search=&page=1&pageSize=24`) |
| `GET` | `/api/v1/therapies/categories` | Therapy category list |
| `GET` | `/api/v1/therapies/{slug}` | Therapy details + related therapies + FAQs |
| `GET` | `/api/v1/treatments` | Paginated clinical treatment programs (`?category=&search=&page=1&pageSize=24`) |
| `GET` | `/api/v1/treatments/categories` | Treatment category list |
| `GET` | `/api/v1/treatments/{slug}` | Treatment details + related programs + FAQs |
| `GET` | `/api/v1/doctors` | Paginated doctors (`?search=&city=&page=1&pageSize=12`) |
| `GET` | `/api/v1/doctors/{slug}` | Single doctor profile |
| `GET` | `/api/v1/blogs` | Paginated bilingual blogs (`?category=&lang=hi|en&search=&page=1&pageSize=12`) |
| `GET` | `/api/v1/blogs/categories` | Blog categories |
| `GET` | `/api/v1/blogs/{slug}` | Article detail + related articles |
| `GET` | `/api/v1/testimonials` | Paginated patient reviews |
| `GET` | `/api/v1/shop` | Paginated Ayurvedic formulations (`?category=&search=&page=1&pageSize=12`) |
| `GET` | `/api/v1/shop/categories` | Shop categories |
| `GET` | `/api/v1/shop/{slug}` | Product detail with ingredients & dosage |
| `POST` | `/api/v1/consultations` | Book appointment (`FullName`, `PhoneNumber`, `PreferredMode`, `HealthConcern`, etc.) -> returns `201` with `BookingCode` |
| `GET` | `/api/v1/consultations/recent` | Recent consultation bookings (admin/clinic feed) |
| `GET` | `/api/v1/search?q=...&limit=5` | Unified search across Therapies, Treatments, Doctors, Blogs, and Products |
