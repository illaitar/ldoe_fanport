// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidGridPath
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidGridPath
    {
        private readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> _opennedGridNodes;
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Builder.IBuilderModel _builderModel;
        private readonly global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel _emptyCell;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Builder.RaidGraph.GridNode, global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode> _pathNodes;
        private readonly global::System.Collections.Generic.Queue<global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode> _nodesForLook;

        // PORTED_RVA: 0x5ec4538
        public RaidGridPath(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> opennedGridNodes, global::Client.Models.References.References references, global::Assets.Core.Models.Builder.IBuilderModel builderModel, global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel emptyCell)
        {
            _opennedGridNodes = opennedGridNodes;
            _references = references;
            _builderModel = builderModel;
            _emptyCell = emptyCell;
            _pathNodes = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Builder.RaidGraph.GridNode, global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode>();
            _nodesForLook = new global::System.Collections.Generic.Queue<global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode>();
        }

        // PORTED_RVA: 0x5ec4674
        public void CalculatePathes(global::Assets.Core.Models.Builder.RaidGraph.GridNode startNode)
        {
            FillPathNodes();
            CalculateNodePathes(startNode);
        }

        // PORTED_RVA: 0x5ec8a58
        private void CalculateNodePathes(global::Assets.Core.Models.Builder.RaidGraph.GridNode startNode)
        {
            var startPathNode = _pathNodes[startNode];
            startPathNode.SetPathCostToZero();
            _nodesForLook.Enqueue(startPathNode);
            while (_nodesForLook.Count != 0)
            {
                var current = _nodesForLook.Dequeue();
                foreach (var transition in current.RoommateTransitions)
                {
                    var next = _pathNodes[transition.Node2];
                    double oldPower = next.PathPowerFromStart;
                    next.ComeFrom(current, transition);
                    if (next.PathPowerFromStart < oldPower)
                    {
                        _nodesForLook.Enqueue(next);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ec486c
        public global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode GetPathNode(global::Assets.Core.Models.Builder.RaidGraph.GridNode finishNode)
        {
            _pathNodes.TryGetValue(finishNode, out var pathNode);
            return pathNode;
        }

        // PORTED_RVA: 0x5ec88ac
        private void FillPathNodes()
        {
            foreach (var node in _opennedGridNodes)
            {
                var pathNode = new global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode(node);
                pathNode.FillTransitionsToOpennedNeighbours(_opennedGridNodes, _references, _builderModel, _emptyCell);
                _pathNodes[node] = pathNode;
            }
        }
    }
}
