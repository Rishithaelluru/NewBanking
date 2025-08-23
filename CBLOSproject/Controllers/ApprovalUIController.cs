using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers
{
    public class ApprovalUIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}