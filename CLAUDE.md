# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

.NET 10 solution (`Web-API.slnx`). No lint configuration.

```bash
dotnet build Web-API.slnx                 # build all projects
dotnet run --project Web-API              # run the API (http://localhost:5295, https://localhost:7072)
dotnet test Tests                         # run all tests
dotnet test Tests --filter "FullyQualifiedName~UserServiceTests"   # one test class
dotnet test Tests --filter "FullyQualifiedName~UserServiceTests.AddUser_StrongPassword_SavesUser"   # one test
```

`Tests/` (xUnit):
- `Tests/Services` and `Tests/Controllers` mock the layer below with Moq. Controller tests use the real AutoMapper profile (`TestMapper.Create()`).
- `Tests/Repositories` runs the real repositories against EF Core InMemory via `TestShopContext.Create()` (a new empty database per call). InMemory doesn't enforce foreign keys, and `Include` of the required `Product.Category` drops products whose category doesn't exist, so seed categories first.
- `Tests/Integration` (`[Trait("Category", "Integration")]`) creates a temporary `8917_shop_test_<guid>` database on `srv2\pupils` with `EnsureCreated`, fills it from `DemoData`, and deletes it at the end; `8917_shop` is never touched. It needs the SQL Server to be reachable. Skip it with `dotnet test Tests --filter "Category!=Integration"`. Values read from SQL Server `nchar` columns are padded with spaces, so compare with `TrimEnd()`.

In Development, Swagger UI is served at `/swagger` (backed by `/openapi/v1.json`). `Web-API/Web-API.http` holds sample requests.

The database is SQL Server, using the connection string `ConnectionStrings:ShopContext` in `Web-API/appsettings.json` (server `srv2\pupils`, Windows integrated auth). The app only runs where that server is reachable.

## Logging

NLog (`Web-API/nlog.config`, copied to the output folder) replaces the default providers in `Program.cs`. Info and above go to `bin/Debug/net10.0/logs/logger-<date>.json`; Error and above are also emailed (the `email` target needs a `to` address). Services log business events through `ILogger<T>` — never log passwords. `GlobalExceptionHandler` logs every unhandled exception as Error and returns a 500 without details. In tests, pass `NullLogger<T>.Instance`.

## Reading the database (MCP)

The `shop-db` MCP server (`.mcp.json`) runs Data API Builder (local dotnet tool, `dotnet-tools.json`; run `dotnet tool restore` first) over stdio with `dab-config.json`. It is **read-only**: only `describe_entities`, `read_records` and `aggregate_records` are enabled, and the `Users.password` column is excluded. Entities: `Category`, `Product`, `Order`, `OrderItem`, `User`, using the database column names (e.g. `Product_id`, `category_id`, `quuantity`). After a schema change, update the entity `fields` in `dab-config.json` (`dotnet dab update ...`) and run `dotnet dab validate`.

## Architecture

Layered shop API. Dependencies flow one way: **Web-API → Servicies → Repositories → Entities**; `DTOs` is referenced only by Web-API.

- **Web-API/**: ASP.NET Core controllers (`api/[controller]`), DI registration in `Program.cs`, the AutoMapper profile in `Mapper.cs`, and a small static frontend in `wwwroot/` (`Home.html`/`Update.html` plus JS that calls `api/Users`). The default launch profile opens `home.html`.
- **Servicies/** (spelling is intentional, keep it): thin services wrapping repositories, one `IXxxServicies`/`XxxServicies` pair per area, with dependencies injected through the constructor. `UserService` also does password-strength scoring with `zxcvbn-core` (used by `PasswordController`).
- **Repositories/**: EF Core data access over `ShopContext`. `Models/` is **scaffolded database-first by EF Core Power Tools** (`efpt.config.json`, fluent API only, `IncludeConnectionString: false`). After re-scaffolding, make sure `ShopContext.OnConfiguring` still reads `Name=ConnectionStrings:ShopContext` and does not hardcode a connection string. `Repositories/Models/LoginUser.cs` is hand-written and declares namespace `Entities`, not `Repositories.Models`.
- **DTOs/**: C# `record` DTOs (e.g. `ProductDTO`), mapped from EF models with AutoMapper (`CreateMap<…>()` in `Web-API/Mapper.cs`). Controllers return DTOs, never the `User` entity: `UserDTO` exists so passwords are never sent back. Paged lists return `PagedResultDTO<T>(Items, TotalCount)`. Its `Program.cs` is a leftover console stub.
- **Entities/**: currently an empty project.

When adding a feature area, follow the existing pattern: repository interface + implementation, service interface + implementation, a `builder.Services.AddTransient<I…, …>()` line for each in `Web-API/Program.cs`, and an AutoMapper map if a DTO is returned.

Some names are misspelled (`ICateroriesRepository`/`CateroriesRepository`, `OrderItem.Quuantity`). They match the existing code and database columns, so don't "fix" them in isolation.

`ProductsRepository.GetProducts` does paging (`position` is a 1-based page index, `skip` is the page size), filtering by description/category IDs/price range, and returns `(Items, TotalCount)`.
