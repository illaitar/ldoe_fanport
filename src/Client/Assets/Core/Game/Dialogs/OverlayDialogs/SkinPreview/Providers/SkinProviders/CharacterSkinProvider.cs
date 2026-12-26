// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders.CharacterSkinProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Skins;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders
{
    public class CharacterSkinProvider : ISkinProvider, IEnumerable<(ISkinGroupDescription, ISkinDescription)>, IEnumerable
    {
        private readonly IAppearanceModel _appearance;
        private readonly ISelectedSkinsModel _selectedSkins;
        private readonly ISchemeProvider _schemeProvider;
        private readonly HashSet<string> _appearanceGroups = new HashSet<string>
        {
            "haircut",
            "hair_color",
            "skin_color",
            "beard"
        };

        // PORTED_RVA: 0x4f2ce6c
        public CharacterSkinProvider(IAppearanceModel appearance, ISelectedSkinsModel selectedSkins, ISchemeProvider schemeProvider)
        {
            _appearance = appearance;
            _selectedSkins = selectedSkins;
            _schemeProvider = schemeProvider;
        }

        // PORTED_RVA: 0x4f337ac
        public virtual ISkinDescription GetSkin(ISkinGroupDescription group)
        {
            if (_appearanceGroups.Contains(group.Id))
            {
                return _appearance.GetSelectedSkin(_schemeProvider.Scheme, group);
            }

            return _selectedSkins.GetSelectedSkin(group);
        }

        // PORTED_RVA: 0x4f339f8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x4f339fc
        public IEnumerator<(ISkinGroupDescription, ISkinDescription)> GetEnumerator()
        {
            foreach (var group in _schemeProvider.Scheme.Groups)
            {
                yield return (group, GetSkin(group));
            }
        }
    }
}
