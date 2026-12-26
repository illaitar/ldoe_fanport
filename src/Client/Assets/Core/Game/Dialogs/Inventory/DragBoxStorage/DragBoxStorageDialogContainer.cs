// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxStorage.DragBoxStorageDialogContainer
using Assets.Core.Game.Battle.Gui.InventoryUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.DragBoxStorage
{
    public class DragBoxStorageDialogContainer : MonoBehaviour
    {
        [field: SerializeField]
        // PORTED_RVA: 0x50f4974
        // PORTED_RVA: 0x50f497c
        public GameObject Root { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4984
        // PORTED_RVA: 0x50f498c
        public CustomText Title { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4994
        // PORTED_RVA: 0x50f499c
        public Image TitleIcon { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f49a4
        // PORTED_RVA: 0x50f49ac
        public Transform StorageItemsRoot { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f49b4
        // PORTED_RVA: 0x50f49bc
        public Button TakeDragBoxButton { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f49c4
        // PORTED_RVA: 0x50f49cc
        public ButtonContainer UpgradeFurnitureButton { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f49d4
        // PORTED_RVA: 0x50f49dc
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x50f49e4
        public DragBoxStorageDialogContainer()
        {
        }
    }
}
