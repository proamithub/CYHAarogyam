# CYHAarogyam — Ayurveda & Panchakarma Platform

ASP.NET Core (`.NET 11`) + SQL Server (**100% Stored Procedures**, Repository Pattern, Unit of Work) multi-project architecture designed for Web, REST API, and future Mobile App with zero duplicated business logic.

## Folder Structure

- `docs/` — Architecture & implementation plan ([project-plan.md](docs/project-plan.md)), Admin Panel plan ([admin-plan.md](docs/admin-plan.md)), and Mobile REST API spec ([mobile-api-guide.md](docs/mobile-api-guide.md)).
- `database/` — SQL Server tables (`01_Tables/`), `usp_*` stored procedures (`02_StoredProcedures/`), and seed data (`03_SeedData/`).
- `src/CYHAarogyam.Core/` — Shared domain entities, DTOs, `ApiResponse<T>`, `PagedResult<T>`, and contracts.
- `src/CYHAarogyam.Data/` — SQL Server data access via `CommandType.StoredProcedure` only + `UnitOfWork`.
- `src/CYHAarogyam.Services/` — Single shared business logic layer consumed by both Web and API.
- `src/CYHAarogyam.API/` — Versioned REST API (`/api/v1/*`) + OpenAPI (`/openapi/v1.json`) for Mobile App.
- `src/CYHAarogyam.Web/` — ASP.NET Core MVC customer website + authenticated **Admin Panel** (`/Admin`, Login/Register, Dashboard, and full CRUD for all modules).

## Admin Panel Quick Start

1. Open `/Admin` (automatically redirects to `/Admin/Auth/Login`).
2. On first run, click **Register** (`/Admin/Auth/Register`) to create the initial **SuperAdmin** account.
3. Subsequent staff registrations use `AdminAuth:InviteCode` in `appsettings.json` (default: `CYH-ADMIN-2026`).

## Quick Start

1. **Deploy SQL Server Database (Tables, Stored Procedures, Seed Data):**
   See [database/README.md](database/README.md) (`-f 65001` for UTF-8 Devanagari & `₹` support).
2. **Run the Web Application:**
   ```powershell
   dotnet run --project src/CYHAarogyam.Web
   ```
3. **Run the Mobile REST API:**
   ```powershell
   dotnet run --project src/CYHAarogyam.API
   ```
