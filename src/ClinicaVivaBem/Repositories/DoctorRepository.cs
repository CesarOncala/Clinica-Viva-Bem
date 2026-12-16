using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Repositories;

public class DoctorRepository(DataBaseContext context) : Repository<Doctor>(context), IDoctorRepository
{
    public async Task<IReadOnlyList<Doctor>> SearchByName(string term, int take = 20)
    {
        var normalized = (term ?? string.Empty).Trim().ToLower();

        return await Set.AsNoTracking()
            .Where(o => o.Name.ToLower().Contains(normalized))
            .OrderBy(o => o.Name)
            .Take(take)
            .ToListAsync();
    }
}
