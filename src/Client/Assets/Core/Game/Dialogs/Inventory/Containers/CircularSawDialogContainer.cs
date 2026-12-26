// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.CircularSawDialogContainer
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory.CircularSaw;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class CircularSawDialogContainer : MonoBehaviour
    {
        [field: SerializeField]
        // PORTED_RVA: 0x5143cc0
        // PORTED_RVA: 0x5143cc8
        public GameObject Root { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143cd0
        // PORTED_RVA: 0x5143cd8
        public Localize HeaderLocalize { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143ce0
        // PORTED_RVA: 0x5143ce8
        public WorkbenchDragBoxSlotContainer DragBoxSlotContainer { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143cf0
        // PORTED_RVA: 0x5143cf8
        public Transform InputInventoryCellsRoot { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143d00
        // PORTED_RVA: 0x5143d08
        public GameObject SkipButtonGo { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d10
        // PORTED_RVA: 0x5143d18
        public Button SkipButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d20
        // PORTED_RVA: 0x5143d28
        public CustomText SkipAmountLabel { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d30
        // PORTED_RVA: 0x5143d38
        public AdsButtonContainer AdsButtonContainer { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143d40
        // PORTED_RVA: 0x5143d48
        public CustomText ProgressTimerLabel { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d50
        // PORTED_RVA: 0x5143d58
        public Image ProgressBar { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143d60
        // PORTED_RVA: 0x5143d68
        public StateElementBase TipsOrTimerState { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d70
        // PORTED_RVA: 0x5143d78
        public StateElementBase TipsState { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d80
        // PORTED_RVA: 0x5143d88
        public StateElementBase FooterButtonsState { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143d90
        // PORTED_RVA: 0x5143d98
        public StateElementBase StartFillButtonState { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143da0
        // PORTED_RVA: 0x5143da8
        public StateElementBase WorkbenchInventoryState { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143db0
        // PORTED_RVA: 0x5143db8
        public Button StartButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143dc0
        // PORTED_RVA: 0x5143dc8
        public Button TakeAllButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143dd0
        // PORTED_RVA: 0x5143dd8
        public Button TakeDragBoxButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143de0
        // PORTED_RVA: 0x5143de8
        public Button AutoFillButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143df0
        // PORTED_RVA: 0x5143df8
        public Button RecipesButton { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x5143e00
        // PORTED_RVA: 0x5143e08
        public ButtonContainer UpgradeFurnitureButton { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143e10
        // PORTED_RVA: 0x5143e18
        public InventorySlotsController LootSlotsController { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143e20
        // PORTED_RVA: 0x5143e28
        public ScrollRect LootScroll { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143e30
        // PORTED_RVA: 0x5143e38
        public AlphaAnimation NotificationAnimation { get; private set; }
        [field: SerializeField]
        [field: SpaceAttribute]
        // PORTED_RVA: 0x5143e40
        // PORTED_RVA: 0x5143e48
        public Localize NotificationLabel { get; private set; }

        // PORTED_RVA: 0x5143e50
        public CircularSawDialogContainer()
        {
        }
    }
}
