using CarRental.Application.Dtos;

namespace CarRental.Application.Services;

public interface ICarService
{
    Task<IReadOnlyList<CarResponse>> GetAllAsync(CancellationToken ct = default);
    Task<CarResponse?> GetByIdAsync(int id, CancellationToken ct = default);
}