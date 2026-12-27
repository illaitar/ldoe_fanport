// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadChapterPartQuestInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public readonly struct TrophyRoadChapterPartQuestInfo : IQuestInfo, IIdentified
    {
        private readonly string _questId;
        private readonly ITrophyRoadChapterPart _currentPart;
        private readonly QuestsCollection _collection;

        // PORTED_RVA: 0x4df1a74
        public string Id => GetCurrentQuestInfo().Id;

        // PORTED_RVA: 0x4df1b3c
        public IQuestViewDescription Description => GetCurrentQuestInfo().Description;

        // PORTED_RVA: 0x4df1be8
        public bool IsActive => true;

        // PORTED_RVA: 0x4df1bf0
        public bool IsCompleted => GetQuestNodeState() == QuestNodeState.Completed;

        // PORTED_RVA: 0x4df1dac
        public bool InProgress => GetQuestNodeState() == QuestNodeState.InProcess;

        // PORTED_RVA: 0x4df1dc4
        public bool IsPinnedByPlayer => GetCurrentQuestInfo().IsPinnedByPlayer;

        // PORTED_RVA: 0x4df1e70
        public QuestNodeState QuestState => GetQuestNodeState();

        // PORTED_RVA: 0x4df1e74
        public TrophyRoadChapterPartQuestInfo(string questId, ITrophyRoadChapterPart currentPart, QuestsCollection collection)
        {
            _questId = questId;
            _currentPart = currentPart;
            _collection = collection;
        }

        // PORTED_RVA: 0x4df1b1c
        private IQuestInfo GetCurrentQuestInfo()
        {
            return _collection.GetQuestInfo(_questId);
        }

        // PORTED_RVA: 0x4df1eb8
        public IEnumerable<ITaskInfo> GetActiveTasksInfo()
        {
            if (!_currentPart.InProgress)
            {
                yield break;
            }
            foreach (ITask task in _collection.GetActiveQuest(_questId).GetActiveTasks())
            {
                yield return new TaskInfo(task);
            }
        }

        // PORTED_RVA: 0x4df1f74
        public IEnumerable<ITaskInfo> GetAllTaskInfo()
        {
            return GetCurrentQuestInfo().GetAllTaskInfo();
        }

        // PORTED_RVA: 0x4df2020
        public ITaskInfo GetPriorityActiveTaskInfo()
        {
            IEnumerable<ITaskInfo> activeTasks = GetActiveTasksInfo();
            ITaskInfo priorityTask = activeTasks.First();
            foreach (ITaskInfo task in activeTasks)
            {
                if (task.Description.SortOrder > priorityTask.Description.SortOrder)
                {
                    priorityTask = task;
                }
            }
            return priorityTask;
        }

        // PORTED_RVA: 0x4df24e8
        public ITaskInfo GetPriorityTaskInfo()
        {
            IEnumerable<ITaskInfo> allTasks = GetAllTaskInfo();
            ITaskInfo priorityTask = allTasks.First();
            foreach (ITaskInfo task in allTasks)
            {
                if (task.Description.SortOrder > priorityTask.Description.SortOrder)
                {
                    priorityTask = task;
                }
            }
            return priorityTask;
        }

        // PORTED_RVA: 0x4df29b0
        public float GetProgress()
        {
            return GetCurrentQuestInfo().GetProgress();
        }

        // PORTED_RVA: 0x4df2a5c
        public bool IsTaskCompleted(string taskId)
        {
            return GetCurrentQuestInfo().IsTaskCompleted(taskId);
        }

        // PORTED_RVA: 0x4df1c08
        private QuestNodeState GetQuestNodeState()
        {
            if (_currentPart.Completed)
            {
                return QuestNodeState.Completed;
            }
            if (_currentPart.InProgress)
            {
                return QuestNodeState.InProcess;
            }
            return GetCurrentQuestInfo().QuestState;
        }
    }
}
