# CYHAarogyam SQL Server Database Scripts

All data access uses **Stored Procedures only** (`usp_*`) — zero inline SQL in C# code.

## Execution Order

Run in SQL Server / SSMS or `sqlcmd` (`-f 65001` for UTF-8 Devanagari & `₹` support):

1. `01_Tables/001_CreateTables.sql`
2. `01_Tables/002_AdminTables.sql`
3. `02_StoredProcedures/001_HomeAndCommon_SPs.sql`
4. `02_StoredProcedures/002_TherapyAndTreatment_SPs.sql`
5. `02_StoredProcedures/003_ContentAndConsultation_SPs.sql`
6. `02_StoredProcedures/004_AdminAuthAndDashboard_SPs.sql`
7. `02_StoredProcedures/005_AdminCatalogCrud_SPs.sql`
8. `03_SeedData/001_SeedInitialData.sql`

Example command (LocalDB):
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -i database/01_Tables/002_AdminTables.sql
```
