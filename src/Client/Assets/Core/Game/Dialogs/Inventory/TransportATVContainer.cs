// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportATVContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.DragBoxStorage;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportATVContainer : TransportContainerBase
    {
        // PORTED_RVA: 0x5080fa8
        [field: SerializeField]
        public StateElementBase InventoryState { get; private set; }

        // PORTED_RVA: 0x5080fb8
        [field: SerializeField]
        public Button EquipmentButton { get; private set; }

        // PORTED_RVA: 0x5080fc8
        [field: SerializeField]
        public Button DragBoxesButton { get; private set; }

        // PORTED_RVA: 0x5080fd8
        [field: Space]
        [field: SerializeField]
        public Transform StorageItemsRoot { get; private set; }

        // PORTED_RVA: 0x5080fe8
        [field: SerializeField]
        public Button TakeDragBoxButton { get; private set; }

        // PORTED_RVA: 0x5080ff8
        [field: Space]
        [field: SerializeField]
        public List<DragBoxStorageItemContainer> DragBoxListInventory { get; private set; }

        // PORTED_RVA: 0x5081008
        public TransportATVContainer()
        {
        }
    }
}
