# PAL Milestone 1

This repository contains Milestone 1 scaffolding for a Clean Architecture ASP.NET Core MVC app with Dapper and SQL Server.

## Projects

- `src/PAL.Domain`
- `src/PAL.Application`
- `src/PAL.Infrastructure`
- `src/PAL.Web`
- `tests/PAL.Application.Tests`
- `tests/PAL.Infrastructure.Tests`

## Milestone 1 capabilities

- Clean architecture project split and references
- MVC web host with baseline dashboard shell
- Dapper-based read repository wiring (toggleable via feature flags)
- SQL Server connection factory abstraction
- FluentMigrator migrations configured but disabled by default
- Serilog console logging
- Test projects scaffolded with xUnit + FluentAssertions

## Prerequisites

- .NET SDK 10.0+
- SQL Server instance (only required when `Features:UseDatabase` is enabled)

## Run locally

1. Optional: enable DB features in `src/PAL.Web/appsettings.json`:
   - `Features:UseDatabase = true`
   - `Features:RunMigrations = true` (only when you want startup migrations)
2. Update `src/PAL.Web/appsettings.json` connection string if DB is enabled.
3. Restore and run:

```bash
dotnet restore
dotnet run --project src/PAL.Web
```
