# School Management System (.NET 8 Clean Architecture)

## Projects
- SchoolManagement.Domain
- SchoolManagement.Application
- SchoolManagement.Infrastructure
- SchoolManagement.API
- SchoolManagement.Mvc (simple Razor UI scaffold)

## Run
1. Update `src/SchoolManagement.API/appsettings.json`.
2. `dotnet ef migrations add InitialCreate --project src/SchoolManagement.Infrastructure --startup-project src/SchoolManagement.API`
3. `dotnet ef database update --project src/SchoolManagement.Infrastructure --startup-project src/SchoolManagement.API`
4. `dotnet run --project src/SchoolManagement.API`
