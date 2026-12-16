using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories
{
    public interface IPatientRepository : IRepository<Patient>//: IRepository<Patient>
    {
        Task<IEnumerable<object>> List ();
    }
}