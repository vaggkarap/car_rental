using CarRental.Application.Dtos;
using CarRental.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController(ICarService cars) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CarResponse>>> GetAll(CancellationToken ct) =>
        Ok(await cars.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarResponse>> GetById(int id, CancellationToken ct)
    {
        var car = await cars.GetByIdAsync(id,ct);
        return car is null ? NotFound() : Ok(car);
    }
}