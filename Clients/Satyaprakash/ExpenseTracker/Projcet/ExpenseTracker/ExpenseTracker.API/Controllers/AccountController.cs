using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
