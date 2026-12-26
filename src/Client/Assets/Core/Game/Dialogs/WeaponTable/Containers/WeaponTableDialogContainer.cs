// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.WeaponTableDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class WeaponTableDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseButton;
        public Button BackButton;
        public WeaponCustomizationController WeaponCustomizationController;
        public WeaponModsDialogController WeaponModsDialogController;
        public StateGroup StateGroup;
        public WeaponTableMenuCardController WeaponMenu;
        public WeaponTableMenuCardController ModuleMenu;

        // PORTED_RVA: 0x4dc7538
        public WeaponTableDialogContainer()
        {
        }
    }
}
