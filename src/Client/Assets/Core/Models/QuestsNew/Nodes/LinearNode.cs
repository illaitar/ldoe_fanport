// PORTED_CLASS: Assets.Core.Models.QuestsNew.Nodes.LinearNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.QuestsNew.Nodes
{
    public sealed class LinearNode : CompositeNode
    {
        // PORTED_RVA: 0x5c7913c
        public LinearNode(IDictionary<string, object> data, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
            : base(data, tasks, initNode)
        {
            State = CalculateChildrenState();
        }

        // PORTED_RVA: 0x5c7915c
        public override bool CheckCompleteness()
        {
            return Children.Last().CheckCompleteness();
        }

        // PORTED_RVA: 0x5c79220
        public override bool TryStart()
        {
            if (State == QuestNodeState.InProcess || State == QuestNodeState.Completed || State == QuestNodeState.Failed)
            {
                return State == QuestNodeState.InProcess;
            }

            INode readyNode = null;
            for (int i = Children.Count - 1; i >= 0; i--)
            {
                QuestNodeState childState = Children[i].State;
                if (childState == QuestNodeState.Ready)
                {
                    readyNode = Children[i];
                }
                else if (childState == QuestNodeState.Completed)
                {
                    if (readyNode == null)
                    {
                        return false;
                    }

                    if (!readyNode.TryStart())
                    {
                        return false;
                    }

                    State = QuestNodeState.InProcess;
                    return true;
                }
            }

            if (!Children.First().TryStart())
            {
                return false;
            }

            State = QuestNodeState.InProcess;
            return true;
        }

        // PORTED_RVA: 0x5c79530
        public override bool Reset(string taskId)
        {
            int index = 0;
            foreach (INode child in Children)
            {
                if (child.Reset(taskId))
                {
                    foreach (INode trailing in Children.TakeLast(Children.Count - index - 1))
                    {
                        trailing.Reset();
                    }

                    State = CalculateChildrenState();
                    return true;
                }

                index++;
            }

            return false;
        }

        // PORTED_RVA: 0x5c79bc4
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

        // PORTED_RVA: 0x5c79f14
        protected override QuestNodeState CalculateChildrenState(bool hasFailed, bool hasReady, int inProgressCount)
        {
            if (hasFailed)
            {
                return QuestNodeState.Failed;
            }

            if (inProgressCount == 1)
            {
                return QuestNodeState.InProcess;
            }

            return hasReady ? QuestNodeState.Ready : QuestNodeState.Completed;
        }
    }
}
