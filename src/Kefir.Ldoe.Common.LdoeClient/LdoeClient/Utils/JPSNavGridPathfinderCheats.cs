// PORTED_CLASS: LdoeClient.Utils.JPSNavGridPathfinderCheats
using System.Collections.Generic;
using Models.Maths;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridPathfinder;
using Models.NavigationGrid.NavGridPathfinder.JPSNavGridPathNode;
using Models.Utils.Heap;

namespace LdoeClient.Utils
{
    public class JPSNavGridPathfinderCheats : NavGridPathfinder
    {
        private readonly int _maxSearchDistance;
        private readonly IHeap<IJPSNavGridPathNode> _queue;
        private readonly IDictionary<int, IJPSNavGridPathNode> _openedNodes;
        private readonly IDictionary<int, IJPSNavGridPathNode> _closedNodes;
        private readonly IList<Int2> _neighbors;
        private readonly IList<Int2> _recovery;
        private readonly IList<Int2> _neightborsOffsets;

        // PORTED_RVA: 0x8923498
        public JPSNavGridPathfinderCheats(INavGrid navGrid)
            : base(navGrid)
        {
            _queue = new BinarySetHeap<IJPSNavGridPathNode>(HeapComparator);
            _openedNodes = new Dictionary<int, IJPSNavGridPathNode>();
            _closedNodes = new Dictionary<int, IJPSNavGridPathNode>();
            _neighbors = new List<Int2>();
            _recovery = new List<Int2>();
            _neightborsOffsets = new List<Int2>
            {
                new Int2(0, 1),
                new Int2(1, 1),
                new Int2(1, 0),
                new Int2(1, -1),
                new Int2(0, -1),
                new Int2(-1, -1),
                new Int2(-1, 0),
                new Int2(-1, 1),
            };
            _maxSearchDistance = 90000;
        }

        // PORTED_RVA: 0x8923a20
        private static int HeapComparator(IJPSNavGridPathNode first, IJPSNavGridPathNode second)
        {
            return first.F - second.F;
        }
    }
}
