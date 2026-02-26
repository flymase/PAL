# PAL Application Status

Last updated: February 23, 2026

## Current state

`PAL` is scaffolded to Milestone 1 and includes a working Clean Architecture structure for an ASP.NET Core MVC application with Dapper and SQL Server support.

## Solution and projects

- Solution: `PAL.sln`
- Domain: `src/PAL.Domain`
- Application: `src/PAL.Application`
- Infrastructure: `src/PAL.Infrastructure`
- Web (MVC): `src/PAL.Web`
- Application tests: `tests/PAL.Application.Tests`
- Infrastructure tests: `tests/PAL.Infrastructure.Tests`

## Architecture summary

- `PAL.Domain`
  - Domain entities and core model types.
- `PAL.Application`
  - Use-case layer services and abstractions.
  - Dependency injection entry point in `src/PAL.Application/DependencyInjection.cs`.
- `PAL.Infrastructure`
  - Dapper repository implementation.
  - No-op repository fallback when DB is disabled.
  - SQL connection factory.
  - FluentMigrator migrations and runner registration.
  - Dependency injection entry point in `src/PAL.Infrastructure/DependencyInjection.cs`.
- `PAL.Web`
  - ASP.NET Core MVC host.
  - Controller + Razor views for dashboard shell.
  - Serilog setup and middleware pipeline.

## Implemented Milestone 1 features

- Clean Architecture project split and references.
- MVC app startup and routing.
- Basic dashboard page (`Home/Index`) with summary DTO.
- Dapper repository (`DashboardReadRepository`) with SQL count query.
- No-op dashboard repository for non-DB execution paths.
- SQL Server connection factory abstraction.
- Initial migration (`Initial001CreateUsersTable`) for `dbo.Users`.
- Startup migrations behind a feature flag (`Features:RunMigrations`).
- Serilog console logging.
- Test project scaffolds with placeholder smoke tests.

## Configuration details

- Primary app config: `src/PAL.Web/appsettings.json`
- Connection string key: `ConnectionStrings:DefaultConnection`
- Feature flags:
  - `Features:UseDatabase` (default `false`)
  - `Features:RunMigrations` (default `false`)
- Default development DB name in scaffold: `PALDb`
- Logging configured via `Serilog` section in appsettings.
- Target framework across all projects: `net10.0` (.NET 10).

## Current limitations / pending work

- Authentication/authorization workflows are not implemented yet.
- No feature vertical slice beyond dashboard summary.
- UI is a starter dashboard shell, not full Material UI parity yet.
- Validation, comprehensive tests, and production hardening are pending.
- CI/CD pipeline is not configured.

## Suggested next milestone

Milestone 2 can focus on:

- Auth foundation (cookie auth or Identity).
- Full reusable dashboard layout components (sidebar/topbar/cards/tables).
- First full CRUD slice (for example, Users).
- Expanded application and infrastructure tests.
