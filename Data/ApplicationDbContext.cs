using Microsoft.EntityFrameworkCore;
using MovieApplication.Models;

namespace MovieApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }

        public DbSet<Customer> Customers { get; set; }
        

        public DbSet<Membershipstype> Membershipstypes { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.HasDefaultSchema("dbo");

            // Configure the relationship between Movie and Genre
            modelBuilder.Entity<Movie>()
            .ToTable("T_Movie");




            modelBuilder.Entity<Genre>()
            .ToTable("T_Genre");


            modelBuilder.Entity<Customer>()
            .ToTable("T_Customer");


            modelBuilder.Entity<Membershipstype>()
                .ToTable("T_Membershipstype");




        }
    }
    }
