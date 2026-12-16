namespace ClinicaVivaBem.Services;

public sealed record AppointmentResult(bool Success, string? Error = null)
{
    public static AppointmentResult Ok() => new(true);

    public static AppointmentResult Fail(string error) => new(false, error);
}
