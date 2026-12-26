// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeDynamicDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeDynamicDescription : BehaviourNodeDescription
    {
        public readonly List<int> ConnectedNodes;

        // PORTED_RVA: 0x4a45084
        public BehaviourNodeDynamicDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ConnectedNodes = descrNode.GetIntList("connections");
        }

        // PORTED_RVA: 0x4a450f4
        protected override bool OnRun(BehaviourTreeContext treeContext)
        {
            treeContext.AddCurrentNode(this);
            foreach (int nodeId in ConnectedNodes)
            {
                if (!treeContext.TreeDescription.Nodes[nodeId].Run(treeContext))
                {
                    treeContext.AddNodeStatus(this, BehaviourNodeStatus.Failure);
                    return false;
                }
            }

            treeContext.AddNodeStatus(this, BehaviourNodeStatus.Success);
            return true;
        }
    }
}
