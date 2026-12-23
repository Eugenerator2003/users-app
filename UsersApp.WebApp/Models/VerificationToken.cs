namespace UsersApp.WebApp.Models
{
    public class VerificationToken
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public Guid Token { get; set; }

        public DateTime Expires { get; set; }

        public User? User { get; set; }

        public VerificationToken(int id, int userId, Guid token, DateTime creationTime)
        {
            Id = id;
            UserId = userId;
            Token = token;
            Expires = creationTime;
        }

        public VerificationToken()
        {
            
        }

        public override bool Equals(object? obj)
        {
            return obj is VerificationToken token &&
                   Id == token.Id &&
                   UserId == token.UserId &&
                   Token == token.Token &&
                   Expires == token.Expires &&
                   EqualityComparer<User?>.Default.Equals(User, token.User);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, UserId, Token, Expires, User);
        }
    }
}
