// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.GraphicsSettingsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class GraphicsSettingsContainer : MonoBehaviour
    {
        public ScrollableLocalizableDropdownController QualityDropdown;
        public ScrollableLocalizableDropdownController ResolutionsDropdown;
        public ScrollableLocalizableDropdownController FullScreenModesDropdown;
        public ScrollableLocalizableDropdownController ShortcutsEnabledDropdown;

        // PORTED_RVA: 0x4efe880
        public GraphicsSettingsContainer()
        {
        }
    }
}
