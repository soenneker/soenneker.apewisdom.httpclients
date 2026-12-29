using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.ApeWisdom.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.ApeWisdom.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class ApeWisdomOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="ApeWisdomOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddApeWisdomOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IApeWisdomOpenApiHttpClient, ApeWisdomOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="ApeWisdomOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddApeWisdomOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IApeWisdomOpenApiHttpClient, ApeWisdomOpenApiHttpClient>();

        return services;
    }
}
