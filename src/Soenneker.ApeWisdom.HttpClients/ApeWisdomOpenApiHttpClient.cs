using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.ApeWisdom.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.ApeWisdom.HttpClients;

public sealed class ApeWisdomOpenApiHttpClient : IApeWisdomOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://apewisdom.io/api/v1.0/";

    public ApeWisdomOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        var baseUrl = _config["ApeWisdom:ClientBaseUrl"] ?? _prodBaseUrl;
        return _httpClientCache.Get(nameof(ApeWisdomOpenApiHttpClient), baseUrl, static url => new HttpClientOptions
        {
            BaseAddress = new Uri(url),
            AllowAutoRedirect = false
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(ApeWisdomOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(ApeWisdomOpenApiHttpClient));
    }
}
