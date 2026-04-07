using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zero1.Data;
using Zero1.Models;

namespace Zero1.Areas.tr.Controllers
{
    [Area("tr")]
    public class TrHomeController : Controller
    {
        private readonly DatabaseContext _context;

        public TrHomeController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("tr")]
        public IActionResult Index()
        {
            var referenceModel = _context.References.ToList();
            var sliders = _context.Sliders.Where(x => x.Language.ToString() == "Tr").ToList();
            var projects = _context.Projects.Where(x => x.Language.ToString() == "Tr").ToList();
            var knowHows = _context.KnowHows.Where(x => x.Language.ToString() == "Tr").ToList();
            var about = _context.Abouts.Where(x => x.Language.ToString() == "Tr").FirstOrDefault();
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
    }
}
