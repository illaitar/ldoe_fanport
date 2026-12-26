// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.WeaponModsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class WeaponModsDialogContainer : MonoBehaviour
    {
        [Space]
        public ModeItemsController Modes;
        public WeaponItemsController Weapons;
        public ModCollectionController ModCollection;

        // PORTED_RVA: 0x4dc717c
        public WeaponModsDialogContainer()
        {
        }
    }
}
