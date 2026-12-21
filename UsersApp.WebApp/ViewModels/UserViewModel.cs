namespace UsersApp.WebApp.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public DateTime LastLogin { get; set; }

        public bool IsVerified { get; set; }

        public bool IsBlocked { get; set; }

        public UserViewModel()
        {
            Name = string.Empty;
            Email = string.Empty;
        }
    }
}
