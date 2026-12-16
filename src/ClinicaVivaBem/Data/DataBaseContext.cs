using ClinicaVivaBem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Data;

public class DataBaseContext(DbContextOptions<DataBaseContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Consulta> Consultas => Set<Consulta>();
}
