using Microsoft.EntityFrameworkCore;

namespace UsersApp.WebApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        
        public DbSet<VerificationToken> VerificationTokens { get; set; }

        public DbSet<ForgotPasswordToken> ForgotPasswordTokens { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name)
                      .HasColumnName("name");
                entity.Property(u => u.Email)
                      .HasColumnName("email");
                entity.Property(u => u.LastLogin)
                      .HasColumnName("last_login");
                entity.Property(u => u.PasswordHash)
                      .HasColumnName("password_hash");
                entity.Property(u => u.IsVerified)
                      .HasColumnName("is_verified");
                entity.Property(u => u.IsBlocked)
                      .HasColumnName("is_blocked");
            });

            modelBuilder.Entity<VerificationToken>(entity =>
            {
                entity.ToTable("verification_tokens");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Expires)
                      .HasColumnName("expires");
                entity.Property(u => u.Token)
                      .HasColumnName("Token")
                      .HasColumnType("binary(16)")
                      .HasConversion<byte[]>();
                entity.Property(u => u.UserId)
                      .HasColumnName("user_id");
                entity.HasOne(u => u.User)
                      .WithMany()
                      .HasForeignKey(u => u.UserId);
            });

            modelBuilder.Entity<ForgotPasswordToken>(entity =>
            {
                entity.ToTable("forgot_password_tokens");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Expires)
                      .HasColumnName("expires");
                entity.Property(u => u.Token)
                      .HasColumnName("Token")
                      .HasColumnType("binary(16)")
                      .HasConversion<byte[]>();
                entity.Property(u => u.UserId)
                      .HasColumnName("user_id");
                entity.HasOne(u => u.User)
                      .WithMany()
                      .HasForeignKey(u => u.UserId);
            });
        }
    }
}
