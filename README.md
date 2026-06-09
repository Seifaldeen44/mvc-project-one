<<<<<<< HEAD
# Student Management System  (Demo)

Lightweight ASP.NET Core 8 application demonstrating:
- ASP.NET Core MVC with Razor views
- Entity Framework Core for data access
- ASP.NET Core Identity for authentication/roles
- Generic repository (`EntityRepo<T>`) + Unit of Work (`UnitofWork`)

## Contents
- `Demo1` — web project (startup in `Program.cs`)
- `ITIEntities` — domain models, `ITIContext` (EF Core + Identity), repositories
- `ITIEntities/Repo` — `EntityRepo<T>`, `UnitofWork`, repository implementations
- Database models: `Student`, `Course`, `Department`, `StudentCourse`

## Prerequisites
- .NET 8 SDK
- Visual Studio 2026 (or `dotnet` CLI)
- SQL Server (LocalDB or SQLExpress)
- (Optional) `dotnet-ef` tools or Visual Studio __Tools > NuGet Package Manager > Package Manager Console__

## Setup

1. Clone repository
   - git clone <repository-url>

2. Open solution in Visual Studio 2026
   - Use __File > Open > Project/Solution__, then open the `.sln`

3. Configure the database connection
   - The app reads the connection string key `conn1` in `Program.cs`:
     - Ensure your `appsettings.json` has a connection string named `conn1`, e.g.
       ```
       "ConnectionStrings": {
         "conn1": "Server=.\\SQLEXPRESS;Database=DbMvcProjectDemo;Trusted_Connection=True;TrustServerCertificate=True;"
       }
       ```
   - `ITIContext` also contains an `OnConfiguring` fallback that targets the same DB if not provided by configuration.

4. Migrations & database
   - Using Package Manager Console (Visual Studio):
     - Select the web project (or the project containing the EF Core DbContext) as the Default Project.
     - Run: `Add-Migration Initial` then `Update-Database` (or use `__Update-Database__` command)
   - Using dotnet CLI:
     - From solution root:
       - `dotnet ef migrations add Initial --project ITIEntities --startup-project Demo1`
       - `dotnet ef database update --project ITIEntities --startup-project Demo1`

5. Run the app
   - Build and run from Visual Studio (__Build__ -> __Run__ / press F5), or:
     - `dotnet run --project Demo1`

## Key implementation notes
- Authentication & roles:
  - Identity is configured in `Program.cs` with `AddIdentity<IdentityUser, IdentityRole>()`.
  - Roles seeded in `ITIContext.OnModelCreating`: `Admin`, `Instructor`, `Student`.
- Data access pattern:
  - Generic repository: `EntityRepo<T>` provides `GetAll`, `GetById`, `Add`, `Update`, `Delete`, `FindAll`, and `SaveChanges`.
  - Unit of Work: `UnitofWork` exposes `DeptRepo` and `StudentRepo` and centralizes `SaveChanges`.
- EF model configuration:
  - `Course.CrsId` is `ValueGeneratedNever()` and `StudentCourse` uses a composite key.

## Common commands
- Restore packages: `dotnet restore`
- Add EF migration: `dotnet ef migrations add <Name> --project ITIEntities --startup-project Demo1`
- Apply migrations: `dotnet ef database update --project ITIEntities --startup-project Demo1`
- Run tests (if any): `dotnet test`

## Troubleshooting
- If EF tools not found: install with `dotnet tool install --global dotnet-ef` or use Visual Studio Package Manager Console.
- SQL connectivity issues: confirm SQL instance name (e.g., `.\SQLEXPRESS`) and that the server allows TCP/Shared Memory.
- Role seeding: roles are seeded in `OnModelCreating` — if missing, re-run migrations or create roles at runtime.

## Contributing
- Create feature branches, open PRs against `main`.
- Keep database schema changes as explicit EF Core migrations.

## License
- Add project-specific license as needed.
=======
# mvc-project-one
ASP.NET Core MVC application using Entity Framework Core and Identity for managing students, courses, and departments. Implements Generic Repository and Unit of Work patterns with Dependency Injection to ensure scalable and maintainable architecture, along with role-based authentication and authorization.
>>>>>>> origin/main
