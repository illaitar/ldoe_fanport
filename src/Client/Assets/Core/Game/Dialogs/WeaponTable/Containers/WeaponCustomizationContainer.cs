// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.WeaponCustomizationContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class WeaponCustomizationContainer : MonoBehaviour
    {
        public WeaponTableModsController WeaponTableMods;
        public WeaponTableMenuController WeaponTableMenu;

        // PORTED_RVA: 0x4dc7528
        public WeaponCustomizationContainer()
        {
        }
    }
}
