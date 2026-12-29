using System.Threading.Tasks;
using Soenneker.ApeWisdom.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.ApeWisdom.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class ApeWisdomOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IApeWisdomOpenApiHttpClient _httpclient;

    public ApeWisdomOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IApeWisdomOpenApiHttpClient>(true);
    }

    [Test]
    public async Task UsesPublicApiBaseUrl()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://apewisdom.io/api/v1.0/");
        await Assert.That(client.DefaultRequestHeaders.Authorization).IsNull();
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
