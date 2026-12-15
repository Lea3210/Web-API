---
paths:
  - "Web-API/Controllers/**"
  - "DTOs/**"
  - "Web-API/Mapper.cs"
---

# Controllers and DTOs

- Controllers return DTOs, never EF entities. In particular, never return `User`: use `UserDTO`, so the password is never sent to the client.
- Input that the server should calculate (order sum, dates) is not part of the input DTO. Example: `OrderPostDTO` has only `UserId` and items; the service sets `Sum` and `Date`.
- DTOs are C# `record`s in the `DTOs` project, namespace `DTOs`.
- Map with AutoMapper in `Web-API/Mapper.cs`. When a record's constructor parameter has a different name or shape from the entity, use `.ForCtorParam(nameof(Dto.Param), o => o.MapFrom(...))`.
- Paged lists return `PagedResultDTO<T>(Items, TotalCount)`.
- Return `NotFound()` when an item doesn't exist and `BadRequest(...)` for invalid input. Don't return `Ok(null)`.
- Array query parameters need `[FromQuery]`; without it `[ApiController]` reads them from the body and the request fails with 415.
