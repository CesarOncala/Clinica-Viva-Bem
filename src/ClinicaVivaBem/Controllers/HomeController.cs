using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using ClinicaVivaBem.Repositories;

namespace ClinicaVivaBem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPatientRepository _patientService;

        public HomeController(ILogger<HomeController> logger, IPatientRepository patient)
        {
            _logger = logger;
            this._patientService = patient;
          
        }

        public IActionResult Index()
        {

              return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
