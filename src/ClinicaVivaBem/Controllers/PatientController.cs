using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVivaBem.Controllers;

public class PatientController(IPatientRepository patients) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Title = "Patient";
        return View();
    }

    [HttpPost]
    public IActionResult GetRegisterModal(string modalChose = "")
        => modalChose == "Patient" ? PartialView("_PatientEdit") : NotFound();

    [HttpPost]
    public async Task<IActionResult> AddPatient([FromForm] Patient patient)
    {
        if (!ModelState.IsValid || !await patients.Save(patient))
            return BadRequest();

        return RedirectToAction(nameof(Index));
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePatient(int id)
    {
        var entity = await patients.GetById(id);
        return entity is null ? NotFound() : PartialView("_PatientEdit", entity);
    }

    [HttpDelete]
    public async Task<IActionResult> RemovePatient(int id)
        => await patients.Delete(id) ? Ok() : NotFound();

    [HttpGet]
    public async Task<IActionResult> List()
        => Json(new { aaData = (await patients.GetAll()).Select(TableRows.From) });
}
