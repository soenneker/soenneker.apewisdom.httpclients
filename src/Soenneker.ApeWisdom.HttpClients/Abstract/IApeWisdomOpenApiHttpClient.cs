using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.ApeWisdom.HttpClients.Abstract;

/// <summary>
/// Provides a cached HTTP client for public ApeWisdom rankings.
/// </summary>
public interface IApeWisdomOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets or initializes the client. The service owns its lifetime.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
