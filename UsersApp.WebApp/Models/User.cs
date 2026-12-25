namespace UsersApp.WebApp.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public DateTime? LastLogin { get; set; }

        public string PasswordHash { get; set; }

        public bool IsVerified { get; set; }

        public bool IsBlocked { get; set; }

        public User(int id, string name, string email, DateTime lastLogin, string passwordHash, bool isVerified, bool isBlocked)
            : this(name, email)
        {
            Id = id;
            LastLogin = lastLogin;
            PasswordHash = passwordHash;
            IsVerified = isVerified;
            IsBlocked = isBlocked;
        }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
            PasswordHash = string.Empty;
        }

        public override bool Equals(object? obj)
        {
            return obj is User user &&
                   Id == user.Id &&
                   Email == user.Email &&
                   LastLogin == user.LastLogin &&
                   PasswordHash == user.PasswordHash &&
                   IsVerified == user.IsVerified &&
                   IsBlocked == user.IsBlocked &&
                   Name == user.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email);
        }
    }
}
