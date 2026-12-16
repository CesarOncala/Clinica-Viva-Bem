using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using ClinicaVivaBem.Services;
using ClinicaVivaBem.Tests.Infrastructure;

namespace ClinicaVivaBem.Tests.Services;

public sealed class AppointmentServiceTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0);
    private static readonly DateTime Tomorrow10h = new(2026, 6, 2, 10, 0, 0);

    private readonly SqliteDatabase _db = new();
    private readonly Doctor _doctor;
    private readonly Patient _patient;

    public AppointmentServiceTests()
    {
        _doctor = _db.AddDoctor();
        _patient = _db.AddPatient();
    }

    private async Task<AppointmentResult> Save(Consulta consulta)
    {
        await using var context = _db.NewContext();
        var service = new AppointmentService(
            new ConsultaRepository(context),
            new DoctorRepository(context),
            new PatientRepository(context),
            new FixedTimeProvider(Now));

        return await service.Save(consulta);
    }

    private Consulta New(DateTime date, Doctor? doctor = null, Patient? patient = null) => new()
    {
        Date = date,
        DoctorId = (doctor ?? _doctor).Id,
        PatientId = (patient ?? _patient).Id,
    };

    private int StoredCount()
    {
        using var context = _db.NewContext();
        return context.Consultas.Count();
    }

    [Fact]
    public async Task Schedules_a_valid_appointment()
    {
        var result = await Save(New(Tomorrow10h));

        Assert.True(result.Success, result.Error);
        Assert.Equal(1, StoredCount());
    }

    [Theory]
    [InlineData(-1)]   // one minute ago
    [InlineData(0)]    // right now
    [InlineData(-60 * 24 * 30)]
    public async Task Rejects_appointments_in_the_past(int minutesFromNow)
    {
        var result = await Save(New(Now.AddMinutes(minutesFromNow)));

        Assert.False(result.Success);
        Assert.Contains("passado", result.Error);
        Assert.Equal(0, StoredCount());
    }

    [Fact]
    public async Task Allows_editing_a_past_appointment_when_the_date_does_not_change()
    {
        var past = _db.AddConsulta(_doctor, _patient, Now.AddDays(-3));
        var other = _db.AddPatient("João Pereira");

        var result = await Save(new Consulta { Id = past.Id, Date = past.Date, DoctorId = _doctor.Id, PatientId = other.Id });

        Assert.True(result.Success, result.Error);
    }

    [Fact]
    public async Task Rejects_moving_an_appointment_into_the_past()
    {
        var future = _db.AddConsulta(_doctor, _patient, Tomorrow10h);

        var result = await Save(new Consulta { Id = future.Id, Date = Now.AddHours(-1), DoctorId = _doctor.Id, PatientId = _patient.Id });

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    [InlineData(-29)]
    public async Task Rejects_double_booking_the_same_doctor(int minutesApart)
    {
        _db.AddConsulta(_doctor, _patient, Tomorrow10h);
        var otherPatient = _db.AddPatient("João Pereira");

        var result = await Save(New(Tomorrow10h.AddMinutes(minutesApart), patient: otherPatient));

        Assert.False(result.Success);
        Assert.Contains("médico", result.Error);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(-30)]
    public async Task Allows_back_to_back_appointments_for_the_same_doctor(int minutesApart)
    {
        _db.AddConsulta(_doctor, _patient, Tomorrow10h);
        var otherPatient = _db.AddPatient("João Pereira");

        var result = await Save(New(Tomorrow10h.AddMinutes(minutesApart), patient: otherPatient));

        Assert.True(result.Success, result.Error);
    }

    [Fact]
    public async Task Allows_different_doctors_at_the_same_time()
    {
        _db.AddConsulta(_doctor, _patient, Tomorrow10h);
        var otherDoctor = _db.AddDoctor("Meredith Grey");
        var otherPatient = _db.AddPatient("João Pereira");

        var result = await Save(New(Tomorrow10h, otherDoctor, otherPatient));

        Assert.True(result.Success, result.Error);
    }

    [Fact]
    public async Task Rejects_double_booking_the_same_patient()
    {
        _db.AddConsulta(_doctor, _patient, Tomorrow10h);
        var otherDoctor = _db.AddDoctor("Meredith Grey");

        var result = await Save(New(Tomorrow10h.AddMinutes(10), otherDoctor));

        Assert.False(result.Success);
        Assert.Contains("paciente", result.Error);
    }

    [Fact]
    public async Task Editing_an_appointment_does_not_conflict_with_itself()
    {
        var existing = _db.AddConsulta(_doctor, _patient, Tomorrow10h);

        var result = await Save(new Consulta { Id = existing.Id, Date = Tomorrow10h.AddMinutes(10), DoctorId = _doctor.Id, PatientId = _patient.Id });

        Assert.True(result.Success, result.Error);
    }

    [Fact]
    public async Task Limits_a_doctor_to_two_appointments_per_day()
    {
        _db.AddConsulta(_doctor, _db.AddPatient("Paciente Um"), Tomorrow10h.AddHours(-2));
        _db.AddConsulta(_doctor, _db.AddPatient("Paciente Dois"), Tomorrow10h);

        var third = await Save(New(Tomorrow10h.AddHours(4)));
        var nextDay = await Save(New(Tomorrow10h.AddDays(1)));

        Assert.False(third.Success);
        Assert.Contains("2 consultas", third.Error);
        Assert.True(nextDay.Success, nextDay.Error);
    }

    [Fact]
    public async Task Same_day_of_another_month_does_not_count_towards_the_daily_limit()
    {
        // Regression: the old check compared only Date.Day (2 June == 2 July).
        _db.AddConsulta(_doctor, _db.AddPatient("Paciente Um"), Tomorrow10h.AddMonths(1));
        _db.AddConsulta(_doctor, _db.AddPatient("Paciente Dois"), Tomorrow10h.AddMonths(1).AddHours(2));

        var result = await Save(New(Tomorrow10h));

        Assert.True(result.Success, result.Error);
    }

    [Fact]
    public async Task Rejects_unknown_doctor_patient_or_appointment()
    {
        Assert.False((await Save(new Consulta { Date = Tomorrow10h, DoctorId = 999, PatientId = _patient.Id })).Success);
        Assert.False((await Save(new Consulta { Date = Tomorrow10h, DoctorId = _doctor.Id, PatientId = 999 })).Success);
        Assert.False((await Save(new Consulta { Id = 999, Date = Tomorrow10h, DoctorId = _doctor.Id, PatientId = _patient.Id })).Success);
        Assert.Equal(0, StoredCount());
    }

    public void Dispose() => _db.Dispose();
}
