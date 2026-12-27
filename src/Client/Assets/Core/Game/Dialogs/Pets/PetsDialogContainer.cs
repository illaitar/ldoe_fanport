// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsDialogContainer
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Pets.Info;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public Transform RootTransform;

        [Space]
        public Button CloseButton;

        [Space]
        public PetInfoController PetInfo;
        public PetsSortDropdownController PetsSortDropdown;

        [Space]
        public CustomText FeedingTimeLabel;
        public CustomText WalkAroundLabel;

        [Space]
        public ScrollRect Scroll;

        [Space]
        public DragAndDropCellController DragAndDropCell;

        [Space]
        public InventorySlotsController AllSlots;
        public InventorySlotsController WalkAroundSlots;
        public InventorySlotsController WithYouSlots;

        // PORTED_RVA: 0x4ee97b4, 0x4ee97bc
        [field: SerializeField]
        public ButtonContainer UpgradeButton { get; private set; }

        // PORTED_RVA: 0x4ee97c4
        public PetsDialogContainer()
        {
        }
    }
}
