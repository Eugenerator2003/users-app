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

        public AccountService(ApplicationDbContext db, PasswordHasher<User> hasher, IEmailVerifier verifier)
        {
            this.db = db;
            this.hasher = hasher;
            this.verifier = verifier;
        }

        public bool RegisterUser(string name, string email, string password)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(email);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(password);
            var user = new User(name, email);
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
    }
}
