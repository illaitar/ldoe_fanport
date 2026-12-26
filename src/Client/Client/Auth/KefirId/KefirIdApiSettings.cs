// PORTED_CLASS: Client.Auth.KefirId.KefirIdApiSettings
using Assets.Core.Any;

namespace Client.Auth.KefirId
{
    // PORTED_RVA: 0x538f8bc
    // PORTED_RVA: 0x538f94c
    // PORTED_RVA: 0x538fa28
    // PORTED_RVA: 0x538fb40
    // PORTED_RVA: 0x538fb74
    // PORTED_RVA: 0x538fb8c
    // PORTED_RVA: 0x538fcd0
    // PORTED_RVA: 0x538fe00
    // PORTED_RVA: 0x538fe64
    // PORTED_RVA: 0x538febc
    public sealed record KefirIdApiSettings
    {
        // PORTED_RVA: 0x538f91c
        // PORTED_RVA: 0x538f924
        public SwitchModel<KefirIdEndpoint> Endpoints { get; set; }

        // PORTED_RVA: 0x538f92c
        // PORTED_RVA: 0x538f934
        public string OAuthClient { get; set; }

        // PORTED_RVA: 0x538f93c
        // PORTED_RVA: 0x538f944
        public bool ForceRegister { get; set; }

        // PORTED_RVA: 0x538f878
        public KefirIdApiSettings(SwitchModel<KefirIdEndpoint> Endpoints, string OAuthClient, bool ForceRegister)
        {
            this.Endpoints = Endpoints;
            this.OAuthClient = OAuthClient;
            this.ForceRegister = ForceRegister;
        }

        // PORTED_RVA: 0x538ff10
        public void Deconstruct(out SwitchModel<KefirIdEndpoint> Endpoints, out string OAuthClient, out bool ForceRegister)
        {
            Endpoints = this.Endpoints;
            OAuthClient = this.OAuthClient;
            ForceRegister = this.ForceRegister;
        }
    }
}
