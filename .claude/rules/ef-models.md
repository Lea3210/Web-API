---
paths:
  - "Repositories/Models/**"
  - "**/efpt.config.json"
---

# EF Core models

- Files in `Repositories/Models/` (except `LoginUser.cs`) are generated database-first by EF Core Power Tools. Change the database and re-scaffold; don't hand-edit generated classes.
- After re-scaffolding, check that `ShopContext.OnConfiguring` still uses `Name=ConnectionStrings:ShopContext` and that no connection string was written into code. `IncludeConnectionString` must stay `false` in `efpt.config.json`.
- The connection string lives only in `Web-API/appsettings.json` under `ConnectionStrings:ShopContext`.
- String columns are `nchar` (fixed length), so values read from the database end with spaces. `Web-API/Mapper.cs` trims every string with a `ValueTransformers` entry, so DTOs are clean; code that reads entities directly must use `TrimEnd()`.
