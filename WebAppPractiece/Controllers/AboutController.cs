using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Intro.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult About()
        {
            return View();
        }
    }
}
