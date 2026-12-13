using FlightAware.Api.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenSky.Api.Client;
using Peach.TriathlonShop.FunctionApp.Extensions.Options;

namespace Peach.TriathlonShop.FunctionApp.Services;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddFlightAwareApiClient(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpClient<IFlightAwareApiClient, FlightAwareApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<FlightAwareOptions>>().Value;

            var baseUrl = options.BaseUrl;
            var apiKeyName = options.ApiKeyName;
            var apiKeyValue = options.ApiKeyValue;

            if (string.IsNullOrWhiteSpace(baseUrl) ||
                string.IsNullOrWhiteSpace(apiKeyName) ||
                string.IsNullOrWhiteSpace(apiKeyValue))
            {
                throw new InvalidOperationException("BaseUrl, API key name or API key value are null or empty.");
            }

            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add(apiKeyName, apiKeyValue);
        });

        return services;
    }

    public static IServiceCollection AddOpenSkyAccessTokenProvider(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpClient<IOpenSkyApiClient>().AddTypedClient<IOpenSkyApiClient>((httpClient, serviceProvider) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OpenSkyOptions>>().Value;
            return new OpenSkyApiClient(httpClient, options.ClientId ?? string.Empty, options.ClientSecret ?? string.Empty);
        });

        services.AddSingleton<IOpenSkyAccessTokenProvider>(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OpenSkyOptions>>().Value;

            if (string.IsNullOrWhiteSpace(options.ClientId) || string.IsNullOrWhiteSpace(options.ClientSecret))
            {
                throw new InvalidOperationException("OpenSky client ID or client secret is not configured.");
            }

            return new OpenSkyAccessTokenProvider(
                () => serviceProvider.GetRequiredService<IOpenSkyApiClient>());
        });

        return services;
    }
}
