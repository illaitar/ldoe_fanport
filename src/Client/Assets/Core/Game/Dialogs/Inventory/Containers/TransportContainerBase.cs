// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TransportContainerBase
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TransportContainerBase : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public InventoryCellController FuelCell;
        public InventoryCellController[] ModuleCell;
        public Image FuelBarIcon;
        public CustomText FuelText;
        public RectTransform FuelBarTransform;
        public RectTransform MinFuelTransform;
        public ButtonContainer PourOnButton;
        public ButtonContainer PourOffButton;
        [SpaceAttribute]
        public List<InventoryCellController> TransportInventory;
        [SpaceAttribute]
        public Image HpBarImage;
        public CustomText TransportName;
        public CustomText HpText;
        public CustomText LevelLabel;

        [field: SerializeField]
        // PORTED_RVA: 0x5145340
        // PORTED_RVA: 0x5145348
        public ScrollRect InventoryScroll { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x5145350
        // PORTED_RVA: 0x5145358
        public Button InfoButton { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x5145360
        // PORTED_RVA: 0x5145368
        public StateElementBase MotorcycleState { get; private set; }

        // PORTED_RVA: 0x5145338
        public TransportContainerBase()
        {
        }
    }
}
