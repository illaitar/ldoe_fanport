// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders.CustomSchemeProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Models.Model.SkinScheme;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders
{
    public class CustomSchemeProvider : ISchemeProvider
    {
        // PORTED_RVA: 0x4f343d4
        // PORTED_RVA: 0x4f343dc
        public ISkinSchemeDescription Scheme { get; set; }

        // PORTED_RVA: 0x4f343a4
        public CustomSchemeProvider(ISkinSchemeDescription scheme)
        {
            Scheme = scheme;
        }
    }
}
