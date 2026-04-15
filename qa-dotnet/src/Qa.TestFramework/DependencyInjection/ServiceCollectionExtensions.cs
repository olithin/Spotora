using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Qa.TestFramework.Config;
using Qa.TestFramework.Database;
using Qa.TestFramework.Http;
using Qa.TestFramework.Ui;

namespace Qa.TestFramework.DependencyInjection;

/// <summary>Registers shared Spotora QA configuration and clients.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Binds <see cref="AppOptions"/>, <see cref="ApiOptions"/>, <see cref="UiOptions"/>, <see cref="DatabaseOptions"/>, <see cref="AuthOptions"/> from configuration.</summary>
    /// <remarks>
    /// <see cref="UiOptions.BaseUrl"/> falls back to <see cref="AppOptions.BaseUrl"/> when <c>Ui:BaseUrl</c> is empty so CI can set only <c>App:BaseUrl</c> if desired.
    /// <see cref="DatabaseOptions.ConnectionString"/> falls back to <c>ConnectionStrings:DefaultConnection</c> when <c>Database:ConnectionString</c> is empty.
    /// </remarks>
    public static IServiceCollection AddQaFrameworkServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AppOptions>().Bind(configuration.GetSection(AppOptions.SectionName));
        services.AddOptions<ApiOptions>().Bind(configuration.GetSection(ApiOptions.SectionName));
        services.AddOptions<UiOptions>()
            .Bind(configuration.GetSection(UiOptions.SectionName))
            .PostConfigure(options =>
            {
                if (!string.IsNullOrWhiteSpace(options.BaseUrl))
                    return;
                var fromApp = configuration.GetSection(AppOptions.SectionName)["BaseUrl"];
                if (!string.IsNullOrWhiteSpace(fromApp))
                    options.BaseUrl = fromApp.Trim();
            });
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .PostConfigure(options =>
            {
                if (string.IsNullOrWhiteSpace(options.ConnectionString))
                    options.ConnectionString = configuration.GetConnectionString("DefaultConnection");
            });
        services.AddOptions<AuthOptions>().Bind(configuration.GetSection(AuthOptions.SectionName));

        return services;
    }

    /// <summary>Registers typed HTTP API clients and JWT propagation for Spotora (LocalFlow.Api).</summary>
    public static IServiceCollection AddApiClients(this IServiceCollection services)
    {
        services.AddSingleton<IBearerTokenStore, BearerTokenStore>();
        services.AddTransient<BearerTokenHandler>();

        void ConfigureClient(IServiceProvider sp, HttpClient client)
        {
            var baseUrl = sp.GetRequiredService<IOptions<ApiOptions>>().Value.BaseUrl.TrimEnd('/') + "/";
            client.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }

        services.AddHttpClient<AuthApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<CitiesApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<PlacesApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<StaysApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<LocalProductsApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<FavoritesApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient<ReviewsApiClient>(ConfigureClient).AddHttpMessageHandler<BearerTokenHandler>();

        return services;
    }

    /// <summary>Registers Selenium UI helpers (e.g. <see cref="WebDriverFactory"/>).</summary>
    public static IServiceCollection AddUiServices(this IServiceCollection services)
    {
        services.AddSingleton<WebDriverFactory>();
        return services;
    }

    /// <summary>Registers PostgreSQL access via <see cref="DbConnectionFactory"/>.</summary>
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services)
    {
        services.AddSingleton<DbConnectionFactory>();
        return services;
    }
}
