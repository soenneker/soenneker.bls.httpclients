using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Bls.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Bls.HttpClients;

public sealed class BlsOpenApiHttpClient : IBlsOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.bls.gov/publicAPI/v2";

    public BlsOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(BlsOpenApiHttpClient), (config: _config, baseUrl: _config["Bls:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var origin = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = origin,
                AllowAutoRedirect = false
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(BlsOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(BlsOpenApiHttpClient));
    }
}


