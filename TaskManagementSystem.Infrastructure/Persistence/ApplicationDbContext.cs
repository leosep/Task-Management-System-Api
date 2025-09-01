using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Domain.Entities;
using Task = TaskManagementSystem.Domain.Entities.Task;

namespace TaskManagementSystem.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Task>()
                .Property(t => t.Title)
                .HasColumnType("TEXT");

            modelBuilder.Entity<Task>()
                .Property(t => t.Description)
                .HasColumnType("TEXT");

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasColumnType("TEXT");

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .HasColumnType("TEXT");
        }
    }
}
