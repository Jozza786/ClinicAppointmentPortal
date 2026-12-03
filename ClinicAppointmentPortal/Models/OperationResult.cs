namespace ClinicAppointmentPortal.Models;

/// <summary>
/// Simple result object returned by service methods so Razor pages can show
/// meaningful success / error messages (Q3 requirement).
/// </summary>
public record OperationResult(bool Success, string Message)
{
    public static OperationResult Ok(string message) => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}
