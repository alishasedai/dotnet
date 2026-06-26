using Microsoft.AspNetCore.Mvc;

namespace MvcApp.Controllers
{
    public class AboutController : Controller
    {
        // GET: AboutController
        public ActionResult Index()
        {
            return View();
        }
         public ActionResult News()
        {
            return View();
        }

    }
}
