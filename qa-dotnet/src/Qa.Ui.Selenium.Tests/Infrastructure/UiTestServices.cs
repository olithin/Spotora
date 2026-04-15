using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qa.TestFramework.DependencyInjection;

namespace Qa.Ui.Selenium.Tests.Infrastructure;

internal static class UiTestServices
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
        services.AddUiServices();
        return services.BuildServiceProvider();
    }
}
