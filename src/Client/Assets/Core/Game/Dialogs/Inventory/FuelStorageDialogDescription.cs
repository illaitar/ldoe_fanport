// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class FuelStorageDialogDescription : Description
    {
        // PORTED_RVA: 0x50441b8
        public string FuelStorageInventoryId { get; }

        // PORTED_RVA: 0x50441c0
        public string FuelStackTag { get; }

        // PORTED_RVA: 0x50441c8
        public string InventoryFullNotificationMessage { get; }

        // PORTED_RVA: 0x50441d0
        public Descriptions<FuelStorageTransportDescription> Transports { get; }

        // PORTED_RVA: 0x50441d8
        public IDictionary<string, object> FuelBehaviors { get; }

        // PORTED_RVA: 0x50435e0
        public FuelStorageDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FuelStorageInventoryId = descrNode.GetString("fuel_storage_inventory", string.Empty);
            FuelStackTag = descrNode.GetString("fuel_stack_tag", string.Empty);
            InventoryFullNotificationMessage = descrNode.GetString("inventory_full_notification_message", string.Empty);
            FuelBehaviors = RawNodeDetacher.DetachRawNode(descrNode.GetNode("fuel_behaviors"));
            Transports = CreateDescriptions<FuelStorageTransportDescription>(descrNode.GetNode("transports"));
        }
    }
}
