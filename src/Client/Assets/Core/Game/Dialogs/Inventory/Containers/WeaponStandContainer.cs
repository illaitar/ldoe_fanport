// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.WeaponStandContainer
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class WeaponStandContainer : MonoBehaviour
    {
        public GameObject Root;
        public ConversionPanelContainer ConversionPanel;
        public ConversionContainer ConversionContainer;
        [SpaceAttribute]
        public CustomText TimerLabel;
        public GameObject TimerGO;

        // PORTED_RVA: 0x5145684
        public WeaponStandContainer()
        {
        }
    }
}
