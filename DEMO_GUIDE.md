# Demonstration Guide (checklist for the lab evaluation)

Run the app (F5) and follow this script. It covers every assessment evidence item of
Q1-Q5, including the "explain" items from the submission checklist.

## Q1. Database and application design (10 marks)

Show / say:

1. Open `Data/Entities/` - Patient, Doctor, Appointment (+ Payment for the transaction).
   Point out the primary keys (PatientId, DoctorId, AppointmentId), the foreign keys
   (Appointment.PatientId, Appointment.DoctorId) and the navigation properties
   (`Patient.Appointments`, `Doctor.Appointments`, `Appointment.Patient/Doctor`).
2. Appointment is the associative entity between Patient and Doctor: one patient has many
   appointments, one doctor has many appointments.
3. Open `Data/ClinicDbContext.cs` - DbSets, string lengths, enum stored as string
   (`HasConversion<string>()`), delete behaviour (Restrict between Patient/Doctor and
   Appointment, Cascade between Appointment and Payment).
4. Show `Migrations/20261129143941_InitialCreate.cs` - the four tables, FKs and indexes.
5. Explain: on start-up `Program.cs` calls `DbSeeder.InitializeAsync`, which runs
   `Database.MigrateAsync()` (same as Update-Database) and seeds demo data.

## Q2. Create and Read (10 marks)

1. Patients > Register patient: leave fields empty and press Save - DataAnnotations
   validation messages appear (required, email format, future date of birth).
2. Fill the form and save - you are redirected to the list with the success message
   "Patient '...' was registered successfully (Id n)".
3. In the search box type part of a name or a phone number - the list filters live
   (LINQ `Where(p => p.FullName.ToLower().Contains(term) || p.Phone.ToLower().Contains(term))`).
4. Appointments page shows each appointment with the PATIENT and DOCTOR names - that data
   comes from `Include()` eager loading (`AppointmentRepository.GetFilteredAsync`).

## Q3. Update and Delete (10 marks)

1. Patients > Edit: change the phone number, save - success message and the list shows the
   new value (tracked entity + SaveChanges).
2. Appointments > Edit: change the date/reason and set status to Completed (or Cancelled) -
   the change persists and the status badge updates.
3. Delete an appointment: the confirmation dialog appears; cancel first, then confirm -
   the appointment (and its payment, cascade) is removed with a success message.
4. Not-found handling: open `/patients/edit/999` and `/appointments/edit/999` - a friendly
   "was not found" panel appears instead of an error. Try deleting a patient that still has
   appointments - a meaningful message explains why it is blocked.

## Q4. LINQ, tracking and related data (10 marks)

Open the Reports page and walk through:

1. Status counts - `GroupBy(a => a.Status)` (Q4-c).
2. Doctor-wise appointments - GroupBy per doctor with conditional counts (Q4 evidence).
3. Date-wise appointments - set a date range and Apply: `Where(date range)` +
   `OrderBy(date)` (Q4-b).
4. Patient appointment details - `Select` projection with patient names and appointment
   details (Q4-d).
5. Explicit loading demo - pick a patient and click "Load appointments (explicit loading)":
   `Entry(patient).Collection(p => p.Appointments).LoadAsync()` (Q4).
6. Tracking cheat sheet at the bottom of the page maps every feature to its technique.

Explain tracking vs no-tracking:

- Read-only queries (search, lists, reports) use `AsNoTracking()` - EF Core does not
  attach the rows to the change tracker, which is faster and uses less memory.
- Edit pages and the booking workflow load TRACKED entities - EF Core tracks changes so
  `SaveChanges()` can persist them.

Explain eager vs explicit loading:

- Eager loading: `Include(a => a.Patient).Include(a => a.Doctor)` in the same query -
  related rows arrive with the main query (one SQL statement with JOINs).
- Explicit loading: load the related collection later on demand with
  `DbContext.Entry(...).Collection(...).LoadAsync()` (demonstrated on the Reports page).

## Q5. Repository/Service architecture and transaction (10 marks)

1. Architecture page (`/architecture`) shows the DI registrations (copy of `Program.cs`),
   the call flow diagram and the transaction code.
2. Call flow to narrate: Razor page -> IPatientService (validation, mapping, messages) ->
   IPatientRepository (EF Core) -> ClinicDbContext -> SQL Server. Razor components never
   touch the DbContext.
3. Transaction demo: Appointments > Book appointment. Fill the form and save - success
   panel shows appointment number, payment number and amount ("Both records were committed
   together in ONE transaction").
4. Rollback demo: book another appointment but tick **"Simulate payment failure"** - the
   booking fails with "Transaction rolled back - nothing was saved". Open the appointment
   list and point out that the appointment is NOT there (rollback verified). The
   appointment was saved first, but the failed payment rolled the whole transaction back.

Explain rollback: the Appointment insert and the Payment insert both run inside
`BeginTransactionAsync()`. If the payment step throws, `RollbackAsync()` undoes the
appointment insert, so the database never keeps an appointment without its payment.

## Screenshots to capture

1. Patient list with a live search filter applied.
2. Patient create form showing validation errors, and one successful registration message.
3. Appointment edit (status change) and the delete confirmation dialog.
4. Reports page: status counts + doctor-wise table + date-wise list.
5. Reports page: explicit-loading demo result and the tracking cheat sheet.
6. Booking success panel and the simulated-failure rollback message.
7. Architecture page (DI registration + call flow).
