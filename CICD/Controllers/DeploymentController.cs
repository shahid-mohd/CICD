using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    public class DeploymentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
