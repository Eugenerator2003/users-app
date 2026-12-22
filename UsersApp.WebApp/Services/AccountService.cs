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

        public PaginationResult<User> GetUsersByPage(int page, int pageSize)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(page);
            ArgumentOutOfRangeException.ThrowIfNegative(pageSize);
            if (page == 0)
            {
                page = 1;
            }
            IQueryable<User> users = db
                .Users
                .OrderByDescending(u => u.LastLogin)
                .ThenByDescending(u => u.Name);
            var total = users.Count();
            users = users
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
            return new PaginationResult<User>(users.ToArray(), page, pageSize, total);
        }

        public void BlockById(int id)
        {
            GetUser(id)?.IsBlocked = true;
            db.SaveChanges();
        }

        public void BlockById(IEnumerable<int> ids)
        {
            foreach (var u in GetUsers(ids))
            {
                u.IsBlocked = true;
            }
            db.SaveChanges();
        }

        public void UnblockById(int id)
        {
            GetUser(id)?.IsBlocked = false;
            db.SaveChanges();
            blocked.Unblock(id.ToString());
        }

        public void UnblockById(IEnumerable<int> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);
            var users = new List<User>();
            foreach (var u in GetUsers(ids))
            {
                u.IsBlocked = false;
                users.Add(u);
            }
            db.SaveChanges();
            foreach(var u in users)
            {
                blocked.Unblock(u.Id.ToString());
            }
        }

        public void DeleteById(int id)
        {
            var user = GetUser(id);
            if (user != null)
            {
                db.Users.Remove(user);
            }
        }

        public void DeleteById(IEnumerable<int> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);
            foreach (var u in GetUsers(ids))
            {
                db.Users.Remove(u);
            }
            db.SaveChanges();
        }

        public void DeleteUnverified()
        {
            foreach(var u in db.Users.Where(u => !u.IsVerified))
            {
                db.Users.Remove(u);
            }
            db.SaveChanges();
        }

        public User? GetUserById(int id)
        {
            return GetUser(id);
        }

        private User? GetUser(int id)
        {
            return db.Users.FirstOrDefault(u => u.Id == id);
        }

        private IQueryable<User> GetUsers(IEnumerable<int> ids)
        {
            return db.Users.Where(u => ids.Contains(u.Id));
        }
    }
}
