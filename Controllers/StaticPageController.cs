using Microsoft.AspNetCore.Mvc;

namespace projectAsp.Controllers
{
    public class StaticPageController : Controller
    {
        public IActionResult About()
        {
            return View("~/Views/Home/About.cshtml");
        }

        public IActionResult Contact()
        {
            return View("~/Views/Home/Contact.cshtml");
        }

        public IActionResult FAQ()
        {
            return View("~/Views/Home/FAQ.cshtml");
        }

        public IActionResult Index()
        {
            return View("~/Views/Home/Index.cshtml");
        }

    }
}
