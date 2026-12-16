using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Repositories;

public class ConsultaRepository(DataBaseContext context) : Repository<Consulta>(context), IConsultaRepository
{
    public async Task<IReadOnlyList<Consulta>> Search(ConsultationTableFilters filters)
    {
        var query = Set.AsNoTracking()
            .Include(o => o.Doctor)
            .Include(o => o.Patient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.Doctor))
        {
            var doctor = filters.Doctor.Trim().ToLower();
            query = query.Where(o => o.Doctor!.Name.ToLower().Contains(doctor));
        }

        if (!string.IsNullOrWhiteSpace(filters.Patient))
        {
            var patient = filters.Patient.Trim().ToLower();
            query = query.Where(o => o.Patient!.Name.ToLower().Contains(patient));
        }

        // Date filters are inclusive whole days.
        if (filters.DateStart is { } start)
        {
            var from = start.Date;
            query = query.Where(o => o.Date >= from);
        }

        if (filters.DateEnd is { } end)
        {
            var until = end.Date.AddDays(1);
            query = query.Where(o => o.Date < until);
        }

        return await query.OrderBy(o => o.Date).ToListAsync();
    }
}
