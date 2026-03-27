using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zero1.Areas.Admin.Models;
using Zero1.Data;
using Zero1.Entities;

namespace Zero1.Areas.Admin.Controllers
{
    [Area("Admin"),Authorize]
    [Route("Admin")]
    public class MainController : Controller
    {
        private readonly DatabaseContext _context;

        public MainController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("Dashboard")]
        [HttpGet("Home")]
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                SliderCount = await _context.Set<Slider>().CountAsync(),
                AboutCount = await _context.Set<About>().CountAsync(),
                ReferencesCount = await _context.Set<References>().CountAsync(),
                KnowHowCount = await _context.Set<KnowHow>().CountAsync(),
                DivisionCount = await _context.Set<Division>().CountAsync(),
                ProjectCount = await _context.Set<Project>().CountAsync(),
                ProjectPhotoCount = await _context.Set<ProjectPhoto>().CountAsync(),
                SiteSettingCount = await _context.Set<SiteSetting>().CountAsync(),
                UserCount = await _context.Set<User>().CountAsync(),

                RecentProjects = await _context.Set<Project>()
                    .OrderByDescending(x => x.Id)
                    .Take(6)
                    .Select(x => new DashboardRecentItem
                    {
                        Id = x.Id,
                        Title = x.Title,
                        SubTitle = x.Language.ToString(),
                        Url = $"/Admin/Projects"
                    })
                    .ToListAsync(),

                RecentDivisions = await _context.Set<Division>()
                    .OrderByDescending(x => x.Id)
                    .Take(6)
                    .Select(x => new DashboardRecentItem
                    {
                        Id = x.Id,
                        Title = x.Title,
                        SubTitle = x.Language.ToString(),
                        Url = $"/Admin/Divisions"
                    })
                    .ToListAsync(),

                RecentUsers = await _context.Set<User>()
                    .OrderByDescending(x => x.Id)
                    .Take(6)
                    .Select(x => new DashboardRecentItem
                    {
                        Id = x.Id,
                        Title = x.Username,
                        SubTitle = "Yönetici Kullanıcı",
                        Url = $"/Admin/Users"
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}