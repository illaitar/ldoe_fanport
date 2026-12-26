// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.Path
{
    public class RaidGridPathNode
    {
        private readonly global::Assets.Core.Models.Builder.RaidGraph.GridNode _node;
        private double _pathPowerFromStart;
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> _pathToThisNode;
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> _roommateTransitions;

        public double PathPowerFromStart
        {
            // PORTED_RVA: 0x5ed625c
            get => _pathPowerFromStart;
        }

        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> PathToThisNode
        {
            // PORTED_RVA: 0x5ed6264
            get => _pathToThisNode;
        }

        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> RoommateTransitions
        {
            // PORTED_RVA: 0x5ed626c
            get => _roommateTransitions;
        }

        // PORTED_RVA: 0x5ec8ce0
        public RaidGridPathNode(global::Assets.Core.Models.Builder.RaidGraph.GridNode node)
        {
            _pathPowerFromStart = double.PositiveInfinity;
            _pathToThisNode = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
            _node = node;
        }

        // PORTED_RVA: 0x5ec8ce0
        public void SetPathCostToZero()
        {
            _pathPowerFromStart = 0;
        }

        // PORTED_RVA: 0x5ec8e94
        public void FillTransitionsToOpennedNeighbours(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> opennedGridNodes, global::Client.Models.References.References references, global::Assets.Core.Models.Builder.IBuilderModel builderModel, global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel emptyCell)
        {
            _roommateTransitions = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
            foreach (global::Assets.Core.Models.Builder.RaidGraph.GridNode neighbour in _node.Neighbours)
            {
                if (opennedGridNodes.Contains(neighbour))
                {
                    var wall = global::Assets.Core.Models.Builder.RaidGraph.GridTransition.GetWallCell(_node, neighbour, builderModel, emptyCell);
                    _roommateTransitions.Add(new global::Assets.Core.Models.Builder.RaidGraph.GridTransition(references.RaidBreakPrices, builderModel, _node, neighbour, wall));
                }
            }
        }

        // PORTED_RVA: 0x5ec8ce8
        public void ComeFrom(global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode currentPathNode, global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            double newCost = currentPathNode.PathPowerFromStart + transition.FullPower;
            if (newCost < _pathPowerFromStart)
            {
                _pathToThisNode = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>(currentPathNode.PathToThisNode);
                _pathToThisNode.Add(transition);
                _pathPowerFromStart = newCost;
            }
        }

        // PORTED_RVA: 0x5ed6200
        public void Clear()
        {
            _pathToThisNode.Clear();
            _pathPowerFromStart = double.PositiveInfinity;
        }
    }
}
