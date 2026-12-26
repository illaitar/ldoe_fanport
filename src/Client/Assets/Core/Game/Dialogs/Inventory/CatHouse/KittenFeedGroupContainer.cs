// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.KittenFeedGroupContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class KittenFeedGroupContainer : MonoBehaviour
    {
        public Image Icon;
        public CustomText Title;
        public CustomText TimeText;
        public ButtonControl Button;

        // PORTED_RVA: 0x5166ba4
        public KittenFeedGroupContainer()
        {
        }
    }
}
