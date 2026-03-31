using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Zero1.Data;
using Zero1.Models;

namespace Zero1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DatabaseContext _context;
        public HomeController(ILogger<HomeController> logger, DatabaseContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var referenceModel = _context.References.ToList();
            var sliders = _context.Sliders.Where(x=>x.Language.ToString()=="En").ToList();
            var projects = _context.Projects.Where(x => x.Language.ToString() == "En").ToList();
            var knowHows = _context.KnowHows.Where(x => x.Language.ToString() == "En").ToList();  
            var about = _context.Abouts.Where(x => x.Language.ToString() == "En").FirstOrDefault();
            var model = new HomepageVm
            {
                References = referenceModel,
                Sliders = sliders,
                Projects = projects,
                KnowHows = knowHows,
                about = about
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
