using CarRental.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories;

public class CarRepository(AppDbContext db) : ICarRepository
{
    public Task<List<Car>> GetActiveAsync(CancellationToken ct = default) =>
        db.Cars
            .AsNoTracking()
            .Include(c => c.Category)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Brand).ThenBy(c => c.Model)
            .ToListAsync(ct);

    public Task<Car?> GetByIdAsync(int id, CancellationToken ct = default) => 
        db.Cars
            .AsNoTracking()
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive,ct);
            
}