using CarRental.Application.Dtos;
using CarRental.Data.Entities;
using CarRental.Data.Repositories;

namespace CarRental.Application.Services;

public class CarService(ICarRepository cars) : ICarService
{
    public async Task<IReadOnlyList<CarResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await cars.GetActiveAsync(ct);
        return list.Select(ToResponse).ToList();
    }

    public async Task<CarResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var car = await cars.GetByIdAsync(id, ct);
        return car is null ? null : ToResponse(car);
    }

    private static CarResponse ToResponse(Car c) => 
        new(c.Id, c.Brand, c.Model, c.Year, c.Category.Name, c.Seats, c.Transmission, c.Fuel, c.Category.DailyPrice);
}