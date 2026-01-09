using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.MVC.Models.Account
{
    public class Account
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("User Name")]
        [StringLength(100, ErrorMessage = "{0} must be between {2} to {1} characters", MinimumLength = 3)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("Password")]
        [DataType(DataType.Password)]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Password must be at least 8 characters long, including at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string Password { get; set; }
        public DateTime Updated_At { get; set; }
        public DateTime Created_At { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("Email")]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Enter a valid email address with a proper local part, an '@' symbol, a domain name, and a valid extension.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter {0}")]
        [DisplayName("Mobile number")]
        [RegularExpression("^[+]?[0-9]{10,15}$\r\n", ErrorMessage = "Please enter a valid mobile number with 10 to 15 digits, optionally starting with a '+' for international format.")]
        public string Mobile { get; set; }
        public int Is_Active { get; set; }
    }
}
