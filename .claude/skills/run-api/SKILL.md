---
name: run-api
description: Start the shop API locally and call its endpoints to check that a change works. Use when asked to run, start or test the API or a specific endpoint.
---

# Run and check the API

1. Build: `dotnet build Web-API.slnx`. It must end with `0 Error(s)`. AutoMapper vulnerability warnings (NU1903) are known.
2. Start the server in the background: `dotnet run --project Web-API --launch-profile http`, writing output to a log file. Wait for the line `Now listening on: http://localhost:5295`.
3. The database is SQL Server `srv2\pupils`. If the log shows a connection error, the server is not reachable from this machine - report that and stop.
4. Call endpoints with `curl -s -w "\n[status %{http_code}]\n" http://localhost:5295/...`. Swagger UI is at `http://localhost:5295/swagger`.
5. Only call GET endpoints unless the user agrees: POST and PUT write to the shared database.
6. Stop the background server when done.

Useful checks:
- `GET /api/Categories`
- `GET /api/Products?position=1&skip=10` → `{ items, totalCount }`; `position=0` → 400
- `GET /api/Users/{id}` → `UserDTO` without a password; unknown id → 404
- `GET /api/Order/{id}` → `OrderDTO`; unknown id → 404
