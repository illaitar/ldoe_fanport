// PORTED_CLASS: Assets.Core.Models.QuestsNew.Nodes.SingleNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.QuestsNew.Nodes
{
    public sealed class SingleNode : INode
    {
        private static readonly IReadOnlyList<INode> _emptyChildrenList = new List<INode>();
        private readonly ITask _task;

        // PORTED_RVA: 0x5c7af74
        public string NodeId { get; }

        // PORTED_RVA: 0x5c7af7c
        public string TaskId { get; }

        // PORTED_RVA: 0x5c7af84
        // PORTED_RVA: 0x5c7af8c
        public QuestNodeState State { get; private set; }

        // PORTED_RVA: 0x5c7af94
        public bool IsNecessaryForComplete { get; }

        // PORTED_RVA: 0x5c7af9c
        public IReadOnlyList<INode> Children => _emptyChildrenList;

        // PORTED_RVA: 0x5c7a088
        public SingleNode(IDictionary<string, object> descrNode, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
        {
            NodeId = descrNode.GetString("id", string.Empty);
            TaskId = descrNode.GetString("task", string.Empty);
            IsNecessaryForComplete = descrNode.GetBool("is_necessary_for_complete", true);
            _task = tasks[TaskId];
            State = CalculateState();
        }

        // PORTED_RVA: 0x5c7b0bc
        public bool TryStart()
        {
            if (State == QuestNodeState.InProcess || State == QuestNodeState.Completed || State == QuestNodeState.Failed)
            {
                return State == QuestNodeState.InProcess;
            }

            State = QuestNodeState.InProcess;
            _task.Start();
            return true;
        }

        // PORTED_RVA: 0x5c7b18c
        public bool TryComplete(string taskId, List<INode> pathNodes)
        {
            if (_task.Id != taskId)
            {
                return false;
            }

            State = QuestNodeState.Completed;
            _task.Complete();
            pathNodes.Add(this);
            return true;
        }

        // PORTED_RVA: 0x5c7b338
        public bool Reset(string taskId)
        {
            if (_task.Id == taskId)
            {
                Reset();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5c7b400
        public void Reset()
        {
            State = QuestNodeState.Ready;
            _task.Reset();
        }

        // PORTED_RVA: 0x5c7b4ac
        public bool TryFail(string taskId)
        {
            if (_task.Id == taskId)
            {
                Fail();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5c7b574
        public void Fail()
        {
            State = QuestNodeState.Failed;
            _task.Fail();
        }

        // PORTED_RVA: 0x5c7b620
        public bool CheckCompleteness()
        {
            return _task.CheckCompleteness();
        }

        // PORTED_RVA: 0x5c7aff4
        private QuestNodeState CalculateState()
        {
            switch (_task.State)
            {
                case TaskState.Paused:
                case TaskState.InProcess:
                    return QuestNodeState.InProcess;
                case TaskState.Completed:
                    return QuestNodeState.Completed;
                case TaskState.Failed:
                    return QuestNodeState.Failed;
                default:
                    return QuestNodeState.Ready;
            }
        }
    }
}
