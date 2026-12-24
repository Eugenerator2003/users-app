namespace UsersApp.WebApp.Models
{
    public class ForgotPasswordToken : UserToken
    {
        public ForgotPasswordToken()
        {
        }

        public ForgotPasswordToken(int id, int userId, Guid token, DateTime creationTime) : base(id, userId, token, creationTime)
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is ForgotPasswordToken token &&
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
