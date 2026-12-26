// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders.AppearanceSchemeProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using LdoeClient.Models.Battle;
using Models.Model.SkinScheme;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders
{
    public class AppearanceSchemeProvider : ISchemeProvider
    {
        private readonly IAppearanceModel _appearance;

        // PORTED_RVA: 0x4f34300
        public ISkinSchemeDescription Scheme => _appearance.SelectedSkinScheme;

        // PORTED_RVA: 0x4f2ce3c
        public AppearanceSchemeProvider(IAppearanceModel appearance)
        {
            _appearance = appearance;
        }
    }
}
