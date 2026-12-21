namespace UsersApp.WebApp.ViewModels
{
    public class IndexViewModel
    {
        public IEnumerable<UserViewModel> PageUsers { get; set; }

        public PaginationViewModel Pagination { get; set; }
        
        public IndexViewModel()
        {
            PageUsers = Array.Empty<UserViewModel>();
            Pagination = new PaginationViewModel(0, 0, 0);
        }
    }
}
