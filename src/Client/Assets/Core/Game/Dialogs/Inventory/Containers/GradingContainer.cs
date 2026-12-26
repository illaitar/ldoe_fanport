// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.GradingContainer
using Assets.Core.Game.Dialogs.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class GradingContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public CustomText TitleLabel;
        [SpaceAttribute]
        public InventoryCellController InputCell;
        public InventoryCellController OutputCell;
        public InventoryCellController BusterCell;
        [SpaceAttribute]
        public CustomText InputCellCountLabel;
        public CustomText OutputCellCountLabel;
        public CustomText BusterCellCountLabel;
        [SpaceAttribute]
        public CustomText ChanceLabel;
        [SpaceAttribute]
        public Animation CellAnimation;
        [SpaceAttribute]
        public Button ShopButton;
        public Button ConfirmButton;
        [SpaceAttribute]
        public Color AvailableColor;
        public Color UnavailableColor;

        // PORTED_RVA: 0x514428c
        public GradingContainer()
        {
        }
    }
}
