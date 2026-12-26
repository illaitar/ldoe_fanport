// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders.CustomSkinProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Skins;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders
{
    public class CustomSkinProvider : CharacterSkinProvider
    {
        private readonly IDictionary<ISkinGroupDescription, ISkinDescription> _skinOverrides = new Dictionary<ISkinGroupDescription, ISkinDescription>();

        // PORTED_RVA: 0x4f33f9c
        public IDictionary<ISkinGroupDescription, ISkinDescription> SkinOverrides => _skinOverrides;

        // PORTED_RVA: 0x4f33c64
        public CustomSkinProvider(IAppearanceModel appearance, ISelectedSkinsModel selectedSkins, ISchemeProvider schemeProvider)
            : base(appearance, selectedSkins, schemeProvider)
        {
        }

        // PORTED_RVA: 0x4f33d08
        public void SetSkin(ISkinGroupDescription group, ISkinDescription skin)
        {
            _skinOverrides[group] = skin;
        }

        // PORTED_RVA: 0x4f33dc4
        public void Clear()
        {
            _skinOverrides.Clear();
        }

        // PORTED_RVA: 0x4f33e68
        public override ISkinDescription GetSkin(ISkinGroupDescription group)
        {
            return _skinOverrides.ContainsKey(group) ? _skinOverrides[group] : base.GetSkin(group);
        }
    }
}
