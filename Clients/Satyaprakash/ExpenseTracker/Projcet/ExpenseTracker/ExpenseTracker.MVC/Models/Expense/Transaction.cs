using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ExpenseTracker.MVC.Models.Expense
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Currency")]
        public int Currency_Id { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Category")]
        public int Category_Id { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Amount")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please select {0}")]
        [DisplayName("Comment")]
        [StringLength(500, ErrorMessage = "{0} cannot exceed 500 characters.")]
        public string Comment { get; set; }
        public DateTime Updated_At { get; set; }
        public DateTime Created_At { get; set; }
        public int Is_Active { get; set; }
    }
}
