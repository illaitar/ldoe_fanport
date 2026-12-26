// PORTED_CLASS: Models.HidingZoneGroups.HidingZoneGroups
using System;
using System.Collections.Generic;
using Models.HidingZoneGroup;

namespace Models.HidingZoneGroups
{
    public class HidingZoneGroups : IHidingZoneGroups
    {
        private readonly IDictionary<ValueTuple<int, int>, byte> _cellToGroupCache;
        private readonly IDictionary<byte, IHidingZoneGroup> _groups;
        private readonly IDictionary<IHidingZoneGroup, byte> _groupIndexes;

        // PORTED_RVA: 0x8c126b8
        public HidingZoneGroups(IDictionary<ValueTuple<int, int>, byte> cellToGroupCache, IDictionary<byte, IHidingZoneGroup> groups, IDictionary<IHidingZoneGroup, byte> groupIndexes)
        {
            _cellToGroupCache = cellToGroupCache;
            _groups = groups;
            _groupIndexes = groupIndexes;
        }

        // PORTED_RVA: 0x8c1290c
        public IHidingZoneGroup GetGroupByIndex(byte index)
        {
            return _groups[index];
        }

        // PORTED_RVA: 0x8c129b4
        public byte GetGroupIndexByGroup(IHidingZoneGroup group)
        {
            return _groupIndexes[group];
        }

        // PORTED_RVA: 0x8c12a5c
        public bool TryGetGroupByCell(int x, int y, out IHidingZoneGroup group)
        {
            if (TryGetGroupIndexByCell(x, y, out byte index))
            {
                group = GetGroupByIndex(index);
                return true;
            }
            group = null;
            return false;
        }

        // PORTED_RVA: 0x8c12abc
        public bool TryGetGroupIndexByCell(int x, int y, out byte index)
        {
            return _cellToGroupCache.TryGetValue(new ValueTuple<int, int>(x, y), out index);
        }
    }
}
