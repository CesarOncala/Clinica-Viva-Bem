using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories;

public interface IPatientRepository : IRepository<Patient>
{
    /// <summary>Case-insensitive name search used by the Select2 autocomplete.</summary>
    Task<IReadOnlyList<Patient>> SearchByName(string term, int take = 20);
}
