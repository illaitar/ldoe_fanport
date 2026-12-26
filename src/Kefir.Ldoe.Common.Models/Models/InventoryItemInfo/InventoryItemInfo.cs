// PORTED_CLASS: Models.InventoryItemInfo.InventoryItemInfo
using System.Collections.Generic;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Models.Model.InventoryItem;

namespace Models.InventoryItemInfo
{
    public class InventoryItemInfo : Described<IInventoryItemDescription>, IInventoryItemInfo, IDescribed<IInventoryItemDescription>, IIdentified
    {
        private int _amount;
        private readonly ICollection<string> _slots = new HashSet<string>();

        // PORTED_RVA: 0x8c0e870
        public int Amount => _amount;

        // PORTED_RVA: 0x8c0e9e0
        public int SlotsCount => _slots.Count;

        // PORTED_RVA: 0x8c0e7bc
        public InventoryItemInfo(string id, IInventoryItemDescription description)
            : base(id, description)
        {
        }

        // PORTED_RVA: 0x8c0e878
        public void ChangeAmount(int value)
        {
            _amount += value;
        }

        // PORTED_RVA: 0x8c0e888
        public void AddSlot(string slot)
        {
            _slots.Add(slot);
        }

        // PORTED_RVA: 0x8c0e934
        public void RemoveSlot(string slot)
        {
            _slots.Remove(slot);
        }
    }
}
