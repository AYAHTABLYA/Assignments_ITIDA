using Microsoft.EntityFrameworkCore;
using Task1.Configurations;
using Task1.Models;
namespace Task1.Data
{
    public class ApplicationDbContext : DbContext
    {       public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity => {

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

            } 
            );

          
           modelBuilder.ApplyConfiguration(new TaskItemConfiguration());
            base.OnModelCreating(modelBuilder);
        }



    }
}
