// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.ChristmasTreeUiContainer
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class ChristmasTreeUiContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform Transform;
        public List<InventoryCellController> InventoryCells;
        public CustomText RatingCount;

        // PORTED_RVA: 0x5143cb8
        public ChristmasTreeUiContainer()
        {
        }
    }
}
