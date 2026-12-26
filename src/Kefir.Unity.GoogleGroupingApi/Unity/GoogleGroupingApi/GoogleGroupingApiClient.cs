// PORTED_CLASS: Unity.GoogleGroupingApi.GoogleGroupingApiClient
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Unity.GoogleGroupingApi
{
    public class GoogleGroupingApiClient
    {
        private readonly string _googleGroupingApiProxyUrl;
        private readonly TestConfig _testConfig;

        // PORTED_RVA: 0x8c527c8
        public GoogleGroupingApiClient(string url, TestConfig testConfig)
        {
            _testConfig = testConfig;
            string trimmed = url.Trim();
            if (!trimmed.EndsWith("/"))
            {
                trimmed += "/";
            }

            _googleGroupingApiProxyUrl = trimmed;
        }

        // PORTED_RVA: 0x8c53b04
        // PORTED_RVA: 0x8c55620
        // PORTED_RVA: 0x8c561fc
        public async Task<GroupingApiTokenResponse> RequestGroupingApiToken(string accessGrant, string persona)
        {
            string requestUri = _googleGroupingApiProxyUrl + "token?auth_code=" + accessGrant + "&id=" + persona;
            if (_testConfig.Enabled && _testConfig.RequestGroupingApiTokenException)
            {
                using (var client = new HttpClient(_testConfig.GetDnsFailureHandler()))
                {
                    HttpResponseMessage response = await client.PostAsync(requestUri, null);
                    string body = await response.Content.ReadAsStringAsync();
                    return new GroupingApiTokenResponse(response.IsSuccessStatusCode, (int)response.StatusCode, body);
                }
            }

            using (var client = new HttpClient())
            {
                HttpResponseMessage response = await client.PostAsync(requestUri, null);
                string body = await response.Content.ReadAsStringAsync();
                return new GroupingApiTokenResponse(response.IsSuccessStatusCode, (int)response.StatusCode, body);
            }
        }

        // PORTED_RVA: 0x8c54248
        // PORTED_RVA: 0x8c56278
        // PORTED_RVA: 0x8c569c0
        public async Task<HttpResponseMessage> SendTag(string data, string groupingApiToken)
        {
            var content = new StringContent(data, Encoding.UTF8, "application/json");
            string requestUri = _googleGroupingApiProxyUrl + "tags?token=" + groupingApiToken;
            if (_testConfig.Enabled && _testConfig.SendTagException)
            {
                using (var client = new HttpClient(_testConfig.GetDnsFailureHandler()))
                {
                    return await client.PostAsync(requestUri, content);
                }
            }

            using (var client = new HttpClient())
            {
                return await client.PostAsync(requestUri, content);
            }
        }
    }
}
