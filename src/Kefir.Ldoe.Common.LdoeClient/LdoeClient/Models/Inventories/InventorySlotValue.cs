// PORTED_CLASS: LdoeClient.Models.Inventories.InventorySlotValue
using System;

namespace LdoeClient.Models.Inventories
{
    public class InventorySlotValue : IEquatable<InventorySlotValue>
    {
        private readonly IInventoryModel _inventory;
        private readonly ISlotModel _slot;

        // PORTED_RVA: 0x898939c
        public IInventoryModel Inventory => _inventory;

        // PORTED_RVA: 0x89893a4
        public ISlotModel Slot => _slot;

        // PORTED_RVA: 0x8989358
        public InventorySlotValue(IInventoryModel inventory, ISlotModel slot)
        {
            _inventory = inventory;
            _slot = slot;
        }

        // PORTED_RVA: 0x89893ac
        public static bool operator ==(InventorySlotValue obj1, InventorySlotValue obj2)
        {
            if (ReferenceEquals(obj1, null) && ReferenceEquals(obj2, null))
            {
                return true;
            }

            if (ReferenceEquals(obj1, null) || ReferenceEquals(obj2, null))
            {
                return false;
            }

            return obj1.Equals(obj2);
        }

        // PORTED_RVA: 0x8989418
        public static bool operator !=(InventorySlotValue obj1, InventorySlotValue obj2)
        {
            return !(obj1 == obj2);
        }

        // PORTED_RVA: 0x89893e8
        public bool Equals(InventorySlotValue other)
        {
            if (ReferenceEquals(other, null))
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return _slot == other._slot;
        }

        // PORTED_RVA: 0x8989454
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((InventorySlotValue)obj);
        }

        // PORTED_RVA: 0x8989550
        public override int GetHashCode()
        {
            return _slot != null ? _slot.GetHashCode() : 0;
        }
    }
}
