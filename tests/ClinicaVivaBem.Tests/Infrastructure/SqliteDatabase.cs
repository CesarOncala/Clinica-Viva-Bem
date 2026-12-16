using ClinicaVivaBem.Data;
using ClinicaVivaBem.Enums;
using ClinicaVivaBem.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Tests.Infrastructure;

/// <summary>
/// An EF Core SQLite in-memory database that lives as long as this object (the connection stays open).
/// Each <see cref="NewContext"/> call returns a fresh context, like one HTTP request would get.
/// </summary>
public sealed class SqliteDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<DataBaseContext> _options;

    public SqliteDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<DataBaseContext>().UseSqlite(_connection).Options;

        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    public DataBaseContext NewContext() => new(_options);

    public Doctor AddDoctor(string name = "Dr. Gregory House", Especialidade especialidade = Especialidade.Cardiologista)
        => Add(new Doctor { Name = name, Phone = "11999998888", Especialidade = especialidade });

    public Patient AddPatient(string name = "Maria da Silva")
        => Add(new Patient { Name = name, Address = "Rua A, 123", PhoneNumber = "11988887777", BirthDay = new DateTime(1990, 1, 1) });

    public Consulta AddConsulta(Doctor doctor, Patient patient, DateTime date)
        => Add(new Consulta { DoctorId = doctor.Id, PatientId = patient.Id, Date = date });

    private T Add<T>(T entity) where T : BaseModel
    {
        using var context = NewContext();
        entity.DateCreate = entity.LastUpdate = new DateTime(2026, 1, 1, 8, 0, 0);
        context.Add(entity);
        context.SaveChanges();
        return entity;
    }

    public void Dispose() => _connection.Dispose();
}
