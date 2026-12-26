// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorInfoItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Tuple;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public sealed class BioreactorInfoItemContainer : MonoBehaviour
    {
        public Image Icon;
        public CustomText Text;

        // PORTED_RVA: 0x515e0b8
        public void SetItem(CustomTuple<string, int> itemInfo, LoadManager loadManager)
        {
            Icon.sprite = loadManager.GetSprite(itemInfo.Item1);
            Text.text = itemInfo.Item2.ToString();
        }

        // PORTED_RVA: 0x515e170
        public BioreactorInfoItemContainer()
        {
        }
    }
}
