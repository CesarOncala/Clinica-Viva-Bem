using ClinicaVivaBem.Models;

namespace ClinicaVivaBem.Services;

public interface IAppointmentService
{
    /// <summary>Validates the scheduling rules and creates or updates the appointment.</summary>
    Task<AppointmentResult> Save(Consulta consulta);
}
