using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using CBLOSproject.Models; // Or the correct namespace for your DTO
using CBLOSproject.DTO;
namespace CBLOSproject.Controllers
{
    public class LoanApplicationUIController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Loan()
        {
            return View();
        }

        public IActionResult Form()
        {
            return View();
        }

        public IActionResult UserDetails()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetUserDetails()
        {
            
            var applications = new List<LoanApplicationDetailsDto>();

            

            return Json(applications);
        }

        public IActionResult Document()
        {

            return View();
        }

    }
}