using System.ComponentModel.DataAnnotations;

namespace UsersApp.WebApp.ViewModels.Account
{
    public class VerifyForgotPasswordViewModel
    {
        [Required]
        public string Token { get; set; }

        public bool IsBroken { get; set; }

        public VerifyForgotPasswordViewModel()
        {
            Token = string.Empty;
        }
    }
}
