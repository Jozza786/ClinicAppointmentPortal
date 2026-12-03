using ClinicAppointmentPortal.Models;

namespace ClinicAppointmentPortal.Services;

/// <summary>
/// Small scoped helper that carries a success/error message from a page that
/// redirects (Create/Edit) to the page it lands on (List). Because Blazor
/// Server circuits keep scoped services alive while the user navigates, the
/// message survives the redirect.
/// </summary>
public class UiMessageService
{
    public AlertModel? Pending { get; private set; }

    public void SetSuccess(string message) => Pending = AlertModel.Success(message);
    public void SetError(string message) => Pending = AlertModel.Error(message);

    public AlertModel? Consume()
    {
        var pending = Pending;
        Pending = null;
        return pending;
    }
}
