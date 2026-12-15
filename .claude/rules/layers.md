# Layers

- Dependencies flow one way: Web-API → Servicies → Repositories → Entities. A controller never uses `ShopContext` or a repository directly; it calls a service.
- Every service and repository has an interface (`IXxxServicies`, `IXxxRepository`) and gets its dependencies through the constructor. Register each pair with `builder.Services.AddTransient<I…, …>()` in `Web-API/Program.cs`.
- Business logic (calculations, checks across tables) goes in the service. Repositories only read and write data.
- Keep the existing spellings `Servicies`, `CateroriesRepository` and `Quuantity`. They match existing code and database columns.
- Database calls are async: `await` every `Task`. Never call `.Result` or `.Wait()`.
