# Udemy Clone (ASP.NET Core)

An online course platform back end and admin dashboard built with C# and ASP.NET Core (.NET 9). Built as a team final project.

## Structure (Clean Architecture)

| Project | Purpose |
| --- | --- |
| `Udemy.API` | REST API with JWT authentication and Swagger docs |
| `Udemy.Application` | Application logic and services |
| `Udemy.Domain` | Entities and domain models |
| `Udemy.Infrastructure` | Entity Framework Core DbContext, migrations, repositories, unit of work |
| `Udemy.Dashboard` | ASP.NET Core MVC admin dashboard |

## Tech stack

C#, .NET 9, ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, JWT Bearer authentication, Swagger / OpenAPI

## Run locally

1. Install the .NET 9 SDK and SQL Server.
2. Set your connection string in `Udemy.API/appsettings.json`.
3. Apply migrations: `dotnet ef database update --project Udemy.Infrastructure --startup-project Udemy.API`
4. Start the API: `dotnet run --project Udemy.API` and open `/swagger`.
5. Start the dashboard: `dotnet run --project Udemy.Dashboard`
