using Soenneker.Bls.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Bls.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BlsOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IBlsOpenApiHttpClient _httpclient;

    public BlsOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IBlsOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://api.bls.gov/publicAPI/v2");
    }
}


