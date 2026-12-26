// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.QuestsNew
{
    public readonly struct QuestInfo : IQuestInfo, IIdentified, IComparable<QuestInfo>
    {
        private readonly IQuest _questModel;

        // PORTED_RVA: 0x5c50494
        public string Id => _questModel.Id;

        // PORTED_RVA: 0x5c50538
        public IQuestViewDescription Description { get; }

        // PORTED_RVA: 0x5c50540
        public bool IsActive => true;

        // PORTED_RVA: 0x5c50548
        public bool IsCompleted => _questModel.State == QuestNodeState.Completed;

        // PORTED_RVA: 0x5c505f8
        public bool InProgress => _questModel.State == QuestNodeState.InProcess;

        // PORTED_RVA: 0x5c506a8
        public bool IsPinnedByPlayer => _questModel.IsPinnedByPlayer;

        // PORTED_RVA: 0x5c5074c
        public QuestNodeState QuestState => _questModel.State;

        // PORTED_RVA: 0x5c507f0
        public QuestInfo(IQuest questModel)
        {
            _questModel = questModel;
            Description = questModel.Description;
        }

        // PORTED_RVA: 0x5c508b4
        public IEnumerable<ITaskInfo> GetActiveTasksInfo()
        {
            foreach (ITask task in _questModel.GetActiveTasks())
            {
                yield return new TaskInfo(task);
            }
        }

        // PORTED_RVA: 0x5c50968
        public IEnumerable<ITaskInfo> GetAllTaskInfo()
        {
            foreach (ITask task in _questModel.Tasks.Values)
            {
                yield return new TaskInfo(task);
            }
        }

        // PORTED_RVA: 0x5c50a1c
        public ITaskInfo GetPriorityActiveTaskInfo()
        {
            IEnumerable<ITaskInfo> activeTasks = GetActiveTasksInfo();
            ITaskInfo best = activeTasks.First();
            foreach (ITaskInfo task in activeTasks)
            {
                if (task.Description.SortOrder > best.Description.SortOrder)
                {
                    best = task;
                }
            }
            return best;
        }

        // PORTED_RVA: 0x5c50ee4
        public ITaskInfo GetPriorityTaskInfo()
        {
            IEnumerable<ITaskInfo> allTasks = GetAllTaskInfo();
            ITaskInfo best = allTasks.First();
            foreach (ITaskInfo task in allTasks)
            {
                if (task.Description.SortOrder > best.Description.SortOrder)
                {
                    best = task;
                }
            }
            return best;
        }

        // PORTED_RVA: 0x5c513ac
        public float GetProgress()
        {
            int completed = _questModel.Tasks.Values.Count(task => task.State == TaskState.Completed);
            return (float)completed / _questModel.Tasks.Count;
        }

        // PORTED_RVA: 0x5c51698
        public bool IsTaskCompleted(string taskId)
        {
            return _questModel.Tasks[taskId].State == TaskState.Completed;
        }

        // PORTED_RVA: 0x5c5183c
        public int CompareTo(QuestInfo other)
        {
            if (IsPinnedByPlayer && !other.IsPinnedByPlayer)
            {
                return -1;
            }
            if (!IsPinnedByPlayer && other.IsPinnedByPlayer)
            {
                return 1;
            }
            return QuestViewOrder.Compare(Description, other.Description);
        }
    }
}
