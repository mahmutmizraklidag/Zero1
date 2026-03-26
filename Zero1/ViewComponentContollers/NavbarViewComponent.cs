using Microsoft.AspNetCore.Mvc;

namespace Zero1.ViewComponentContollers
{
    public class NavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
