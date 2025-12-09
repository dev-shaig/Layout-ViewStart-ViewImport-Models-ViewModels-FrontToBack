using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Intro.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Services()
        {
            return View();
        }
    }
}
