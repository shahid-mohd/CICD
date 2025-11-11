using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    public class BuildController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
