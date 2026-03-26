using Microsoft.AspNetCore.Mvc;

namespace Zero1.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
