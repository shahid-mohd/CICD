using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
