using Microsoft.AspNetCore.Mvc;

namespace Zero1.ViewComponentContollers
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
