// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.WeaponPerkContainer
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class WeaponPerkContainer : PushButtonContainer
    {
        public GameObject LockedGo;
        public GameObject NeedModuleGo;
        public CustomText NeedModuleText;
        public float IconAlpha = 0.4f;

        // PORTED_RVA: 0x4d10758
        public WeaponPerkContainer()
        {
        }
    }
}
