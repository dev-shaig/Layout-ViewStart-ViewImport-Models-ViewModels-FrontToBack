using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Intro.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
