# Documentation — MVC_Project (Demo1)

This file provides concise developer-focused documentation: architecture, data model, DI, repository usage, migrations, and troubleshooting.

1) Architecture
- Presentation: Razor Pages (preferred). Controllers available when needed.
- Data: `ITIEntities` contains EF models and repositories.
- Patterns: Generic Repository (`EntityRepo<T>`) + Unit of Work (`UnitofWork`) to group repos and centralize commits.

2) Data model (summary)
- `Student` — `StudentId` (PK), `Name`, `Age`, navigation to `StudentCourses`.
- `Course` — `CrsId` (PK, `.ValueGeneratedNever()`), `Name` (required, max 50).
- `Department` — `DeptId` (PK), `Name`.
- `StudentCourse` — join table with composite key (`StudentId`, `CrsNo`).

3) ITIContext notes
- Inherits from `IdentityDbContext` (uses `IdentityUser` / `IdentityRole`).
- Seeds roles in `OnModelCreating`.
- `OnConfiguring` contains a development fallback connection and logs EF output to console.

4) Dependency Injection
Register services in `Program.cs`:
- `builder.Services.AddDbContext<ITIContext>(s => s.UseSqlServer(builder.Configuration.GetConnectionString("conn1")));`
- `builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ITIContext>();`
- `builder.Services.AddScoped<IUnitofWork, UnitofWork>();`

5) Repository & Unit of Work usage (example)
- UnitofWork exposes typed repos:
  - `unitOfWork.StudentRepo` and `unitOfWork.DeptRepo` (instances of `EntityRepo<T>`).
- Typical flow:
  - Read: `var students = unitOfWork.StudentRepo.GetAll();`
  - Add: `unitOfWork.StudentRepo.Add(newStudent);` (or Add + `unitOfWork.SaveChanges();`)
  - Multi-repo transaction: modify multiple repos then `unitOfWork.SaveChanges();`

6) Migrations & database
- Use the EF Core tools from the solution root:
  - Add migration:
    `dotnet ef migrations add Initial --project ITIEntities --startup-project Demo1`
  - Apply:
    `dotnet ef database update --project ITIEntities --startup-project Demo1`
- If you modify `OnModelCreating` (e.g., adding seeded roles), add a migration to persist changes.

7) Seeding and Identity
- Roles seeded via `modelBuilder.Entity<IdentityRole>().HasData(...)`.
- If role-seeding changes are not visible, create a migration and update DB.

8) Testing strategy
- Unit tests: mock `IUnitofWork` and repositories.
- Integration tests: use SQLite in-memory provider and apply migrations at test startup.

9) Troubleshooting
- EF tools missing: `dotnet tool install --global dotnet-ef`
- Connection issues: verify `conn1`, SQL instance name, and TrustServerCertificate when needed.
- Missing migrations after model changes: ensure startup project is `Demo1` when running migrations.

10) Conventions and tips
- Keep repo methods focused; return domain entities or DTOs as needed.
- Prefer async EF APIs when adding async flows (`ToListAsync`, `FindAsync`, etc.).
- Store secrets using user secrets or environment variables (`dotnet user-secrets`).

Contact / Next steps
- If you want these two files committed to a branch, I can provide the git commands to add/commit/push them.

End of document.