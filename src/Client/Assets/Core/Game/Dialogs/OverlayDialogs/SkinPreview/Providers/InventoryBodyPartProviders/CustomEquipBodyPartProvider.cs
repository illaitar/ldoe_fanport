// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders.CustomEquipBodyPartProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Sync;
using Client.Models.References;
using LdoeClient.Models.Inventories;
using Models.Model.InventoryItem;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders
{
    public class CustomEquipBodyPartProvider : EquipBodyPartProvider
    {
        private readonly Descriptions<SyncInventoryItemViewDescription> _itemViewDescriptions;
        private readonly Dictionary<string, IInventoryItemDescription> _overrides = new Dictionary<string, IInventoryItemDescription>();

        // PORTED_RVA: 0x4f34d20
        public CustomEquipBodyPartProvider(RefWrapper<bool> isNaked, IInventoryModel equip, References references)
            : base(isNaked, equip, references)
        {
            _itemViewDescriptions = references.SyncInventoryItemViewDescriptions;
        }

        // PORTED_RVA: 0x4f34dd8
        public void SetOverride(string slotId, IInventoryItemDescription item)
        {
            if (item != null)
            {
                _overrides[slotId] = item;
            }
        }

        // PORTED_RVA: 0x4f34e54
        public override int GetBodyPart(string slotId, string bodyPart)
        {
            if (_overrides.ContainsKey(slotId))
            {
                return _itemViewDescriptions[_overrides[slotId].Id].Bodypart;
            }

            return base.GetBodyPart(slotId, bodyPart);
        }

        // PORTED_RVA: 0x4f35234
        public virtual void Clear()
        {
            _overrides.Clear();
        }
    }
}
