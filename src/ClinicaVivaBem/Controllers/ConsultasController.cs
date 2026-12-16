using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVivaBem.Controllers;

public class ConsultasController(
    IConsultaRepository consultas,
    IDoctorRepository doctors,
    IPatientRepository patients) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Title = "Consulta";
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GetModalEdit(int id = 0)
    {
        ViewBag.isEdit = false;
        if (id == 0)
            return PartialView("_EditConsulta");

        var entity = await consultas.GetById(id, nameof(Consulta.Doctor), nameof(Consulta.Patient));
        if (entity is null)
            return NotFound();

        ViewBag.isEdit = true;
        return PartialView("_EditConsulta", entity);
    }

    [HttpPost]
    public async Task<IActionResult> EditConsulta(Consulta consulta)
    {
        var sameDay = await consultas.GetByFilter(o =>
            o.Id != consulta.Id
            && o.DoctorId == consulta.DoctorId
            && o.Date.Date == consulta.Date.Date);

        if (sameDay.Count >= 2)
            return Json(new { success = false, message = "This Doctor have two consultations in this day!" });

        return Json(new { success = await consultas.Save(consulta) });
    }

    [HttpGet]
    public async Task<IActionResult> GetSelectOptions(string typeSearch, string? search = "")
    {
        IEnumerable<SelectOption>? results = typeSearch switch
        {
            "doctor" => (await doctors.SearchByName(search ?? string.Empty)).Select(o => new SelectOption(o.Id, o.Name)),
            "patient" => (await patients.SearchByName(search ?? string.Empty)).Select(o => new SelectOption(o.Id, o.Name)),
            _ => null,
        };

        return results is null ? NotFound() : Json(new { results });
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveConsulta(int id)
        => await consultas.Delete(id) ? Ok() : NotFound();

    [HttpGet]
    public async Task<IActionResult> List(ConsultationTableFilters filters)
        => Json(new { aaData = (await consultas.Search(filters)).Select(TableRows.From) });

    /// <summary>Select2 option (<c>{ id, text }</c>).</summary>
    private sealed record SelectOption(int Id, string Text);
}
