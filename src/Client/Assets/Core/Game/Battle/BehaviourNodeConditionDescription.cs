// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeConditionDescription : BehaviourNodeDescription
    {
        public readonly List<IBehaviourConditionDescription> Conditions;
        public readonly List<int> SuccessConnections;
        public readonly List<int> FailConnections;

        // PORTED_RVA: 0x4a44938
        public BehaviourNodeConditionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SuccessConnections = descrNode.GetIntList("success_connections");
            FailConnections = descrNode.GetIntList("fail_connections");
            Conditions = (List<IBehaviourConditionDescription>)CreateDescriptionList(descrNode.GetNodeList("conditions"), BuildTypedDescription<IBehaviourConditionDescription>);
        }

        // PORTED_RVA: 0x4a44ca4
        protected override bool OnRun(BehaviourTreeContext treeContext)
        {
            foreach (IBehaviourConditionDescription condition in Conditions)
            {
                if (!condition.Check(treeContext.Player))
                {
                    foreach (int failNodeId in FailConnections)
                    {
                        if (!treeContext.TreeDescription.Nodes[failNodeId].Run(treeContext))
                        {
                            break;
                        }
                    }

                    treeContext.AddNodeStatus(this, BehaviourNodeStatus.Failure);
                    return false;
                }
            }

            foreach (int successNodeId in SuccessConnections)
            {
                if (!treeContext.TreeDescription.Nodes[successNodeId].Run(treeContext))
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
