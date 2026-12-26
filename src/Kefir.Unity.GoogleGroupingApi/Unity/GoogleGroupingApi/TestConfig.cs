// PORTED_CLASS: Unity.GoogleGroupingApi.TestConfig
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Unity.GoogleGroupingApi
{
    public class TestConfig
    {
        public class DnsFailureHandler : HttpMessageHandler
        {
            // PORTED_RVA: 0x8c56b44
            public DnsFailureHandler()
            {
            }

            // PORTED_RVA: 0x8c56b4c
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                throw new HttpRequestException(
                    "Error: NameResolutionFailure",
                    new WebException("The remote name could not be resolved", WebExceptionStatus.NameResolutionFailure));
            }
        }

        // PORTED_RVA: 0x8c56aec
        public bool Enabled { get; }

        // PORTED_RVA: 0x8c56af4
        public bool RequestGroupingApiTokenException { get; }

        // PORTED_RVA: 0x8c56afc
        public bool SendTagException { get; }

        // PORTED_RVA: 0x8c56b04
        public TestConfig(bool enabled, bool requestGroupingApiTokenException, bool sendTagException)
        {
            Enabled = enabled;
            RequestGroupingApiTokenException = requestGroupingApiTokenException;
            SendTagException = sendTagException;
        }

        // PORTED_RVA: 0x8c56160
        public HttpMessageHandler GetDnsFailureHandler()
        {
            return new DnsFailureHandler();
        }
    }
}
