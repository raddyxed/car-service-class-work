using CarService.DL.Interfaces;
using CarService.DL.Repositories;
using CarService.Models.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace CarService.DL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataLayer(
        this IServiceCollection services,
        IConfiguration config)
    {
        BsonSerializer.RegisterSerializer(new GuidSerializer(MongoDB.Bson.GuidRepresentation.Standard));

        services
            .Configure<MongoDbConfiguration>(config.GetSection(nameof(MongoDbConfiguration)))
            .AddSingleton<ICarRepository, CarMongoRepository>()
            .AddSingleton<ICustomerRepository, CustomerLocalRepository>();

        return services;
    }
}
