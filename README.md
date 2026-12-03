# Clinic Appointment and Patient Records Portal

Visual Programming Lab (Course Code 284) - Week 13: EF Core Part III.
A Blazor Web App (interactive server rendering) for a private clinic's reception staff:
register patients, maintain doctor information, book appointments, update appointment
status, search records and remove cancelled/incorrect records.

- Database: SQL Server, created with EF Core **Code First migrations**
- Data access: **EF Core + LINQ only** (no raw SQL, no ADO.NET)
- Architecture: **Repository + Service layers with Dependency Injection**
- Extras: transactional booking workflow (appointment + payment commit/roll back together),
  AsNoTracking reports, eager and explicit loading demonstrations

---

## 1. Requirements

| Tool | Notes |
| --- | --- |
| Visual Studio 2022 (17.8 or later) with the **ASP.NET and web development** workload | Or VS Code + .NET CLI |
| .NET 8 SDK | The project targets `net8.0` |
| SQL Server | LocalDB (installed with Visual Studio), SQL Server Express, or full SQL Server |

## 2. How to run (Visual Studio)

1. Extract the zip and double-click `ClinicAppointmentPortal.sln`.
2. Press **F5**. That's it for most lab machines.

The app applies migrations automatically on start-up (`DbSeeder.InitializeAsync` in
`Program.cs` runs `Database.MigrateAsync()`), creates the database
`ClinicAppointmentDb`, and seeds demo data the first time it runs.

If you prefer to apply migrations manually first:

- **Package Manager Console** (Tools > NuGet Package Manager):
  ```
  Update-Database
  ```
- **Command line**:
  ```
  dotnet ef database update
  ```

## 3. Connection string

The default in `appsettings.json` targets **SQL Server LocalDB**, which is what Visual
Studio installs by default:

```json
"ConnectionStrings": {
  "ClinicDb": "Server=(localdb)\\MSSQLLocalDB;Database=ClinicAppointmentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

If your lab machine uses something else, change only the `Server=` part:

| Environment | Connection string |
| --- | --- |
| SQL Server Express | `Server=.\SQLEXPRESS;Database=ClinicAppointmentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True` |
| Full SQL Server (Windows auth) | `Server=localhost;Database=ClinicAppointmentDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True` |
| Full SQL Server (SQL auth) | `Server=localhost;Database=ClinicAppointmentDb;User Id=sa;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=True` |

## 4. Pages

| Page | Route | What it shows |
| --- | --- | --- |
| Home | `/` | Dashboard counts and quick links |
| Patients | `/patients` | List, live search by name/phone, register, edit, delete (with confirmation dialog) |
| Doctors | `/doctors` | Doctor information, specializations, fees, appointment counts, add doctor |
| Appointments | `/appointments` | Filter by doctor/status, book (transactional), edit date/reason/status, delete |
| Reports | `/reports` | Status counts, doctor-wise summary, date-wise list, patient appointment details, explicit-loading demo, tracking cheat sheet |
| Architecture | `/architecture` | DI registrations, call flow diagram, transaction code, project structure |

## 5. How the lab questions map to the code (50 marks)

| Question | Where to look |
| --- | --- |
| **Q1** Database and application design (10) | `Data/Entities/*.cs`, `Data/ClinicDbContext.cs` (keys, FKs, enum-to-string, delete behaviour), `Migrations/` (InitialCreate), connection string, auto-migrate + seed in `Program.cs` |
| **Q2** Create and Read (10) | `Components/Pages/Patients/*` (validated create form, list, live LINQ search), `AppointmentRepository.GetFilteredAsync` (eager loading shows patient + doctor names) |
| **Q3** Update and Delete (10) | `PatientEdit.razor`, `AppointmentEdit.razor` (date/reason/status), delete with `ConfirmDialog`, not-found panels, success/error alerts via `OperationResult` |
| **Q4** LINQ, tracking and related data (10) | `Repositories/AppointmentRepository.cs`: (a) filter by selected doctor, (b) date range ordered by date, (c) `GroupBy` status counts, (d) `Select` projection of patient + appointment details. AsNoTracking on all read-only queries, tracked entities on edits, `Include()` eager loading, `Entry().Collection().LoadAsync()` explicit loading (Reports page) |
| **Q5** Repository/Service and transaction (10) | `Repositories/Interfaces/*`, `Services/*`, DI registration in `Program.cs`, `Services/BookingService.cs` (transaction with commit/rollback + "simulate payment failure" switch on the booking page) |

## 6. Seeded demo data

| Data | Details |
| --- | --- |
| Doctors | 4 (General Physician, Cardiologist, Dermatologist, Pediatrician) with fees |
| Patients | 6 with phones/emails/dates of birth |
| Appointments | 7 with mixed statuses and dates relative to "today" so filters/reports always have data |
| Payments | 6 (one per non-cancelled appointment), matching each doctor's consultation fee |

## 7. Troubleshooting

- **"Could not create/update the database"** in the console output:
  the connection string does not match your SQL Server instance. Use one of the
  alternatives in section 3, then restart (or run `Update-Database`).
- **LocalDB not installed**: use the SQL Server Express connection string.
- **Port already in use**: change the port in `Properties/launchSettings.json`.
- **Styling looks plain/offline**: Bootstrap is shipped locally in
  `wwwroot/bootstrap/bootstrap.min.css`, so no internet connection is needed.
- To see the SQL EF Core generates, run in Development - the console logs every command
  (`Microsoft.EntityFrameworkCore.Database.Command` logging is enabled in
  `appsettings.Development.json`).

## 8. Solution structure

```
ClinicAppointmentPortal/
  ClinicAppointmentPortal.sln
  README.md
  DEMO_GUIDE.md
  ClinicAppointmentPortal/
    Program.cs                  // DI registrations, migration + seeding on start-up
    appsettings.json            // SQL Server connection string
    Data/
      Entities/                 // Patient, Doctor, Appointment, Payment, enums
      ClinicDbContext.cs        // DbSets + FK/enum configuration (Q1)
      DbSeeder.cs               // MigrateAsync + demo data
      Migrations/               // EF Core Code First migration (InitialCreate)
    Repositories/               // data access (interfaces + implementations)
    Services/                   // business logic (interfaces + implementations)
    Components/
      Layout/                   // MainLayout, NavMenu
      Pages/                    // Patients, Doctors, Appointments, Reports, ...
    wwwroot/                    // app.css + local Bootstrap
```
