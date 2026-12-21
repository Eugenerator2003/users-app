namespace UsersApp.WebApp.ViewModels
{
    public class PaginationViewModel
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public PaginationViewModel(int page, int pageSize, int totalItems)
        {
            Page = page;
            PageSize = pageSize;
            TotalItems = totalItems;
        }

        public bool HasNextPage()
        {
            return PageSize * Page < TotalItems;
        }

        public bool HasPreviousPage()
        {
            return Page > 1;
        }
    }
}
