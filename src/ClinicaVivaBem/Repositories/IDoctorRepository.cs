using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories;

public interface IDoctorRepository : IRepository<Doctor>
{
    /// <summary>Case-insensitive name search used by the Select2 autocomplete.</summary>
    Task<IReadOnlyList<Doctor>> SearchByName(string term, int take = 20);
}
