using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.MVC.Models.Expense
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Currency")]
        public int Currency_Id { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Title")]
        [StringLength(100, ErrorMessage = "{0} must be between {2} to {1} characters", MinimumLength = 3)]
        public string Title { get; set; }

        public IFormFile Icon { get; set; }
        public DateTime Updated_At { get; set; }
        public DateTime Created_At { get; set; }
        public int Is_Active { get; set; }

        public List<Currency> CurrencyList { get; set; }
    }

    public class Currency
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Currency_Type { get; set; }
        public string Updated_At { get; set; }
        public string Created_At { get; set; }
        public int Is_Active { get; set; }
    }
}
