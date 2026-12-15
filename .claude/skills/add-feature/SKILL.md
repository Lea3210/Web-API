---
name: add-feature
description: Add a new feature area (a new table or endpoint group) to the shop API, going through every layer - repository, service, DI registration, DTO, AutoMapper map and controller. Use when asked to add a new entity, resource or endpoint.
---

# Add a feature area

Follow the existing pattern; use the Categories or Order code as the example.

1. **Model**: if a new table is needed, it must exist in the database first. Re-scaffold `Repositories/Models/` with EF Core Power Tools (add the table to `Repositories/efpt.config.json`). Don't write the entity class by hand.
2. **Repository**: in `Repositories/`, add `IXxxRepository` and `XxxRepository`. Take `ShopContext` in the constructor. Async methods only; use `Include(...)` for navigation properties the DTO needs.
3. **Service**: in `Servicies/`, add `IXxxServicies` and `XxxServicies`. Take the repository interface in the constructor and assign it to a field. Put calculations and validation that need data here.
4. **DI**: in `Web-API/Program.cs`, add `AddTransient` lines for the repository and the service.
5. **DTOs**: in `DTOs/`, add `record`s - one for what is returned and, if the client sends data, a separate one for input. Leave out passwords and anything the server calculates.
6. **Mapping**: add `CreateMap<…>()` lines in `Web-API/Mapper.cs`.
7. **Controller**: in `Web-API/Controllers/`, add `XxxController` with `[Route("api/[controller]")]` and `[ApiController]`. Inject the service interface and `IMapper`. Return DTOs, `NotFound()` and `BadRequest(...)` as needed.
8. **Check**: run `dotnet build Web-API.slnx`, then use the `run-api` skill to call the new endpoints.

## REST API conventions

This project is a REST API. New endpoints follow these conventions:

- **Resources are nouns in the plural**: `api/Products`, `api/Users/{id}`. The HTTP method says what happens, so routes don't contain verbs (`api/Products/getAll` is wrong). An action that isn't create/read/update/delete, such as `api/Users/login`, is the exception.
- **Methods and status codes:**

  | Method | Use | Success | Errors |
  |---|---|---|---|
  | `GET api/Xxx` | list (filters and paging in the query string) | `200` with `PagedResultDTO<T>` or a list | `400` for invalid query values |
  | `GET api/Xxx/{id}` | one item | `200` with the DTO | `404` |
  | `POST api/Xxx` | create | `201` via `CreatedAtAction(nameof(Get), new { id }, dto)` | `400` |
  | `PUT api/Xxx/{id}` | update | `200` with the updated DTO, or `204` | `400`, `404` |
  | `DELETE api/Xxx/{id}` | delete | `204` | `404` |

- Never return `200` with an error message, and never `Ok(null)`.
- The id of the item comes from the route (`{id}`), not from the body.
- The API is stateless: each request carries everything the server needs.
- `api/Order` is singular, unlike the other controllers. Renaming it would change the URL for clients, so don't rename it without asking.

## Clean code

- **Names say what things are**: `order`, `createdOrder`, `userService`, not `_order`, `user1`, `serv`. Don't rename existing code that you weren't asked to change.
- **One responsibility per method and class.** A controller action only checks the input, calls the service and maps the result. Logic goes in the service.
- **No duplication**: extract a repeated piece into a method instead of copying it.
- **Fields are `private readonly`** and set in the constructor.
- **No dead code**: don't leave commented-out code, unused `using`s, or template comments like `// For more information on enabling Web API...` in new files.
- **Comments explain why**, not what. A clear name is better than a comment.
- **No magic values**: give fixed numbers and strings a named constant or a default parameter (e.g. `int skip = 10`).
- **Validate input early** and return `BadRequest` before doing work.
- **Keep style consistent with the existing code**: no `Async` suffix on method names, interfaces start with `I`, one class per file.
