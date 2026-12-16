using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories.Base;

namespace ClinicaVivaBem.Repositories
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
            public DoctorRepository(DataBaseContext context) : base(context) { }

            
        public async Task<IEnumerable<object>> List()
        {
            var data =   await this.GetAll();

            return data.Select(o=> new object[]{
                o.Id,
                o.Name,
                o.Phone,
                o.Especialidade.ToString(),
                o.DateCreate.ToString("dd/MM/yyyy HH:mm:ss"),
                string.Format("<button data-id='{0}' class='btn btn-primary btnEdit'> Edit </button>" +
                 "<button data-id='{0}' class='btn btn-danger btnDelete'> Delete </button>",o.Id)
            });
        }
       
    }
}