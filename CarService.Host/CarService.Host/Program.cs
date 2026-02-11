using CarService.BL;
using CarService.DL;
using CarService.Host.Healthchecks;
using CarService.Host.Validators;
using FluentValidation;
using Mapster;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace CarService.Host;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(theme: AnsiConsoleTheme.Code)
            .CreateLogger();

        builder.Host.UseSerilog();

        // Add services
        builder.Services
            .AddDataLayer(builder.Configuration)
            .AddBusinessLayer();

        builder.Services.AddMapster();
        builder.Services.AddValidatorsFromAssemblyContaining<AddCarRequestValidator>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Class work Car Service",
                Version = "v1"
            });
        });

        builder.Services
            .AddHealthChecks()
            .AddCheck<MyCustomHealthcheck>("custom");

        var app = builder.Build();

        // Configure middleware
        app.MapHealthChecks("/healthz");

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("v1/swagger.json", "Class work Car Service");
        });

        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}

