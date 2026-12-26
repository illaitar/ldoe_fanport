// PORTED_CLASS: Models.HidingZoneGroupsBuilder.HidingZoneGroupsBuilder
using System;
using System.Collections.Generic;
using Models.HidingZoneGrid;
using Models.HidingZoneGroup;
using Models.HidingZoneGroups;
using Models.Utils.Heap;

namespace Models.HidingZoneGroupsBuilder
{
    public class HidingZoneGroupsBuilder : IHidingZoneGroupsBuilder
    {
        private readonly IHidingZoneGrid _hidingZoneGrid;
        private IHidingZoneGroups _hidingZoneGroups;
        private readonly IDictionary<ValueTuple<int, int>, byte> _cellToGroupCache = new Dictionary<ValueTuple<int, int>, byte>();
        private readonly IDictionary<byte, IHidingZoneGroup> _groups = new Dictionary<byte, IHidingZoneGroup>();
        private readonly IDictionary<IHidingZoneGroup, byte> _groupIndexes = new Dictionary<IHidingZoneGroup, byte>();
        private readonly IHeap<ValueTuple<int, int, bool>> _priorityQueue = new BinarySetHeap<ValueTuple<int, int, bool>>(PriorityQueueComparator);
        private readonly ICollection<ValueTuple<int, int>> _used = new HashSet<ValueTuple<int, int>>();
        private byte _groupIndex;
        private bool _groupInitializing;
        private ICollection<ValueTuple<int, int>> _groupCells;
        private readonly IList<ValueTuple<Func<int, int, bool>, int, int>> _iterateRules;

        // PORTED_RVA: 0x8c11210
        public HidingZoneGroupsBuilder(IHidingZoneGrid hidingZoneGrid)
        {
            _hidingZoneGrid = hidingZoneGrid;
            _iterateRules = new List<ValueTuple<Func<int, int, bool>, int, int>>
            {
                new ValueTuple<Func<int, int, bool>, int, int>((x, y) => x > 0, -1, 0),
                new ValueTuple<Func<int, int, bool>, int, int>((x, y) => x + 1 < _hidingZoneGrid.Width, 1, 0),
                new ValueTuple<Func<int, int, bool>, int, int>((x, y) => y > 0, 0, -1),
                new ValueTuple<Func<int, int, bool>, int, int>((x, y) => y + 1 < _hidingZoneGrid.Height, 0, 1)
            };
        }

        // PORTED_RVA: 0x8c11824
        public void PrepareInitialize()
        {
            bool isSet = _hidingZoneGrid.IsSet(0, 0);
            _priorityQueue.Insert(new ValueTuple<int, int, bool>(0, 0, isSet));
            _used.Add(new ValueTuple<int, int>(0, 0));
        }

        // PORTED_RVA: 0x8c11a50
        public void InitializeChunk(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_priorityQueue.IsEmpty)
                {
                    break;
                }
                ValueTuple<int, int, bool> item = _priorityQueue.GetMax();
                _priorityQueue.RemoveMax();
                IterateStep(item.Item1, item.Item2, item.Item3);
            }
            if (_priorityQueue.IsEmpty && _groupInitializing)
            {
                StopInitializeGroup();
            }
        }

        // PORTED_RVA: 0x8c124e0
        public void Build()
        {
            _hidingZoneGroups = BuildGroups(_cellToGroupCache, _groups, _groupIndexes);
        }

        // PORTED_RVA: 0x8c12578
        public IHidingZoneGroups GetResult()
        {
            return _hidingZoneGroups;
        }

        // PORTED_RVA: 0x8c11c9c
        private void IterateStep(int x, int y, bool isSet)
        {
            if (!_groupInitializing && isSet)
            {
                StartInitializeGroup();
            }
            else if (_groupInitializing && !isSet)
            {
                StopInitializeGroup();
            }

            if (isSet)
            {
                ValueTuple<int, int> cell = new ValueTuple<int, int>(x, y);
                _cellToGroupCache.Add(cell, _groupIndex);
                _groupCells.Add(cell);
            }

            foreach (ValueTuple<Func<int, int, bool>, int, int> rule in _iterateRules)
            {
                if (rule.Item1(x, y))
                {
                    int nx = x + rule.Item2;
                    int ny = y + rule.Item3;
                    ValueTuple<int, int> neighbor = new ValueTuple<int, int>(nx, ny);
                    if (!_used.Contains(neighbor))
                    {
                        bool neighborIsSet = _hidingZoneGrid.IsSet(nx, ny);
                        _priorityQueue.Insert(new ValueTuple<int, int, bool>(nx, ny, neighborIsSet));
                        _used.Add(neighbor);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c12580
        private void StartInitializeGroup()
        {
            _groupInitializing = true;
            _groupCells = new HashSet<ValueTuple<int, int>>();
        }

        // PORTED_RVA: 0x8c12374
        private void StopInitializeGroup()
        {
            IHidingZoneGroup group = BuildGroup(_groupCells);
            _groups.Add(_groupIndex, group);
            _groupIndexes.Add(group, _groupIndex);
            _groupInitializing = false;
            _groupCells = null;
            _groupIndex++;
        }

        // PORTED_RVA: 0x8c1266c
        private static int PriorityQueueComparator(ValueTuple<int, int, bool> first, ValueTuple<int, int, bool> second)
        {
            if (first.Item3 == second.Item3)
            {
                return 0;
            }
            return first.Item3 ? -1 : 1;
        }

        // PORTED_RVA: 0x8c12604
        private IHidingZoneGroup BuildGroup(ICollection<ValueTuple<int, int>> cells)
        {
            return new HidingZoneGroup.HidingZoneGroup(cells);
        }

        // PORTED_RVA: 0x8c12508
        private IHidingZoneGroups BuildGroups(IDictionary<ValueTuple<int, int>, byte> cellToGroupCache, IDictionary<byte, IHidingZoneGroup> groups, IDictionary<IHidingZoneGroup, byte> groupIndexes)
        {
            return new HidingZoneGroups.HidingZoneGroups(cellToGroupCache, groups, groupIndexes);
        }
    }
}
