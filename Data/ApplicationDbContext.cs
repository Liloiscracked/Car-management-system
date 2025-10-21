using CarDealership.Models;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure Vehicle entity
            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Make).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Model).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Color).IsRequired().HasMaxLength(30);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.FuelType).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Transmission).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
            });

            // Configure Purchase entity
            modelBuilder.Entity<Purchase>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Notes).HasMaxLength(500);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Purchases)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Vehicle)
                    .WithMany(v => v.Purchases)
                    .HasForeignKey(e => e.VehicleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure OtpCode entity
            modelBuilder.Entity<OtpCode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(20);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed admin user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Email = "admin@dealership.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    FirstName = "Admin",
                    LastName = "User",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed sample vehicles
            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle
                {
                    Id = 1,
                    Make = "Toyota",
                    Model = "Camry",
                    Year = 2023,
                    Color = "Silver",
                    Price = 28000,
                    Mileage = 15000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Reliable sedan with excellent fuel economy",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 2,
                    Make = "Honda",
                    Model = "Civic",
                    Year = 2022,
                    Color = "Blue",
                    Price = 25000,
                    Mileage = 20000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Sporty compact car with great handling",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 3,
                    Make = "Tesla",
                    Model = "Model 3",
                    Year = 2023,
                    Color = "White",
                    Price = 45000,
                    Mileage = 5000,
                    FuelType = "Electric",
                    Transmission = "Automatic",
                    Description = "Electric vehicle with autopilot features",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 4,
                    Make = "BMW",
                    Model = "X5",
                    Year = 2022,
                    Color = "Black",
                    Price = 65000,
                    Mileage = 12000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Luxury SUV with premium features",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 5,
                    Make = "Ford",
                    Model = "F-150",
                    Year = 2023,
                    Color = "Red",
                    Price = 42000,
                    Mileage = 8000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Powerful pickup truck for work and play",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 6,
                    Make = "Audi",
                    Model = "A4",
                    Year = 2022,
                    Color = "Gray",
                    Price = 38000,
                    Mileage = 18000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Luxury sedan with advanced technology",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 7,
                    Make = "Nissan",
                    Model = "Altima",
                    Year = 2023,
                    Color = "White",
                    Price = 26000,
                    Mileage = 10000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Comfortable mid-size sedan",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 8,
                    Make = "Hyundai",
                    Model = "Elantra",
                    Year = 2022,
                    Color = "Silver",
                    Price = 22000,
                    Mileage = 25000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Affordable compact car with great warranty",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 9,
                    Make = "Chevrolet",
                    Model = "Equinox",
                    Year = 2023,
                    Color = "Blue",
                    Price = 30000,
                    Mileage = 7000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Versatile SUV for families",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Id = 10,
                    Make = "Mazda",
                    Model = "CX-5",
                    Year = 2022,
                    Color = "Black",
                    Price = 32000,
                    Mileage = 15000,
                    FuelType = "Gas",
                    Transmission = "Automatic",
                    Description = "Sporty crossover with excellent handling",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
