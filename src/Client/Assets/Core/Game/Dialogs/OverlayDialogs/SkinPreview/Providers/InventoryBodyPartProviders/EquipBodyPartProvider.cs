// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders.EquipBodyPartProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.InventoryModels.Inventory.View;
using Client.Models.References;
using LdoeClient.Models.Inventories;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders
{
    public class EquipBodyPartProvider : IInventoryBodyPartProvider
    {
        private readonly References _references;
        private readonly IInventoryModel _equip;
        private readonly RefWrapper<bool> _isNaked;
        private readonly InventoryView _inventoryView;

        // PORTED_RVA: 0x4f2cfec
        public EquipBodyPartProvider(RefWrapper<bool> isNaked, IInventoryModel equip, References references)
        {
            _references = references;
            _equip = equip;
            _isNaked = isNaked;
            _inventoryView = references.SyncInventoryViews[equip?.Id ?? "equip"];
        }

        // PORTED_RVA: 0x4f34f98
        public virtual int GetBodyPart(string slotId, string bodyPart)
        {
            var slot = _equip?.GetSlot(slotId);
            if (slot != null && !_isNaked.Value && !slot.IsEmpty())
            {
                return _references.SyncInventoryItemViewDescriptions[slot.ItemDescription.Id].Bodypart;
            }

            return _inventoryView.Cells[slotId].Bodypart;
        }
    }
}
