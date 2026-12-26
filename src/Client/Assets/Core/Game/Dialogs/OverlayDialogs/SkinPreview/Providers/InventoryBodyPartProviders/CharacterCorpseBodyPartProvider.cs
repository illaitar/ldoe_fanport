// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders.CharacterCorpseBodyPartProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.Inventory.View;
using Client.Models.References;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Inventories;
using Models.Model.Slot;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders
{
    public class CharacterCorpseBodyPartProvider : IInventoryBodyPartProvider
    {
        private readonly global::Framework.Legacy.Core.Collection.IReadOnlyCollection<ISlotDescription> _slotDescriptions;
        private readonly IEnumerable<string> _equippedSlotIds;
        private readonly IInventoryModel _lootInventory;
        private readonly InventoryView _inventoryView;
        private readonly References _references;

        // PORTED_RVA: 0x4f343e4
        public CharacterCorpseBodyPartProvider(LootContainerEntityModel lootContainer, References references)
        {
            _slotDescriptions = lootContainer.EntityForBehavior.Context.References.Get<ISlotDescription>("slots");
            _equippedSlotIds = lootContainer.EquipSlots;
            _lootInventory = lootContainer.Inventory;
            _inventoryView = references.SyncInventoryViews["equip"];
            _references = references;
        }

        // PORTED_RVA: 0x4f34660
        public int GetBodyPart(string slotId, string bodyPart)
        {
            var slotDescription = _slotDescriptions[slotId];
            foreach (var equippedSlotId in _equippedSlotIds)
            {
                var slot = _lootInventory.GetSlot(equippedSlotId);
                if (slot != null && !slot.IsEmpty() && slotDescription.CheckItem(slot.ItemDescription))
                {
                    return _references.SyncInventoryItemViewDescriptions[slot.ItemDescription.Id].Bodypart;
                }
            }

            return _inventoryView.Cells[slotId].Bodypart;
        }
    }
}
