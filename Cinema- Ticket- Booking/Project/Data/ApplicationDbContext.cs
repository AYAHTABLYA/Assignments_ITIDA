
using Microsoft.EntityFrameworkCore;
using Project.Models;
namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Auditorium> Auditoriums { get; set; }
        public DbSet<ShowTime> ShowTimes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);




            modelBuilder.Entity<Movie>()
                .HasKey(m => m.Id);

            modelBuilder.Entity<Movie>()
            .HasMany(m => m.Shows)
            .WithOne(st => st.Movie)
            .HasForeignKey(st => st.MovieID);


            
          
            modelBuilder.Entity<Auditorium>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<Auditorium>()
             .HasMany(a => a.Show)
             .WithOne(st => st.Auditorium)
             .HasForeignKey(st => st.AuidtoriumID);


            modelBuilder.
                Entity<ShowTime>()
                .HasKey(st => st.Id);

            modelBuilder.Entity<ShowTime>()
             .HasMany(st => st.Bookings)
                .WithOne(b => b.ShowTime)
                .HasForeignKey(b => b.ShowTimeId);


            modelBuilder.Entity<Customer>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Bookings)
                .WithOne(c => c.Customer)
                .HasForeignKey(b => b.CustomerId);


             
            modelBuilder.Entity<Booking>()
               .HasKey(b => b.Id);
















        }
    }
}