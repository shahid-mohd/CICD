using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    public class PipelineController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
