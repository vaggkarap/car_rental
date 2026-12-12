using Microsoft.EntityFrameworkCore;

namespace CarRental.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    
}