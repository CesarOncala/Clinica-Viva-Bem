using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories
{
    public interface IConsultaRepository : IRepository<Consulta>
    {
       IEnumerable<object> List(ConsultationTableFilters filters);
    }
}