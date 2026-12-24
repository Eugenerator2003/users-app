namespace UsersApp.WebApp.Models
{
    public abstract class UserToken
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public Guid Token { get; set; }

        public DateTime Expires { get; set; }

        public User? User { get; set; }

        public UserToken(int id, int userId, Guid token, DateTime creationTime)
        {
            Id = id;
            UserId = userId;
            Token = token;
            Expires = creationTime;
        }

        public UserToken()
        {

        }
    }
}
