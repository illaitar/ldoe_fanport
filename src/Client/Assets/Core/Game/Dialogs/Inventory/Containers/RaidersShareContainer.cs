// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.RaidersShareContainer
using Assets.Core.Game.Dialogs.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class RaidersShareContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public InventorySlotsController InventorySlots;
        [SpaceAttribute]
        public Image BarImage;
        [SpaceAttribute]
        public CustomText RaiderMessageLabel;
        public CustomText ReputationAmountLabel;
        public CustomText ShareButtonLabel;
        [SpaceAttribute]
        public Button ShareButton;

        // PORTED_RVA: 0x51449c0
        public RaidersShareContainer()
        {
        }
    }
}
