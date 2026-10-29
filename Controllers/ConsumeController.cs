using Microsoft.AspNetCore.Mvc;

namespace WebAPI_EFCore_CodeFirst_Jquery.Controllers
{
    public class ConsumeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
