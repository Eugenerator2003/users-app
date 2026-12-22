using System.ComponentModel;

namespace UsersApp.WebApp.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [DisplayName("Last login time")]
        public DateTime LastLogin { get; set; }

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
