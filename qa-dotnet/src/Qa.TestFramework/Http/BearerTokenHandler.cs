using System.Net.Http.Headers;

namespace Qa.TestFramework.Http;

public sealed class BearerTokenHandler : DelegatingHandler
{
    private readonly IBearerTokenStore _tokens;

    public BearerTokenHandler(IBearerTokenStore tokens) => _tokens = tokens;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_tokens.Token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokens.Token);

        return base.SendAsync(request, cancellationToken);
    }
}
