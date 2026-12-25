namespace UsersApp.WebApp.Services
{
    public interface IUniqueValueExceptionVerifier
    {
        bool Verify(Exception? ex);
    }
}
