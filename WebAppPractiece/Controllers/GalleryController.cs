using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Intro.Controllers
{
    public class GalleryController : Controller
    {
        public IActionResult Gallery()
        {
            return View();
        }
    }
}
