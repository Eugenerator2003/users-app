using MySql.Data.MySqlClient;

namespace UsersApp.WebApp.Services
{
    public class MySqlUniqueValueExceltionVerifier : IUniqueValueExceptionVerifier
    {
        public bool Verify(Exception? ex)
        {
            return ex is MySqlException mySqlException && mySqlException.Number == 1062;
        }
    }
}
