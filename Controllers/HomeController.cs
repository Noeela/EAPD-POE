using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
