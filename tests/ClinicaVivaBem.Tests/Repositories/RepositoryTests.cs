using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using ClinicaVivaBem.Tests.Infrastructure;

namespace ClinicaVivaBem.Tests.Repositories;

public sealed class RepositoryTests : IDisposable
{
    private readonly SqliteDatabase _db = new();

    [Fact]
    public async Task Save_inserts_and_sets_audit_dates()
    {
        await using (var context = _db.NewContext())
        {
            var saved = await new PatientRepository(context).Save(new Patient
            {
                Name = "Maria da Silva", Address = "Rua A", PhoneNumber = "11988887777", BirthDay = new DateTime(1990, 1, 1),
            });
            Assert.True(saved);
        }

        await using var read = _db.NewContext();
        var patient = Assert.Single(await new PatientRepository(read).GetAll());
        Assert.NotEqual(default, patient.DateCreate);
        Assert.Equal(patient.DateCreate, patient.LastUpdate);
    }

    [Fact]
    public async Task Save_update_keeps_DateCreate_when_the_form_does_not_post_it()
    {
        var original = _db.AddPatient("Maria da Silva");

        await using (var context = _db.NewContext())
        {
            // What the patient edit form posts: no DateCreate.
            var edited = new Patient
            {
                Id = original.Id, Name = "Maria Souza", Address = original.Address,
                PhoneNumber = original.PhoneNumber, BirthDay = original.BirthDay,
            };
            Assert.True(await new PatientRepository(context).Save(edited));
        }

        await using var read = _db.NewContext();
        var stored = await new PatientRepository(read).GetById(original.Id);
        Assert.NotNull(stored);
        Assert.Equal("Maria Souza", stored.Name);
        Assert.Equal(original.DateCreate, stored.DateCreate);
        Assert.True(stored.LastUpdate > original.LastUpdate);
    }

    [Fact]
    public async Task Save_update_of_a_missing_id_returns_false()
    {
        await using var context = _db.NewContext();

        var saved = await new DoctorRepository(context).Save(new Doctor { Id = 999, Name = "Ninguém", Phone = "11999998888" });

        Assert.False(saved);
    }

    [Fact]
    public async Task Delete_returns_false_for_a_missing_id_and_true_otherwise()
    {
        var doctor = _db.AddDoctor();
        await using var context = _db.NewContext();
        var repository = new DoctorRepository(context);

        Assert.False(await repository.Delete(999));
        Assert.True(await repository.Delete(doctor.Id));
        Assert.Null(await repository.GetById(doctor.Id));
    }

    [Fact]
    public async Task GetByFilter_runs_the_expression()
    {
        var doctor = _db.AddDoctor();
        var patient = _db.AddPatient();
        var match = _db.AddConsulta(doctor, patient, new DateTime(2026, 5, 5, 10, 0, 0));
        _db.AddConsulta(doctor, patient, new DateTime(2026, 6, 5, 10, 0, 0));

        await using var context = _db.NewContext();
        var start = new DateTime(2026, 5, 1);
        var end = new DateTime(2026, 6, 1);
        var result = await new ConsultaRepository(context).GetByFilter(o => o.Date >= start && o.Date < end);

        Assert.Equal(match.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task SearchByName_is_case_insensitive_sorted_and_limited()
    {
        _db.AddDoctor("Meredith Grey");
        _db.AddDoctor("Derek Shepherd");
        _db.AddDoctor("Cristina Yang");

        await using var context = _db.NewContext();
        var repository = new DoctorRepository(context);

        Assert.Equal(["Derek Shepherd", "Meredith Grey"], (await repository.SearchByName("RE")).Select(o => o.Name));
        Assert.Single(await repository.SearchByName("re", take: 1));
        Assert.Equal(3, (await repository.SearchByName("")).Count);
    }

    public void Dispose() => _db.Dispose();
}
