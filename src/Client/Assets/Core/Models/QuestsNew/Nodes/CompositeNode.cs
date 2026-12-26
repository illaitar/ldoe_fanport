// PORTED_CLASS: Assets.Core.Models.QuestsNew.Nodes.CompositeNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.QuestsNew.Nodes
{
    public abstract class CompositeNode : INode
    {
        // PORTED_RVA: 0x5c781a4
        public string NodeId { get; }

        // PORTED_RVA: 0x5c781ac
        // PORTED_RVA: 0x5c781b4
        public QuestNodeState State { get; protected set; }

        // PORTED_RVA: 0x5c781bc
        public bool IsNecessaryForComplete { get; }

        // PORTED_RVA: 0x5c781c4
        public IReadOnlyList<INode> Children { get; }

        // PORTED_RVA: 0x5c781cc
        protected CompositeNode(IDictionary<string, object> data, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
        {
            NodeId = data.GetString("id", string.Empty);
            IsNecessaryForComplete = data.GetBool("is_necessary_for_complete", true);
            Children = NodesFactory.CreateNodes(data.GetNodeList("nodes"), tasks, initNode);
        }

        public abstract bool CheckCompleteness();

        public abstract bool TryStart();

        // PORTED_RVA: 0x5c783fc
        public bool TryComplete(string taskId, List<INode> pathNodes)
        {
            if (State == QuestNodeState.Ready || State == QuestNodeState.InProcess)
            {
                if (Children.Any(childNode => childNode.TryComplete(taskId, pathNodes)))
                {
                    State = CalculateChildrenState();
                    pathNodes.Add(this);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c78a5c
        public void Reset()
        {
            State = QuestNodeState.Ready;
            foreach (INode child in Children)
            {
                child.Reset();
            }
        }

        // PORTED_RVA: 0x5c78d74
        public void Fail()
        {
            State = QuestNodeState.Failed;
            foreach (INode child in Children)
            {
                child.Fail();
            }
        }

        public abstract bool Reset(string taskId);

        public abstract bool TryFail(string taskId);

        // PORTED_RVA: 0x5c785a4
        protected QuestNodeState CalculateChildrenState()
        {
            bool hasFailed = false;
            bool hasReady = false;
            int inProgressCount = 0;

            foreach (INode child in Children)
            {
                if (child.State == QuestNodeState.Failed)
                {
                    hasFailed |= child.IsNecessaryForComplete;
                }

                if (child.State == QuestNodeState.InProcess)
                {
                    inProgressCount++;
                }

                hasReady |= child.State == QuestNodeState.Ready;
            }

            return CalculateChildrenState(hasFailed, hasReady, inProgressCount);
        }

        protected abstract QuestNodeState CalculateChildrenState(bool hasFailed, bool hasReady, int inProgressCount);
    }
}
