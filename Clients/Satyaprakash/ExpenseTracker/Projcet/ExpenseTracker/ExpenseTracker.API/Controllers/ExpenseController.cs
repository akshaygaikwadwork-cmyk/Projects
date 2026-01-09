using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    public class ExpenseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
