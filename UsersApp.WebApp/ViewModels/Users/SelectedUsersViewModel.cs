namespace UsersApp.WebApp.ViewModels.Users
{
    public class SelectedUsersViewModel
    {
        public List<int> Ids { get; set; }

        public SelectedUsersViewModel()
        {
            Ids = new List<int>();
        }
    }
}
