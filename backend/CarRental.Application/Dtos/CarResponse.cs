namespace CarRental.Application.Dtos;

public record CarResponse(
    int Id,
    string Brand,
    string Model,
    int Year,
    string Category,
    int Seats,
    string Transmission,
    string Fuel,
    decimal PricePerDay);