// PORTED_CLASS: Client.Auth.KefirId.KefirIdEndpoint
using System;

namespace Client.Auth.KefirId
{
    // PORTED_RVA: 0x538ffcc
    // PORTED_RVA: 0x5390344
    // PORTED_RVA: 0x5390420
    // PORTED_RVA: 0x539054c
    // PORTED_RVA: 0x5390580
    // PORTED_RVA: 0x5390598
    // PORTED_RVA: 0x5390690
    // PORTED_RVA: 0x5390768
    // PORTED_RVA: 0x53907cc
    // PORTED_RVA: 0x5390824
    public sealed record KefirIdEndpoint
    {
        private const string SchemeSeparator = "://";
        private const string ApiHostPrefix = "api.";

        // PORTED_RVA: 0x539002c
        // PORTED_RVA: 0x5390034
        public string Site { get; set; }

        // PORTED_RVA: 0x539003c
        // PORTED_RVA: 0x5390044
        public string Api { get; set; }

        // PORTED_RVA: 0x539004c
        public string SignInUrlTemplate => Api + "/api/v1/auth/fast-login/{provider}";

        // PORTED_RVA: 0x5390098
        public string JwksUrl => Api + "/public/jwks";

        // PORTED_RVA: 0x538ff5c
        public KefirIdEndpoint(string Site, string Api)
        {
            this.Site = Site.TrimEnd('/');
            this.Api = Api.TrimEnd('/');
        }

        // PORTED_RVA: 0x53900e4
        public string LoginUrl(string handle) => Api + "/api/v1/auth/login/" + handle;

        // PORTED_RVA: 0x5390140
        public string RedirectUri(string clientId) => Site + "/postlogin/game/" + clientId;

        // PORTED_RVA: 0x539019c
        public string PersonalAccountUrl(string forwardToken) => Site + "/profile?fwd_token=" + forwardToken;

        // PORTED_RVA: 0x53901f8
        public static KefirIdEndpoint FromSite(string site) => new KefirIdEndpoint(site, ApiFromSite(site));

        // PORTED_RVA: 0x5390264
        private static string ApiFromSite(string site)
        {
            int idx = site.IndexOf(SchemeSeparator, StringComparison.Ordinal);
            if (idx < 0)
                return ApiHostPrefix + site;
            int hostStart = idx + SchemeSeparator.Length;
            return site.Substring(0, hostStart) + ApiHostPrefix + site.Substring(hostStart);
        }

        // PORTED_RVA: 0x539086c
        public void Deconstruct(out string Site, out string Api)
        {
            Site = this.Site;
            Api = this.Api;
        }
    }
}
