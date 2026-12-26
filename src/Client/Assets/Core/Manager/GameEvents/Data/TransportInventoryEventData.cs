// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.TransportInventoryEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class TransportInventoryEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public const string Id = "transport_inventory";
        public readonly string TransportId;
        public readonly global::System.Collections.Generic.HashSet<string> DragBoxStackId;
        public readonly global::System.Collections.Generic.HashSet<string> ModuleStackId;
        public readonly global::System.Collections.Generic.HashSet<string> InventoryItems;

        // PORTED_RVA: 0x58a9028
        public string EventId => Id;

        // PORTED_RVA: 0x58a9068
        public TransportInventoryEventData(string transportId, global::System.Collections.Generic.HashSet<string> dragBoxStackId, global::System.Collections.Generic.HashSet<string> moduleStackId, global::System.Collections.Generic.HashSet<string> inventoryItems)
        {
            TransportId = transportId;
            DragBoxStackId = dragBoxStackId;
            ModuleStackId = moduleStackId;
            InventoryItems = inventoryItems;
        }
    }
}
