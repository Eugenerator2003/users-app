using System.ComponentModel.DataAnnotations;

namespace UsersApp.WebApp.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        [Display(Name = "Password")]
        [Required(ErrorMessage = "Enter new password")]
        [DataType(DataType.Password)]
        [MinLength(1, ErrorMessage = "Password must contain at least 1 character")]
        public string NewPassword { get; set; }

        [Display(Name = "Confirm password")]
        [Required(ErrorMessage = "Confirm password")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Entered passwords don't match")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string Token { get; set; }

        [Required]
        public int UserId { get; set; }

        public string StatusMessage { get; set; }

        public ResetPasswordViewModel()
        {
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            StatusMessage = string.Empty;
            Token = string.Empty;
        }
    }
}
