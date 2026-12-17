using Domain.Models;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class AppDbContext:DbContext
    {
        public DbSet<Bike> Bikes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<BikeCategory> BikeCategories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bike>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Bike_Status_Allowed",
                    $"\"Status\" IN ({(int)Status.Avaliable}, {(int)Status.Rented}, {(int)Status.Maintenance})"
                    ));
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Employee_Status_Allowed",
                    $"\"Status\" IN ({(int)Status.Active}, {(int)Status.InActive})"
                    ));
            });
        }
    }
}
