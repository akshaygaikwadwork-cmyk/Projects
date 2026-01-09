using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ExpenseTracker.MVC.Models.Account
{
    public class Login
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("User Id")]
        public string User_Id { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Password must be at least 8 characters long, including at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string Password { get; set; }
        public DateTime Login_At { get; set; }
        public DateTime Logout_At{ get; set; }
    }
}
