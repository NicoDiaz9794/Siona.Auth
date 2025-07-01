using Microsoft.EntityFrameworkCore;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users table
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.AzureId).IsRequired().HasMaxLength(250);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(125);
                entity.Property(e => e.UserSurname).IsRequired().HasMaxLength(125);
                entity.Property(e => e.UserEmail).IsRequired().HasMaxLength(250);
                entity.HasIndex(e => e.UserEmail).IsUnique();
                entity.Property(e => e.UserJobTitle).HasMaxLength(100);
                entity.Property(e => e.UserDepartment).HasMaxLength(100);
                entity.Property(e => e.UserActive).HasDefaultValue(true);
                entity.Property(e => e.UserCreationDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.UserTimestamp).IsRowVersion();
            });

            // UserSessions table
            modelBuilder.Entity<UserSession>(entity =>
            {
                entity.ToTable("User_Sessions");
                entity.HasKey(e => e.SessionId);
                entity.Property(e => e.SessionToken).HasMaxLength(255);
                entity.Property(e => e.SessionIp).HasMaxLength(45);
                entity.Property(e => e.SessionDeviceInfo).HasMaxLength(45);
                entity.Property(e => e.SessionCreationDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.SessionTimestamp).IsRowVersion();

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Sessions)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
