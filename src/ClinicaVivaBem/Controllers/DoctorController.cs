using ClinicaVivaBem.Enums;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicaVivaBem.Controllers;

public class DoctorController(IDoctorRepository doctors) : Controller
{
    public IActionResult Index()
    {
        ViewBag.Title = "Doctor";
        return View();
    }

    [HttpPost]
    public IActionResult GetRegisterModal(string modalName = "")
    {
        if (modalName != "Doctor")
            return NotFound();

        ViewBag.Especialidades = EspecialidadeOptions(selected: null);
        return PartialView("_DoctorEdit");
    }

    [HttpPost]
    public async Task<IActionResult> AddDoctor([FromForm] Doctor doctor)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false });

        return Json(new { success = await doctors.Save(doctor) });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateDoctor(int id)
    {
        var entity = await doctors.GetById(id);
        if (entity is null)
            return NotFound();

        ViewBag.Especialidades = EspecialidadeOptions(entity.Especialidade);
        return PartialView("_DoctorEdit", entity);
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveDoctor(int id)
        => await doctors.Delete(id) ? Ok() : NotFound();

    [HttpGet]
    public async Task<IActionResult> List()
        => Json(new { aaData = (await doctors.GetAll()).Select(TableRows.From) });

    private static List<SelectListItem> EspecialidadeOptions(Especialidade? selected) =>
        Enum.GetValues<Especialidade>()
            .Select(o => new SelectListItem
            {
                Text = o.ToString(),
                Value = ((int)o).ToString(),
                Selected = o == selected,
            })
            .ToList();
}
