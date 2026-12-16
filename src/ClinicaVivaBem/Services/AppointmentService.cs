using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;

namespace ClinicaVivaBem.Services;

/// <summary>
/// Appointment (consulta) scheduling rules:
/// <list type="number">
/// <item>The doctor and the patient must exist.</item>
/// <item>An appointment cannot be created, or moved, to a date/time that is not in the future.</item>
/// <item>Each appointment takes a <see cref="SlotDuration"/> slot: a doctor cannot have two overlapping appointments.</item>
/// <item>A patient cannot have two overlapping appointments either.</item>
/// <item>A doctor takes at most <see cref="MaxAppointmentsPerDoctorPerDay"/> appointments per day.</item>
/// </list>
/// </summary>
public class AppointmentService(
    IConsultaRepository consultas,
    IDoctorRepository doctors,
    IPatientRepository patients,
    TimeProvider clock) : IAppointmentService
{
    public static readonly TimeSpan SlotDuration = TimeSpan.FromMinutes(30);

    public const int MaxAppointmentsPerDoctorPerDay = 2;

    public async Task<AppointmentResult> Save(Consulta consulta)
    {
        Consulta? existing = null;
        if (consulta.Id != 0)
        {
            existing = await consultas.GetById(consulta.Id);
            if (existing is null)
                return AppointmentResult.Fail("Consulta não encontrada.");
        }

        // Editing other fields of an appointment keeps working once its date has passed;
        // only new dates have to be in the future.
        var dateChanged = existing is null || existing.Date != consulta.Date;
        if (dateChanged && consulta.Date <= clock.GetLocalNow().DateTime)
            return AppointmentResult.Fail("Não é possível agendar uma consulta no passado.");

        if (await doctors.GetById(consulta.DoctorId) is null)
            return AppointmentResult.Fail("Médico não encontrado.");

        if (await patients.GetById(consulta.PatientId) is null)
            return AppointmentResult.Fail("Paciente não encontrado.");

        var id = consulta.Id;
        var slotStart = consulta.Date - SlotDuration;
        var slotEnd = consulta.Date + SlotDuration;

        var doctorOverlap = await consultas.GetByFilter(o =>
            o.Id != id && o.DoctorId == consulta.DoctorId && o.Date > slotStart && o.Date < slotEnd);
        if (doctorOverlap.Count > 0)
            return AppointmentResult.Fail("O médico já possui uma consulta neste horário.");

        var patientOverlap = await consultas.GetByFilter(o =>
            o.Id != id && o.PatientId == consulta.PatientId && o.Date > slotStart && o.Date < slotEnd);
        if (patientOverlap.Count > 0)
            return AppointmentResult.Fail("O paciente já possui uma consulta neste horário.");

        var dayStart = consulta.Date.Date;
        var dayEnd = dayStart.AddDays(1);
        var sameDay = await consultas.GetByFilter(o =>
            o.Id != id && o.DoctorId == consulta.DoctorId && o.Date >= dayStart && o.Date < dayEnd);
        if (sameDay.Count >= MaxAppointmentsPerDoctorPerDay)
            return AppointmentResult.Fail($"O médico já possui {MaxAppointmentsPerDoctorPerDay} consultas neste dia.");

        return await consultas.Save(consulta)
            ? AppointmentResult.Ok()
            : AppointmentResult.Fail("Não foi possível salvar a consulta.");
    }
}
