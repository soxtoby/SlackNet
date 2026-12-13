using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EasyAssertions;
using NUnit.Framework;

namespace SlackNet.Tests;

public class RateLimitTests
{
    [Test]
    public void Request_RateLimitedWithoutRetryAfterHeader_ThrowsRateLimitExceptionWithoutRetryAfter()
    {
        var jsonSettings = Default.JsonSettings();
        var sut = new SlackApiClient(() => new HttpClient(new RateLimitedHandler()), Default.UrlBuilder(jsonSettings), jsonSettings, "token") { DisableRetryOnRateLimit = true };

        sut.Post("auth.test", new(), CancellationToken.None)
            .ShouldFailWith<SlackRateLimitException>()
            .And.RetryAfter.ShouldBeNull();
    }

    /// <summary>
    /// Responds to every request with a 429 that has no Retry-After header.
    /// </summary>
    class RateLimitedHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage((HttpStatusCode)429));
    }
}
