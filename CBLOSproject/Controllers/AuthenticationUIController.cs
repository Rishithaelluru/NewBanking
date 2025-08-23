using Microsoft.AspNetCore.Mvc;

namespace CBLOSproject.Controllers
{
    public class AuthenticationUIController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
