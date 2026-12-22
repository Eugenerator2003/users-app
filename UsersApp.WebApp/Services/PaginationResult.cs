namespace UsersApp.WebApp.Services
{
    public record struct PaginationResult<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalItems)
    {
    }
}
