using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qa.TestFramework.DependencyInjection;

namespace Qa.Api.Tests.Infrastructure;

internal static class ApiTestServices
{
    public static IConfigurationRoot BuildConfiguration() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

    public static ServiceProvider CreateProvider()
    {
        var configuration = BuildConfiguration();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddQaFrameworkServices(configuration);
        services.AddApiClients();
        return services.BuildServiceProvider();
    }
}
