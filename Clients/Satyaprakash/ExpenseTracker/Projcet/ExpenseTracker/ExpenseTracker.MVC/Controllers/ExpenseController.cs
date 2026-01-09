using ExpenseTracker.MVC.Models.Expense;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.MVC.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly ILogger<ExpenseController> _logger;

        public ExpenseController(ILogger<ExpenseController> logger)
        {
            _logger = logger;
        }

        #region Dashboard

        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        #endregion

        #region Category


        [HttpGet]
        public IActionResult Category()
        {
            Category category = new Category();

            //For Insert -
            if (category.Id > 0)
            {

            }
            //For Update -
            else
            {

            }
            //obj.CurrencyList = ;
            return View(category);
        }

        [HttpPost]
        public IActionResult Category(Category category)
        {
            if (ModelState.IsValid)
            {
                //For Insert -
                if (category.Id > 0)
                {

                }
                //For Update -
                else
                {

                }
            }
            return View(category);
        }

        #endregion

        #region Transactions

        [HttpGet]
        public IActionResult Transactions()
        {
            Transaction transaction = new Transaction();
            //For Insert -
            if (transaction.Id > 0)
            {

            }
            //For Update -
            else
            {

            }
            //obj.CurrencyList = ;
            return View(transaction);
        }

        [HttpPost]
        public IActionResult Transactions(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                //For Insert -
                if (transaction.Id > 0)
                {

                }
                //For Update -
                else
                {

                }
            }
            return View(transaction);
        }

        #endregion

        #region Private Method


        #endregion

    }
}
