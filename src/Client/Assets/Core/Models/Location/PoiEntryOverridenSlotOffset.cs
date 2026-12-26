// PORTED_CLASS: Assets.Core.Models.Location.PoiEntryOverridenSlotOffset
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class PoiEntryOverridenSlotOffset
    {
        // PORTED_RVA: 0x5d0b758
        // PORTED_RVA: 0x5d0b760
        public int SlotIndex { get; set; }
        // PORTED_RVA: 0x5d0b768
        // PORTED_RVA: 0x5d0b770
        public Vector2 Position { get; set; }
        // PORTED_RVA: 0x5d0b778
        // PORTED_RVA: 0x5d0b780
        public float Rotation { get; set; }

        // PORTED_RVA: 0x5d0b750
        public PoiEntryOverridenSlotOffset()
        {
        }
    }
}
