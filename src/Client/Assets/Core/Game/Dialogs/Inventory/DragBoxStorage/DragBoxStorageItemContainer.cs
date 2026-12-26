// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxStorage.DragBoxStorageItemContainer
using Assets.Core.Game.UI.State;
using Client.UI.Common.ClickHoldController;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.DragBoxStorage
{
    public class DragBoxStorageItemContainer : MonoBehaviour
    {
        [field: SerializeField]
        // PORTED_RVA: 0x50f49ec
        // PORTED_RVA: 0x50f49f4
        public GameObject Root { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f49fc
        // PORTED_RVA: 0x50f4a04
        public Image Image { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4a0c
        // PORTED_RVA: 0x50f4a14
        public Localize Name { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4a1c
        // PORTED_RVA: 0x50f4a24
        public StateElementBase EmptyState { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4a2c
        // PORTED_RVA: 0x50f4a34
        public StateElementBase SelectedState { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4a3c
        // PORTED_RVA: 0x50f4a44
        public GuiClickController SelectItemGuiClickController { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x50f4a4c
        // PORTED_RVA: 0x50f4a54
        public StateElementBase ActiveState { get; private set; }

        // PORTED_RVA: 0x50f4a5c
        public DragBoxStorageItemContainer()
        {
        }
    }
}
