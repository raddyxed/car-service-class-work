using CarService.BL.Interfaces;
using CarService.Models.Dto;
using CarService.Models.Requests;
using FluentValidation;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace CarService.Host.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarsController : ControllerBase
{
    private readonly ICarCrudService _carService;
    private readonly IMapper _mapper;
    private readonly IValidator<AddCarRequest> _validator;

    public CarsController(
        ICarCrudService carService,
        IMapper mapper,
        IValidator<AddCarRequest> validator)
    {
        _carService = carService;
        _mapper = mapper;
        _validator = validator;
    }

    [HttpPost]
    public IActionResult AddCar([FromBody] AddCarRequest? request)
    {
        if (request is null)
            return BadRequest("Car data is required.");

        var validationResult = _validator.Validate(request);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var car = _mapper.Map<Car>(request);
        _carService.AddCar(car);

        return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("Invalid ID.");

        var car = _carService.GetById(id);
        if (car is null)
            return NotFound($"Car with ID {id} not found.");

        return Ok(car);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var cars = _carService.GetAllCars();
        return Ok(cars);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCar(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("Invalid ID.");

        var car = _carService.GetById(id);
        if (car is null)
            return NotFound($"Car with ID {id} not found.");

        _carService.DeleteCar(id);
        return Ok();
    }
}
