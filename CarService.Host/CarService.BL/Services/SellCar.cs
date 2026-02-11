using CarService.BL.Interfaces;
using CarService.DL.Interfaces;
using CarService.Models.Responses;

namespace CarService.BL.Services;

internal class SellCar : ISellCar
{
    private readonly ICarCrudService _carService;
    private readonly ICustomerRepository _customerRepository;

    public SellCar(ICarCrudService carService, ICustomerRepository customerRepository)
    {
        _carService = carService;
        _customerRepository = customerRepository;
    }

    public SellCarResult Sell(Guid carId, Guid customerId)
    {
        var car = _carService.GetById(carId);
        var customer = _customerRepository.GetById(customerId);

        if (car is null || customer is null)
            throw new ArgumentException($"Car or customer not found. CarId: {carId}, CustomerId: {customerId}");

        var finalPrice = car.BasePrice - customer.Discount;

        return new SellCarResult
        {
            Price = finalPrice,
            Car = car,
            Customer = customer
        };
    }
}
