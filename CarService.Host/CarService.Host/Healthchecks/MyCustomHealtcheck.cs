using CarService.Models.Configurations;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CarService.Host.Healthchecks;

public class MyCustomHealthcheck : IHealthCheck
{
    private readonly IOptionsMonitor<MongoDbConfiguration> _mongoConfig;

    public MyCustomHealthcheck(IOptionsMonitor<MongoDbConfiguration> mongoConfig)
    {
        _mongoConfig = mongoConfig;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = new MongoClient(_mongoConfig.CurrentValue.ConnectionString);
            var database = client.GetDatabase(_mongoConfig.CurrentValue.DatabaseName);
            await database.RunCommandAsync(
                (MongoDB.Bson.BsonDocument)"{ping:1}",
                cancellationToken: cancellationToken);

            return HealthCheckResult.Healthy("MongoDB is healthy.");
        }
        catch (Exception ex)
        {
            return new HealthCheckResult(
                context.Registration.FailureStatus,
                "MongoDB is unhealthy.",
                ex);
        }
    }
}
