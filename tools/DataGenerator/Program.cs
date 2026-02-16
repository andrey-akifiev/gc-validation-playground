using GcValidationPlayground.DataGenerator.CommonSchemas;
using GcValidationPlayground.DataGenerator.CustomSchemas;
using GcValidationPlayground.DataGenerator.Helpers;
using GcValidationPlayground.DataGenerator.Repositories;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GcValidationPlayground.DataGenerator;

public static class Program
{
    private static readonly IHost host = Host.CreateDefaultBuilder()
        .ConfigureServices((context, services) =>
        {
            services.AddLogging((ILoggingBuilder builder) =>
            {
                builder.AddConsole();
            });
            
            services.AddSingleton<ILoggerFactory, LoggerFactory>();

            services
                .AddOptions<AddressesRepositoryOptions>()
                .Bind(context.Configuration.GetSection(nameof(AddressesRepository)));

            services.AddSingleton<AddressesRepository>();
            services.AddScoped<AccountsRepository>();
            services.AddScoped<AccountsRepositoryCursor>();

            services.AddTransient<AccountsFileSchema>();
            services.AddTransient<LocationsFileSchema>();

        })
        .Build();
    
    public static async Task<int> Main(string[] args)
    {
        using var scope = host.Services.CreateScope();
        var fileSchemas = new FileSchema[]
        {
            scope.ServiceProvider.GetRequiredService<AccountsFileSchema>(),
            scope.ServiceProvider.GetRequiredService<LocationsFileSchema>(),
        };
        
        string outputRoot = Path.Combine(
            LocationHelper.GetTestDataValidationsRoot(),
            "TestData",
            "validations");
        
        var generator = new ValidationTestDataGenerator(outputRoot, fileSchemas);

        await generator.GenerateAllAsync();

        Console.WriteLine($"Generated validation test data under: {outputRoot}");
        Console.WriteLine("  valid/   - all valid baseline + per-field valid scenarios (optional missed, nullable null, empty/whitespace, MinLimit, MaxLimit)");
        Console.WriteLine("  invalid/ - per-field invalid scenarios (missed, null, empty, whitespace, below MinLimit, above MaxLimit, wrongtype)");

        return 0;

    }
}