// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.UI.Common.ResourceView;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x52871e0
        // PORTED_RVA: 0x52871e8
        [field: SerializeField]
        public GameObject Root { get; private set; }
        // PORTED_RVA: 0x52871f0
        // PORTED_RVA: 0x52871f8
        [field: SerializeField]
        public Transform CatsItemsRoot { get; private set; }
        // PORTED_RVA: 0x5287200
        // PORTED_RVA: 0x5287208
        [field: SerializeField]
        public CustomText CatsCountText { get; private set; }
        // PORTED_RVA: 0x5287210
        // PORTED_RVA: 0x5287218
        [field: SerializeField]
        public CustomText SortedText { get; private set; }
        // PORTED_RVA: 0x5287220
        // PORTED_RVA: 0x5287228
        [field: SerializeField]
        public CatPanelContainer CatPanelContainer { get; private set; }
        // PORTED_RVA: 0x5287230
        // PORTED_RVA: 0x5287238
        [field: SerializeField]
        public Button CloseButton { get; private set; }
        // PORTED_RVA: 0x5287240
        // PORTED_RVA: 0x5287248
        [field: SerializeField]
        public CatsListSortDropdownController DropDownController { get; private set; }
        // PORTED_RVA: 0x5287250
        // PORTED_RVA: 0x5287258
        [field: SerializeField]
        public Button ShopButton { get; private set; }
        // PORTED_RVA: 0x5287260
        // PORTED_RVA: 0x5287268
        [field: SerializeField]
        public ButtonContainer UpgradeFurnitureButton { get; private set; }
        // PORTED_RVA: 0x5287270
        // PORTED_RVA: 0x5287278
        [field: SerializeField]
        public ResourceView CurrencyResourceView { get; private set; }
        // PORTED_RVA: 0x5287280
        // PORTED_RVA: 0x5287288
        [field: SerializeField]
        public GuiClickController CurrencyResourceGuiClickController { get; private set; }

        // PORTED_RVA: 0x5287290
        public CatsListDialogContainer()
        {
        }
    }
}
