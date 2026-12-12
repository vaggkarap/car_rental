using CarRental.Application.Services;
using CarRental.Data.Entities;
using CarRental.Data.Repositories;

namespace CaRental.Tests.Unit;

[Trait("Story", "SCRUM-36")]
public class CarServiceTests
{
    private class FakeCarRepository(params Car[] cars) : ICarRepository
    {
        public Task<List<Car>> GetActiveAsync(CancellationToken ct = default) =>
            Task.FromResult(cars.Where(c => c.IsActive).ToList());

        public Task<Car?> GetByIdAsync(int id,CancellationToken ct = default) =>
            Task.FromResult(cars.FirstOrDefault(c => c.Id == id && c.IsActive));

    }

    private static Car MakeCar(int id, string categoryName, decimal dailyPrice) => new()
    {
        Id = id,
        Brand = "Audi",
        Model = "Q5",
        PlateNumber = $"TST-{id}",
        Year = 2022,
        Seats = 5,
        Transmission = "Αυτόματο",
        Fuel = "Diesel",
        IsActive = true,
        CategoryId = 3,
        Category = new Category { Id = 3, Name = categoryName, DailyPrice = dailyPrice }
    };

    [Fact]
    public async Task GetAllAsync_Takes_Category_And_Price_From_The_Category()
    {
        var service = new CarService(new FakeCarRepository(MakeCar(1,"SUV",95m)));

        var result = await service.GetAllAsync();

        var car = Assert.Single(result);
        Assert.Equal("SUV",car.Category);
        Assert.Equal(95m,car.PricePerDay);
        Assert.Equal("Audi", car.Brand);
    }

    [Fact]
    public async Task GetByIdAsync_Returns_Dto_When_Car_Exists()
    {
        var service = new CarService(new FakeCarRepository(MakeCar(7, "SUV",95m)));

        var result = await service.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal(7, result!.Id);
        Assert.Equal(95m, result.PricePerDay);

    }

    [Fact]
    public async Task GetByIdAsync_Returns_Null_When_Car_Does_Not_Exist()
    {

        var service = new CarService(new FakeCarRepository(MakeCar(1, "SUV",95m)));

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }
}