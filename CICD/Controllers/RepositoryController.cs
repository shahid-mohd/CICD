using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    public class RepositoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
