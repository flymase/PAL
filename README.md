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
- Dapper-based read repository wiring
- SQL Server connection factory abstraction
- FluentMigrator migrations configured and auto-run on startup
- Serilog console logging
- Test projects scaffolded with xUnit + FluentAssertions

## Prerequisites

- .NET SDK 10.0+
- SQL Server instance

## Run locally

1. Update `src/PAL.Web/appsettings.json` connection string.
2. Restore and run:

```bash
dotnet restore
dotnet run --project src/PAL.Web
```
