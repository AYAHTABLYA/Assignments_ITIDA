using Microsoft.EntityFrameworkCore;
using Task1.Configurations;
using Task1.Models;
namespace Task1.Data
{
    public class ApplicationDbContext : DbContext
    {       public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<TaskApi> TasksApi { get; set; }
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity => {

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

            } 
            );

            modelBuilder.Entity<TaskApi>(entity => {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.IsCompleted).HasDefaultValue(false);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.DueDate);
                entity.Property(e => e.CreatedAt);  }
            );


                modelBuilder.ApplyConfiguration(new TaskItemConfiguration());
            base.OnModelCreating(modelBuilder);
        }



    }
}
