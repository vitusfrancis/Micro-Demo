using Microsoft.AspNetCore.Mvc;

namespace user_service.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
