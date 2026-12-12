using System.Net;
using System.Net.Http.Json;
using CarRental.Application.Dtos;
using CarRental.Data;
using CarRental.Data.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Tests.Integration;

[Collection("Api")]
[Trait("Story", "SCRUM-36")]
public class CarsApiTests(ApiFixture api)
{
    private HttpClient Client => api.Factory.CreateClient();

    [Fact]
    public async Task GetCars_Returns_200_With_The_Six_Seeded_Cars()
    {
        var response = await Client.GetAsync("/api/cars");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cars = await response.Content.ReadFromJsonAsync<List<CarResponse>>();
        Assert.NotNull(cars);
        Assert.Equal(6, cars!.Count);
        Assert.Equal(cars.OrderBy(c => c.Brand).Select(c => c.Id), cars.Select(c => c.Id));

    }

    [Fact]
    public async Task GetCars_Does_Not_Return_Inactive_Cars()
    {
        int inactiveId;
        using (var scope = api.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ghost = new Car
            {
                Brand = "Ghost", Model = "Inactive", PlateNumber = "TST-9001", Year = 2020,
                Seats = 4, Transmission = "Αυτόματο", Fuel = "Βενζίνη",
                IsActive = false, CategoryId = 1
            };
            db.Cars.Add(ghost);
            await db.SaveChangesAsync();
            inactiveId = ghost.Id;
        }

        var list = await Client.GetFromJsonAsync<List<CarResponse>>("api/cars");
        var byId = await Client.GetAsync($"api/cars/{inactiveId}");

        Assert.DoesNotContain(list!, c => c.Brand == "Ghost");
        Assert.Equal(HttpStatusCode.NotFound, byId.StatusCode);
    }

    [Fact]
    public async Task GetCarById_Returns_200_With_Price_From_Category()
    {
        var response = await Client.GetAsync("/api/cars/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var car = await response.Content.ReadFromJsonAsync<CarResponse>();
        Assert.Equal("Porsche", car!.Brand);
        Assert.Equal("Πολυτελείας", car.Category);
        Assert.Equal(180m, car.PricePerDay);
    }

    [Fact]
    public async Task GetCarById_Returns_404_When_Car_Does_Not_Exist()
    {
        var response = await Client.GetAsync("/api/cars/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}