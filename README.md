# School Management System (.NET 8)

## Démarrage rapide
1. Installer **.NET 8 SDK**.
2. Configurer SQL Server et adapter `src/SchoolManagement.API/appsettings.json`.
3. Générer la migration EF Core:
   - `dotnet ef migrations add InitialCreate --project src/SchoolManagement.Infrastructure --startup-project src/SchoolManagement.API`
4. Appliquer la base:
   - `dotnet ef database update --project src/SchoolManagement.Infrastructure --startup-project src/SchoolManagement.API`
5. Lancer l'API:
   - `dotnet run --project src/SchoolManagement.API`

## Pourquoi vous aviez des erreurs
La version précédente contenait des fichiers C# fusionnant plusieurs namespaces file-scoped dans un même fichier, ce qui provoque des erreurs de compilation. Cette révision sépare correctement les classes/fichiers par namespace.

## Interface pro (MVC)
- Lancer l'UI: `dotnet run --project src/SchoolManagement.Mvc`
- Pages disponibles:
  - `/` dashboard
  - `/Students`
  - `/Attendance`
  - `/Payments`
