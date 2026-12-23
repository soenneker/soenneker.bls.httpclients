using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Bls.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Bls.
/// </summary>
public interface IBlsOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for Bls requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


