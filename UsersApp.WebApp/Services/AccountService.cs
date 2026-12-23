using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class AccountService
    {
        private readonly ApplicationDbContext db;

        private readonly PasswordHasher<User> hasher;

        private readonly IEmailVerifier verifier;

        private readonly BlockedIdCollection blocked;

        public AccountService(ApplicationDbContext db, PasswordHasher<User> hasher, IEmailVerifier verifier, BlockedIdCollection blocked)
        {
            this.db = db;
            this.hasher = hasher;
            this.verifier = verifier;
            this.blocked = blocked;
        }

        public bool RegisterUser(string name, string email, string password)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(email);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(password);
            var user = new User(name, email.ToLower());
            user.PasswordHash = hasher.HashPassword(user, password);
            try
            {
                db.Users.Add(user);
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return false;
            }
            verifier.SendEmailAsync(user);
            return true;
        }

        public User? Login(string email, string password)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(email);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(password);
            email = email.ToLower();
            var user = db.Users.FirstOrDefault(u => u.Email == email);
            if (user is not null)
            {
                if (hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
                {
                    user = null;
                }
                else
                {
                    user.LastLogin = DateTime.Now;
                    db.SaveChanges();
                }
            }
            return user;
        }
    }
}
