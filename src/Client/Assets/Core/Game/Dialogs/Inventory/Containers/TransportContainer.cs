// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TransportContainer
using Assets.Core.Game.Dialogs.Inventory;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TransportContainer : TransportContainerBase
    {
        [field: SpaceAttribute]
        [field: SerializeField]
        // PORTED_RVA: 0x5145320
        // PORTED_RVA: 0x5145328
        public TransportCargoCellController TransportCargoCellController { get; private set; }

        // PORTED_RVA: 0x5145330
        public TransportContainer()
        {
        }
    }
}
