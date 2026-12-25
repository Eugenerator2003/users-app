using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace UsersApp.WebApp.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage = "Enter name")]
        public string Name { get; set; }

        [DisplayName("Email")]
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DisplayName("Last login time")]
        public DateTime? LastLogin { get; set; }

        [DisplayName("Is verified")]
        public bool IsVerified { get; set; }

        [DisplayName("Is blocked")]
        public bool IsBlocked { get; set; }

        [DisplayName("Status")]
        public string Status
        {
            get
            {
                if (IsBlocked)
                {
                    return "Blocked";
                }
                if (IsVerified)
                {
                    return "Active";
                }
                else
                {
                    return "Unverified";
                }
            }
        }

        public UserViewModel()
        {
            Name = string.Empty;
            Email = string.Empty;
        }
    }
}
