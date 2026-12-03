namespace ClinicAppointmentPortal.Models;

/// <summary>Alert model shown by the AlertMessage component.</summary>
public record AlertModel(string Kind, string Message)
{
    public string CssClass => Kind switch
    {
        "success" => "alert-success",
        "error" => "alert-danger",
        "warning" => "alert-warning",
        _ => "alert-info"
    };

    public static AlertModel Success(string message) => new("success", message);
    public static AlertModel Error(string message) => new("error", message);
    public static AlertModel Warning(string message) => new("warning", message);
    public static AlertModel Info(string message) => new("info", message);
}
