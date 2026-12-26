// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidPathMoveToTransition
    {
        private readonly global::Assets.Core.Models.Builder.RaidGraph.GridTransition _transition;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode _pathNode;

        public double PathPower
        {
            // PORTED_RVA: 0x5ec3848
            get => _pathNode.PathPowerFromStart;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition Transition
        {
            // PORTED_RVA: 0x5ed503c
            get => _transition;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode PathNode
        {
            // PORTED_RVA: 0x5ed5044
            get => _pathNode;
        }

        // PORTED_RVA: 0x5ec4b64
        public RaidPathMoveToTransition(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition, global::Assets.Core.Models.Builder.RaidGraph.Path.RaidGridPathNode pathNode)
        {
            _transition = transition;
            _pathNode = pathNode;
        }
    }
}
