using CarService.BL.Interfaces;
using CarService.BL.Services;
using CarService.DL.Interfaces;
using CarService.Models.Dto;
using Moq;

namespace CarService.Test;

public class SellCarTests
{
    private readonly Mock<ICarCrudService> _carServiceMock;
    private readonly Mock<ICustomerRepository> _customerRepositoryMock;

    public SellCarTests()
    {
        _carServiceMock = new Mock<ICarCrudService>();
        _customerRepositoryMock = new Mock<ICustomerRepository>();
    }

    [Fact]
    public void Sell_WithValidCarAndCustomer_ReturnsCorrectPrice()
    {
        // Arrange
        const decimal basePrice = 25000m;
        const decimal discount = 1000m;
        const decimal expectedPrice = basePrice - discount;
        var carId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var car = new Car
        {
            Id = carId,
            Model = \"Toyota Camry\",
            Year = 2020,
            BasePrice = basePrice
        };

        var customer = new Customer
        {
            Id = customerId,
            Name = \"John Doe\",
            Email = \"john.doe@example.com\",
            Discount = (int)discount
        };

        _carServiceMock
            .Setup(x => x.GetById(carId))
            .Returns(car);

        _customerRepositoryMock
            .Setup(x => x.GetById(customerId))
            .Returns(customer);

        var sellService = new SellCar(_carServiceMock.Object, _customerRepositoryMock.Object);

        // Act
        var result = sellService.Sell(carId, customerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedPrice, result.Price);
        Assert.Equal(car, result.Car);
        Assert.Equal(customer, result.Customer);
    }

    [Fact]
    public void Sell_WhenCustomerNotFound_ThrowsArgumentException()
    {
        // Arrange
        var carId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var car = new Car
        {
            Id = carId,
            Model = \"Toyota Camry\",
            Year = 2020,
            BasePrice = 25000m
        };

        _carServiceMock
            .Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns(car);

        _customerRepositoryMock
            .Setup(x => x.GetById(It.IsAny<Guid>()))
            .Returns((Customer?)null);

        var sellService = new SellCar(_carServiceMock.Object, _customerRepositoryMock.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => sellService.Sell(carId, customerId));
    }
}
