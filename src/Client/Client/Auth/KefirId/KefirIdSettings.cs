// PORTED_CLASS: Client.Auth.KefirId.KefirIdSettings
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Client.Auth.KefirId
{
    public class KefirIdSettings
    {
        // PORTED_RVA: 0x5392f40
        public int DeeplinkAuthorizationTimeoutInSeconds { get; }

        // PORTED_RVA: 0x5392f48
        public string ClientId { get; }

        // PORTED_RVA: 0x5392f50
        public string Scope { get; } = "profile orders";

        // PORTED_RVA: 0x5392f58
        public IReadOnlyList<KefirIdEndpoint> Endpoints { get; }

        // PORTED_RVA: 0x5392f60
        public float SdkSignatureTimeoutSeconds { get; }

        // PORTED_RVA: 0x5392f68
        // PORTED_RVA: 0x539327c
        // PORTED_RVA: 0x5393284
        public KefirIdSettings(IDictionary<string, object> node)
        {
            List<string> urls = node.GetUrls("urls", "url");
            List<string> apiUrls = node.GetUrls("api_urls", "api_url");
            Endpoints = urls
                .Select((site, index) => index < apiUrls.Count ? new KefirIdEndpoint(site, apiUrls[index]) : KefirIdEndpoint.FromSite(site))
                .ToArray();
            ClientId = node.GetString("client_id", "");
            DeeplinkAuthorizationTimeoutInSeconds = node.GetInt("deeplink_authorization_timeout", 600);
            SdkSignatureTimeoutSeconds = node.GetFloat("sdk_signature_timeout_seconds", 10f);
            if (Endpoints.Count > 0)
            {
                string.IsNullOrEmpty(ClientId);
            }
        }
    }
}
