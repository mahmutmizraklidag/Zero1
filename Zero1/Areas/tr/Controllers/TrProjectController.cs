using Microsoft.AspNetCore.Mvc;

namespace Zero1.Areas.tr.Controllers
{
    [Area("tr")]
    public class TrProjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
