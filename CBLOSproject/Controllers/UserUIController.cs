using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers
{
    public class UserUIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
