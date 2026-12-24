namespace UsersApp.WebApp.Models
{
    public class VerificationToken : UserToken
    {
        public VerificationToken()
        {
        }

        public VerificationToken(int id, int userId, Guid token, DateTime creationTime) : base(id, userId, token, creationTime)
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
