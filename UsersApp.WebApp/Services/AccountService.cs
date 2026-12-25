using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Data.Common;
using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class AccountService
    {
        private readonly ApplicationDbContext db;

        private readonly PasswordHasher<User> hasher;

        private readonly IEmailVerifier verifier;

        private readonly IUniqueValueExceptionVerifier exceptionVerifier;

        public AccountService(ApplicationDbContext db, PasswordHasher<User> hasher, IEmailVerifier verifier, IUniqueValueExceptionVerifier exceptionVerifier)
        {
            this.db = db;
            this.hasher = hasher;
            this.verifier = verifier;
            this.exceptionVerifier = exceptionVerifier;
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
            catch (DbUpdateException ex) when (exceptionVerifier.Verify(ex.InnerException))
            {
                return false;
            }
            verifier.SendVerificationEmailAsync(user);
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

        public User? GetUserById(int id)
        {
            return db.Users.FirstOrDefault(u => u.Id == id);
        }

        public bool UpdateAccount(int userId, string email, string name)
        {
            var user = db.Users.First(u => u.Id == userId);
            var emailChanged = user.Email != email;
            user.Email = email;
            user.Name = name;
            user.IsVerified = false;
            try
            {
                db.SaveChanges();
                if (emailChanged)
                {
                    verifier.SendVerificationEmailAsync(user);
                }
            }
            catch (DbUpdateException)
            {
                return false;
            }
            return true;
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = GetUserById(userId);
            if (user is not null && hasher.VerifyHashedPassword(user, user.PasswordHash, oldPassword) != PasswordVerificationResult.Failed)
            {
                user.PasswordHash = hasher.HashPassword(user, newPassword);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public void SendForgotPasswordMessage(string email)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email.ToLower());
            if (user is not null)
            {
                verifier.SendForgotPasswordEmailAsync(user);
            }
        }

        public bool Verify(string token)
        {
            return verifier.VerifyUserAccount(token);
        }

        public User? VerifyUserWithForgottenPassword(string token)
        {
            return verifier.VerifyForgotPassword(token);
        }

        public bool ResetPassword(int userId, string newPassword, string token)
        {
            var result = false;
            var isRedeem = verifier.RedeemForgotPassword(token);
            var user = GetUserById(userId);
            if (isRedeem && user is not null)
            {
                user.PasswordHash = hasher.HashPassword(user, newPassword);
                db.SaveChanges();
                result = true;
            }
            return result;
        }
    }
}
