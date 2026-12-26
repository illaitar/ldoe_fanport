// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.MultiCatHouseContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class MultiCatHouseContainer : MonoBehaviour
    {
        public GameObject Root;
        [Space]
        public CustomText TitleLabel;
        [Space]
        public StateGroup AddCatOrFeedingPanelState;
        public StateGroup RemoveOrBuildButtonsStateGroup;
        public StateGroup AddCatOrBuildButtonsStateGroup;
        [Space]
        [SerializeField]
        public MultiCatHouseTabContainer[] TabContainers;
        [Space]
        public Button OpenCatListButton;
        public Button OpenCatListButtonDisabled;
        [Space]
        public Button RemoveCatButton;
        [Space]
        public CatFeedingContainer CatFeedingContainer;
        [Space]
        public Button FishInfoButton;
        public ButtonContainer UpgradeFurnitureButton;
        public Button OpenCraftButton;
        public Button OpenCraftBigButton;
        [Space]
        public NotificationContainer NotificationContainer;

        // PORTED_RVA: 0x516cf38
        public MultiCatHouseContainer()
        {
        }
    }
}
