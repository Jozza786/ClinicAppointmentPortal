using ClinicAppointmentPortal.Components;
using ClinicAppointmentPortal.Data;
using ClinicAppointmentPortal.Repositories;
using ClinicAppointmentPortal.Repositories.Interfaces;
using ClinicAppointmentPortal.Services;
using ClinicAppointmentPortal.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App with global Interactive Server rendering:
// every page becomes interactive without extra @rendermode attributes.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Q1: EF Core + SQL Server (Code First).
// AddDbContextFactory registers BOTH:
//   1) IDbContextFactory<ClinicDbContext> as a singleton, and
//   2) ClinicDbContext itself as a scoped service.
// In Blazor Server a scoped service lives for the whole circuit, so all
// repositories inside one user session share the same context. That also
// lets the BookingService wrap multiple repository calls in one transaction.
builder.Services.AddDbContextFactory<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicDb")));

// Belt and braces: always resolve the scoped context from the factory.
builder.Services.AddScoped<ClinicDbContext>(sp =>
    sp.GetRequiredService<IDbContextFactory<ClinicDbContext>>().CreateDbContext());

// Q5: repository layer - one interface per aggregate, registered with DI.
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Q5: service layer - business logic used by Razor pages.
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Carries success/error messages across page redirects.
builder.Services.AddScoped<UiMessageService>();

var app = builder.Build();

// Q1: apply migrations automatically (creates the database on first run)
// and seed demo data. Equivalent to running "Update-Database" manually.
using (var scope = app.Services.CreateScope())
{
    try
    {
        await DbSeeder.InitializeAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, """
            Could not create/update the database or seed data.
            1) Check the 'ClinicDb' connection string in appsettings.json.
               Default: SQL Server LocalDB ((localdb)\MSSQLLocalDB).
            2) Make sure SQL Server / SQL Server Express LocalDB is running.
            3) You can also apply migrations manually:
               Package Manager Console:  Update-Database
               Command line:             dotnet ef database update
            """);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
