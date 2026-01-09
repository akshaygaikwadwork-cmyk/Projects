using ExpenseTracker.MVC.Models.Expense;

namespace ExpenseTracker.MVC.PrivateMethods.Expense
{
    public class PM_Expense
    {
        #region DDL
        public List<Currency> GetCurrenciesList()
        {
            HttpClient client = new HttpClient();
            string url = "";
            var response = client.GetAsync(url);
            List<Currency> result = new List<Currency>();
            return result;
        }
        #endregion
    }
}
