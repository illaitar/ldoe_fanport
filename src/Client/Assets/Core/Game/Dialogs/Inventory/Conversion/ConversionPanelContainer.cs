// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionPanelContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class ConversionPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public List<InventoryCellController> MaterialCells;
        [SpaceAttribute]
        public InventoryCellController FuelCell;
        [SpaceAttribute]
        public InventoryCellController ResultCell;
        [SpaceAttribute]
        public ConversionInfoController ConversionInfoController;
        [SpaceAttribute]
        public GameObject ProgressBarGo;
        public Image ProgressBar;
        public CustomText ProgressBarAmountLabel;
        [SpaceAttribute]
        public Button RecipesButton;
        [SpaceAttribute]
        public Image FuelBar;

        // PORTED_RVA: 0x51364b4
        public ConversionPanelContainer()
        {
        }
    }
}
