namespace UsersApp.WebApp.ViewModels.Users
{
    public class IndexViewModel
    {
        public List<UserViewModel> PageUsers { get; set; }

        public PaginationViewModel Pagination { get; set; }
        
        public IndexViewModel()
        {
            PageUsers = new List<UserViewModel>();
            Pagination = new PaginationViewModel(1, 0, 0);
        }
    }
}
