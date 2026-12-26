// PORTED_CLASS: Models.HidingZoneGroup.HidingZoneGroup
using System;
using System.Collections.Generic;

namespace Models.HidingZoneGroup
{
    public class HidingZoneGroup : IHidingZoneGroup
    {
        private readonly ICollection<ValueTuple<int, int>> _cells;

        // PORTED_RVA: 0x8c12688
        public HidingZoneGroup(ICollection<ValueTuple<int, int>> cells)
        {
            _cells = cells;
        }
    }
}
