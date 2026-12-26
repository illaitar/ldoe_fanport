// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.WeaponItemsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class WeaponItemsContainer : MonoBehaviour
    {
        public WeaponItemController ItemCellView;
        public RectTransform ItemContainer;
        public ScrollRect Scroll;

        // PORTED_RVA: 0x4dc7174
        public WeaponItemsContainer()
        {
        }
    }
}
