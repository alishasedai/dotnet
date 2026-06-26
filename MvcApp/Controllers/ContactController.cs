using Microsoft.AspNetCore.Mvc;

namespace MvcApp.Controllers
{
    public class ContactController : Controller
    {
        // GET: ContactController
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult StudentContact()
        {
            return View();
        }


    }
}
