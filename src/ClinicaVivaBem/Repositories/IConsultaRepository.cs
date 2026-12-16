using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories;

public interface IConsultaRepository : IRepository<Consulta>
{
    /// <summary>Appointments (with doctor and patient loaded) matching the listing filters, ordered by date.</summary>
    Task<IReadOnlyList<Consulta>> Search(ConsultationTableFilters filters);
}
