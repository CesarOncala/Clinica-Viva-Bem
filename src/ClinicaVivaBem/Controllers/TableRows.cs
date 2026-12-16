using ClinicaVivaBem.Models;

namespace ClinicaVivaBem.Controllers;

/// <summary>Builds the array rows consumed by the DataTables listings (<c>{ aaData: [...] }</c>).</summary>
internal static class TableRows
{
    private const string DateFormat = "dd/MM/yyyy HH:mm:ss";

    public static object[] From(Doctor o) =>
    [
        o.Id, o.Name, o.Phone, o.Especialidade.ToString(), o.DateCreate.ToString(DateFormat), Actions(o.Id)
    ];

    public static object[] From(Patient o) =>
    [
        o.Id, o.Name, o.Address, o.BirthDay.ToString("dd/MM/yyyy"), o.PhoneNumber, o.DateCreate.ToString(DateFormat), Actions(o.Id)
    ];

    public static object[] From(Consulta o) =>
    [
        o.Id, o.Patient?.Name ?? string.Empty, o.Doctor?.Name ?? string.Empty,
        o.Date.ToString(DateFormat), o.DateCreate.ToString(DateFormat), Actions(o.Id)
    ];

    private static string Actions(int id) =>
        $"<button data-id='{id}' class='btn btn-primary btnEdit'> Edit </button>" +
        $"<button data-id='{id}' class='btn btn-danger btnDelete'> Delete </button>";
}
