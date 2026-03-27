using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;
using Zero1.Data;
using Zero1.Models;

namespace Zero1.Areas.admin.Controllers
{
    [Area("admin")]
    public class LoginController : Controller
    {
        private readonly DatabaseContext _context;

        public LoginController(DatabaseContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(LoginVm model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username && u.password == model.Password);
                    if (user is null)
                    {
                        ModelState.AddModelError("", "Giriş Başarısız! Kullanıcı Adı veya Şifrenizi Kontrol Ediniz");
                    }
                    else
                    {
                        var userClaim = new List<Claim>()
                        {
                            new Claim(ClaimTypes.NameIdentifier, model.Username),
                        };
                        var userIdentity = new ClaimsIdentity(userClaim, "Login");
                        ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(userIdentity);
                        await HttpContext.SignInAsync(claimsPrincipal);
                        return RedirectToAction("Index", "Main");
                    }
                }
                catch (Exception)
                {

                    ModelState.AddModelError("", "Hata Oluştu");
                }
            }
            return View(model);
        }
        public async Task<IActionResult> LogoutAsync()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index");
        }
    }
}
