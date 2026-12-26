// PORTED_CLASS: Assets.Core.Models.QuestsNew.EmptyQuestInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.QuestsNew
{
    public readonly struct EmptyQuestInfo : IQuestInfo, IIdentified
    {
        private readonly IEnumerable<ITaskViewDescription> _tasks;

        // PORTED_RVA: 0x5c4d3a4
        public string Id { get; }

        // PORTED_RVA: 0x5c4d3ac
        public IQuestViewDescription Description { get; }

        // PORTED_RVA: 0x5c4d3b4
        public bool IsActive => false;

        // PORTED_RVA: 0x5c4d3bc
        public bool IsCompleted => false;

        // PORTED_RVA: 0x5c4d3c4
        public bool InProgress => false;

        // PORTED_RVA: 0x5c4d3cc
        public bool IsPinnedByPlayer => false;

        // PORTED_RVA: 0x5c4d3d4
        public QuestNodeState QuestState => QuestNodeState.Empty;

        // PORTED_RVA: 0x5c4d3dc
        public EmptyQuestInfo(string id, IQuestViewDescription description, IEnumerable<ITaskViewDescription> tasks)
        {
            Id = id;
            Description = description;
            _tasks = tasks;
        }

        // PORTED_RVA: 0x5c4d420
        public IEnumerable<ITaskInfo> GetActiveTasksInfo()
        {
            yield break;
        }

        // PORTED_RVA: 0x5c4d4dc
        public IEnumerable<ITaskInfo> GetAllTaskInfo()
        {
            foreach (ITaskViewDescription task in _tasks)
            {
                yield return new EmptyTaskInfo(task);
            }
        }

        // PORTED_RVA: 0x5c4d598
        public bool IsTaskCompleted(string taskId)
        {
            return false;
        }

        // PORTED_RVA: 0x5c4d5a0
        public ITaskInfo GetPriorityActiveTaskInfo()
        {
            return new EmptyTaskInfo(_tasks.First());
        }

        // PORTED_RVA: 0x5c4d704
        public ITaskInfo GetPriorityTaskInfo()
        {
            return new EmptyTaskInfo(_tasks.First());
        }

        // PORTED_RVA: 0x5c4d79c
        public float GetProgress()
        {
            return 0f;
        }
    }
}
