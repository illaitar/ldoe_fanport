// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection.BikeSkinCollectionPriceItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection
{
    public class BikeSkinCollectionPriceItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject CellGo;
        public RectTransform CellTransform;
        [Space]
        public Image Icon;
        [Space]
        public CustomText Count;
        [Space]
        public ScaleAnimation ScaleAnimation;

        // PORTED_RVA: 0x51622f0
        public BikeSkinCollectionPriceItemContainer()
        {
        }
    }
}
