using System.ComponentModel.DataAnnotations;

namespace UsersApp.WebApp.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {
        [Display(Name = "Your email")]
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public ForgotPasswordViewModel()
        {
            Email = string.Empty;
        }
    }
}
