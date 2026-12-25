using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace UsersApp.WebApp.ViewModels.Account
{
    public class LoginViewModel
    {
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Enter password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string StatusMessage { get; set; }

        public bool IsSuccces { get; set; }

        public LoginViewModel()
        {
            Email = string.Empty;
            Password = string.Empty;
            StatusMessage = string.Empty;
            IsSuccces = true;
        }
    }
}
