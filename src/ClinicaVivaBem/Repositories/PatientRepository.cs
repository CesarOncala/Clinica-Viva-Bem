using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Repositories;

public class PatientRepository(DataBaseContext context) : Repository<Patient>(context), IPatientRepository
{
    public async Task<IReadOnlyList<Patient>> SearchByName(string term, int take = 20)
    {
        var normalized = (term ?? string.Empty).Trim().ToLower();

        return await Set.AsNoTracking()
            .Where(o => o.Name.ToLower().Contains(normalized))
            .OrderBy(o => o.Name)
            .Take(take)
            .ToListAsync();
    }
}
