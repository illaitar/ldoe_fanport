// PORTED_CLASS: Assets.Core.Models.QuestsNew.Nodes.ParallelNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.QuestsNew.Nodes
{
    public sealed class ParallelNode : CompositeNode
    {
        // PORTED_RVA: 0x5c7a230
        public ParallelNode(IDictionary<string, object> data, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
            : base(data, tasks, initNode)
        {
            State = CalculateChildrenState();
        }

        // PORTED_RVA: 0x5c7a2d4
        public override bool CheckCompleteness()
        {
            return Children.All(childNode => childNode.CheckCompleteness());
        }

        // PORTED_RVA: 0x5c7a3d0
        public override bool TryStart()
        {
            if (State == QuestNodeState.InProcess)
            {
                return true;
            }

            if (State != QuestNodeState.Ready)
            {
                return false;
            }

            bool started = false;
            foreach (INode child in Children)
            {
                if (child.State == QuestNodeState.Ready)
                {
                    started |= child.TryStart();
                }
            }

            State = CalculateChildrenState();
            return started;
        }

        // PORTED_RVA: 0x5c7a7a4
        public override bool Reset(string taskId)
        {
            foreach (INode child in Children)
            {
                if (child.Reset(taskId))
                {
                    State = CalculateChildrenState();
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c7aaf0
        public override bool TryFail(string taskId)
        {
            foreach (INode child in Children)
            {
                if (child.TryFail(taskId))
                {
                    State = CalculateChildrenState();
                    return State == QuestNodeState.Failed;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c7ae40
        protected override QuestNodeState CalculateChildrenState(bool hasFailed, bool hasReady, int inProgressCount)
        {
            if (hasFailed)
            {
                return QuestNodeState.Failed;
            }

            if (hasReady)
            {
                return QuestNodeState.Ready;
            }

            return inProgressCount > 0 ? QuestNodeState.InProcess : QuestNodeState.Completed;
        }
    }
}
