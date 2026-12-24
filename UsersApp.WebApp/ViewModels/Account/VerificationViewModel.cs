using System.ComponentModel.DataAnnotations;

namespace UsersApp.WebApp.ViewModels.Account
{
    public class VerificationViewModel
    {
        [Required]
        public string Token { get; set; }

        public bool IsBroken { get; set; }

        public VerificationViewModel()
        {
            Token = string.Empty;
        }
    }
}
