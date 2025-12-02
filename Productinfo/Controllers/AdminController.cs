using Microsoft.AspNetCore.Mvc;

namespace Productinfo.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
