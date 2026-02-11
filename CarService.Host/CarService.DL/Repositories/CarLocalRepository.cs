using CarService.DL.Interfaces;
using CarService.DL.LocalDb;
using CarService.Models.Dto;

namespace CarService.DL.Repositories;

[Obsolete($"Please use: {nameof(CarMongoRepository)}")]
internal class CarLocalRepository : ICarRepository
{
    public void AddCar(Car car)
    {
        StaticDb.Cars.Add(car);
    }

    public void DeleteCar(Guid? id)
    {
        if (id is null or Guid.Empty) return;
        StaticDb.Cars.RemoveAll(car => car.Id == id);
    }

    public List<Car> GetAllCars()
    {
        return StaticDb.Cars;
    }

    public Car? GetById(Guid? id)
    {
        if (id is null or Guid.Empty) return null;
        return StaticDb.Cars.FirstOrDefault(car => car.Id == id);
    }
}
