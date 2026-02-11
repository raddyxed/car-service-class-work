using CarService.Models.Dto;

namespace CarService.DL.LocalDb;

internal static class StaticDb
{
    public static List<Car> Cars =
    [
        new Car { Id = Guid.NewGuid(), Model = "Toyota Camry", Year = 2020, BasePrice = 25000 },
        new Car { Id = Guid.NewGuid(), Model = "Honda Accord", Year = 2019, BasePrice = 23000 },
        new Car { Id = Guid.NewGuid(), Model = "Ford Mustang", Year = 2021, BasePrice = 35000 }
    ];

    public static List<Customer> Customers =
    [
        new Customer
        {
            Id = Guid.NewGuid(),
            Name = "John Doe",
            Email = "john.doe@example.com",
            Discount = 1000
        },
        new Customer
        {
            Id = Guid.NewGuid(),
            Name = "Jane Smith",
            Email = "jane.smith@example.com",
            Discount = 1500
        }
    ];
}
