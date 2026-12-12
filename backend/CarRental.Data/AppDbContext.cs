using CarRental.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(60);
            e.Property(c => c.DailyPrice).HasPrecision(10,2);
            e.HasIndex(c => c.Name).IsUnique();

            e.HasData(
                new Category { Id = 1, Name = "Οικονομικά", DailyPrice = 30m },
                new Category { Id = 2, Name = "Οικογενειακά", DailyPrice = 75m },
                new Category { Id = 3, Name = "SUV", DailyPrice = 95m },
                new Category { Id = 4, Name = "Πολυτελείας", DailyPrice = 180m });
        });

        modelBuilder.Entity<Car>(e =>
        {
            e.Property(c => c.Brand).IsRequired().HasMaxLength(50);
            e.Property(c => c.Model).IsRequired().HasMaxLength(50);
            e.Property(c => c.PlateNumber).IsRequired().HasMaxLength(12);
            e.Property(c => c.Transmission).IsRequired().HasMaxLength(30);
            e.Property(c => c.Fuel).IsRequired().HasMaxLength(30);
            e.HasIndex(c => c.PlateNumber).IsUnique();

            e.HasOne(c => c.Category)
                .WithMany(c => c.Cars)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            

            e.HasData(
                new Car { Id = 1, Brand = "Porsche", Model = "911 Carrera", PlateNumber = "IKA-1001", Year = 2023, Seats = 4, Transmission = "Αυτόματο", Fuel = "Βενζίνη", CategoryId = 4 },
                new Car { Id = 2, Brand = "BMW", Model = "320i", PlateNumber = "IKA-1002", Year = 2022, Seats = 5, Transmission = "Αυτόματο", Fuel = "Βενζίνη", CategoryId = 2 },
                new Car { Id = 3, Brand = "Mercedes", Model = "C 200", PlateNumber = "IKA-1003", Year = 2023, Seats = 5, Transmission = "Αυτόματο", Fuel = "Βενζίνη", CategoryId = 2 },
                new Car { Id = 4, Brand = "Toyota", Model = "Yaris", PlateNumber = "IKA-1004", Year = 2021, Seats = 5, Transmission = "Χειροκίνητο", Fuel = "Υβριδικό", CategoryId = 1 },
                new Car { Id = 5, Brand = "Audi", Model = "Q5", PlateNumber = "IKA-1005", Year = 2022, Seats = 5, Transmission = "Αυτόματο", Fuel = "Diesel", CategoryId = 3 },
                new Car { Id = 6, Brand = "Fiat", Model = "500", PlateNumber = "IKA-1006", Year = 2022, Seats = 4, Transmission = "Χειροκίνητο", Fuel = "Βενζίνη", CategoryId = 1 });
            
        });
    }
}