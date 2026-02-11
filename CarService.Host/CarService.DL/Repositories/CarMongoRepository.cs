using CarService.DL.Interfaces;
using CarService.Models.Configurations;
using CarService.Models.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CarService.DL.Repositories;

internal class CarMongoRepository : ICarRepository
{
    private readonly IMongoCollection<Car> _carsCollection;
    private readonly ILogger<CarMongoRepository> _logger;

    public CarMongoRepository(
        IOptionsMonitor<MongoDbConfiguration> mongoConfig,
        ILogger<CarMongoRepository> logger)
    {
        _logger = logger;

        var client = new MongoClient(mongoConfig.CurrentValue.ConnectionString);
        var database = client.GetDatabase(mongoConfig.CurrentValue.DatabaseName);
        _carsCollection = database.GetCollection<Car>($"{nameof(Car)}s");
    }

    public void AddCar(Car car)
    {
        if (car is null) return;

        try
        {
            _carsCollection.InsertOne(car);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding car to the database");
        }
    }

    public void DeleteCar(Guid? id)
    {
        if (id is null or Guid.Empty) return;

        try
        {
            var result = _carsCollection.DeleteOne(car => car.Id == id);

            if (result.DeletedCount == 0)
                _logger.LogWarning("No car found with Id: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting car");
        }
    }

    public List<Car> GetAllCars()
    {
        return _carsCollection.Find(_ => true).ToList();
    }

    public Car? GetById(Guid? id)
    {
        if (id is null or Guid.Empty) return null;

        try
        {
            return _carsCollection.Find(car => car.Id == id).FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting car by id");
            return null;
        }
    }
}
