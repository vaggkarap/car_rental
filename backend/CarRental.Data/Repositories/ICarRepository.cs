using CarRental.Data.Entities;

namespace CarRental.Data.Repositories;

public interface ICarRepository
{
    Task<List<Car>> GetActiveAsync(CancellationToken ct = default);
    Task<Car?> GetByIdAsync(int id,CancellationToken ct = default);
}