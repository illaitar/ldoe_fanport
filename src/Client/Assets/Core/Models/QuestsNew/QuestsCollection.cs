// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestsCollection
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.QuestsNew
{
    public class QuestsCollection : IModel, ISerializableObject
    {
        private readonly EntityContext _entityContext;
        private readonly IDictionary<string, IQuest> _activeQuests = new Dictionary<string, IQuest>();
        private bool _inited;

        // PORTED_RVA: 0x5c59610
        // PORTED_RVA: 0x5c596c0
        public event Action<string, bool> QuestPinned;

        // PORTED_RVA: 0x5c59770
        // PORTED_RVA: 0x5c59820
        public event Action<string> QuestStarted;

        // PORTED_RVA: 0x5c598d0
        // PORTED_RVA: 0x5c59980
        public event Action<string> QuestCompleted;

        // PORTED_RVA: 0x5c59a30
        // PORTED_RVA: 0x5c59ae0
        public event Action<string, string> TaskStarted;

        // PORTED_RVA: 0x5c59b90
        // PORTED_RVA: 0x5c59c40
        public event Action<string, string> TaskChanged;

        // PORTED_RVA: 0x5c59cf0
        // PORTED_RVA: 0x5c59da0
        public event Action<string, string> TaskStateChanged;

        // PORTED_RVA: 0x5c59e50
        // PORTED_RVA: 0x5c59f00
        public event Action<string, string> TaskCompleted;

        // PORTED_RVA: 0x5c59fb0
        // PORTED_RVA: 0x5c5a060
        public event Action<string, string> TaskProgressChanged;

        // PORTED_RVA: 0x5c5a110
        // PORTED_RVA: 0x5c5a1c0
        public event Action<IQuest> CancelEvent;

        // PORTED_RVA: 0x5c5a270
        // PORTED_RVA: 0x5c5a320
        public event Action<IQuestInfo> AddEvent;

        // PORTED_RVA: 0x5c5a3d0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c5a3d8
        public IDictionary<string, IQuest> ActiveQuests => _activeQuests;

        // PORTED_RVA: 0x5c5a3e0
        // PORTED_RVA: 0x5c5a3e8
        public int ViewControllerExpandState { get; set; } = 1;

        // PORTED_RVA: 0x5c5a3f0
        public QuestsCollection(QuestCatalog catalog, IDictionary<string, object> initNode, EntityContext entityContext)
        {
            _entityContext = entityContext;
            foreach (string questId in initNode.Keys)
            {
                if (!catalog.Contains(questId))
                {
                    continue;
                }

                IDictionary<string, object> questNode = initNode.GetNode(questId);
                QuestNodeState state = questNode.ContainsKey("state")
                    ? (QuestNodeState)questNode.GetInt("state", 0)
                    : QuestNodeState.Ready;
                _activeQuests[questId] = catalog.Create(questId, questNode, state, entityContext);
            }
        }

        // PORTED_RVA: 0x5c5a930
        public void Init()
        {
            if (_inited)
            {
                return;
            }
            _inited = true;

            using (_activeQuests.Values.ToListFromPool(out List<IQuest> quests))
            {
                foreach (IQuest quest in quests)
                {
                    if (_activeQuests.TryGetValue(quest.Id, out IQuest current) && current == quest)
                    {
                        quest.Init();
                        AttachQuest(quest);
                    }
                }
                _entityContext.ModelView.SecondsRate.OnTick += OnTickRate;
            }
        }

        // PORTED_RVA: 0x5c5adc0
        private void AttachQuest(IQuest quest)
        {
            quest.QuestPinned += OnQuestPinned;
            quest.QuestStartedEvent += OnQuestStarted;
            quest.QuestFinishedEvent += OnQuestCompleted;
            quest.TaskStartedEvent += OnTaskStarted;
            quest.TaskChangedEvent += OnTaskChanged;
            quest.TaskStateChangedEvent += OnTaskStateChanged;
            quest.TaskFinishedEvent += OnTaskCompleted;
            quest.TaskProgressChanged += OnTaskProgressChanged;
        }

        // PORTED_RVA: 0x5c5b2d8
        private void DetachQuest(IQuest quest)
        {
            quest.QuestPinned -= OnQuestPinned;
            quest.QuestStartedEvent -= OnQuestStarted;
            quest.QuestFinishedEvent -= OnQuestCompleted;
            quest.TaskStartedEvent -= OnTaskStarted;
            quest.TaskChangedEvent -= OnTaskChanged;
            quest.TaskStateChangedEvent -= OnTaskStateChanged;
            quest.TaskFinishedEvent -= OnTaskCompleted;
            quest.TaskProgressChanged -= OnTaskProgressChanged;
        }

        // PORTED_RVA: 0x5c5b7f4
        private void OnQuestPinned(string questId, bool isPinned)
        {
            QuestPinned?.Invoke(questId, isPinned);
        }

        // PORTED_RVA: 0x5c5b814
        private void OnTickRate()
        {
            using (GetExpiredQuests().ToListFromPool(out List<string> expiredQuests))
            {
                foreach (string questId in expiredQuests)
                {
                    CancelQuest(questId);
                }
            }
        }

        // PORTED_RVA: 0x5c5b9fc
        private IEnumerable<string> GetExpiredQuests()
        {
            foreach (IQuest quest in _activeQuests.Values)
            {
                if (quest.ExpiringCheck())
                {
                    yield return quest.Id;
                }
            }
        }

        // PORTED_RVA: 0x5c5bce8
        public bool IsQuestComplete(string questId)
        {
            return _activeQuests.TryGetValue(questId, out IQuest quest) && quest.State == QuestNodeState.Completed;
        }

        // PORTED_RVA: 0x5c5be34
        public bool ContainsQuest(string questId)
        {
            return _activeQuests.ContainsKey(questId);
        }

        // PORTED_RVA: 0x5c5bee0
        public bool StartNewQuest(string questId)
        {
            if (_activeQuests.ContainsKey(questId))
            {
                return false;
            }

            IQuest quest = _entityContext.References.QuestCatalog.Create(questId, EmptyRaw.Default, QuestNodeState.Ready, _entityContext);
            _activeQuests[questId] = quest;
            quest.Init();
            quest.Start();
            AttachQuest(quest);
            CallQuestAdded(questId);
            CallQuestStarted(questId);
            return true;
        }

        // PORTED_RVA: 0x5c5c204
        public bool RestartQuest(string questId, ICollection<string> resetTaskIds = null)
        {
            if (_activeQuests.TryGetValue(questId, out IQuest quest))
            {
                quest.Restart(resetTaskIds);
                CallQuestAdded(questId);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5c5ba7c
        public void CancelQuest(string questId)
        {
            if (!_activeQuests.TryGetValue(questId, out IQuest quest))
            {
                return;
            }

            DetachQuest(quest);
            quest.Cancel();
            quest.Dispose();
            _activeQuests.Remove(questId);
            CancelEvent?.Invoke(quest);
        }

        // PORTED_RVA: 0x5c5c364
        public void CompleteAndForgetQuest(string questId)
        {
            if (!_activeQuests.TryGetValue(questId, out IQuest quest))
            {
                return;
            }

            DetachQuest(quest);
            quest.ForceComplete();
            quest.Dispose();
            _activeQuests.Remove(questId);
            CallQuestCompleted(questId);
        }

        // PORTED_RVA: 0x5c5c59c
        public IQuest GetActiveQuest(string id)
        {
            if (!_activeQuests.TryGetValue(id, out IQuest quest))
            {
                quest = _entityContext.References.QuestCatalog.CreateInactive(id, _entityContext);
            }
            return quest;
        }

        // PORTED_RVA: 0x5c5c68c
        public IQuestInfo GetQuestInfo(string id)
        {
            if (_activeQuests.TryGetValue(id, out IQuest quest))
            {
                return new QuestInfo(quest);
            }
            return _entityContext.References.QuestCatalog.CreateInactiveInfo(id);
        }

        // PORTED_RVA: 0x5c5c7b4
        public bool TryGetActiveQuest(string id, out IQuest quest)
        {
            return _activeQuests.TryGetValue(id, out quest);
        }

        // PORTED_RVA: 0x5c5c870
        public bool PinQuest(string questId)
        {
            if (!_activeQuests.TryGetValue(questId, out IQuest quest) || quest.IsPinnedByPlayer)
            {
                return false;
            }
            quest.Pin();
            return true;
        }

        // PORTED_RVA: 0x5c5ca20
        public bool UnpinQuest(string questId)
        {
            if (!_activeQuests.TryGetValue(questId, out IQuest quest) || !quest.IsPinnedByPlayer)
            {
                return false;
            }
            quest.Unpin();
            return true;
        }

        // PORTED_RVA: 0x5c5cbd0
        private void OnQuestStarted(string questId)
        {
            CallQuestStarted(questId);
        }

        // PORTED_RVA: 0x5c5cbec
        private void OnQuestCompleted(string questId)
        {
            CallQuestCompleted(questId);
        }

        // PORTED_RVA: 0x5c5cc24
        private void OnTaskStarted(string questId, string taskId)
        {
            CallTaskStarted(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cc5c
        private void OnTaskChanged(string questId, string taskId)
        {
            CallTaskChanged(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cc94
        private void OnTaskStateChanged(string questId, string taskId)
        {
            CallTaskStateChanged(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cccc
        private void OnTaskCompleted(string questId, string taskId)
        {
            CallTaskCompleted(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cd04
        private void OnTaskProgressChanged(string questId, string taskId)
        {
            CallTaskProgressChanged(questId, taskId);
        }

        // PORTED_RVA: 0x5c5c1e8
        private void CallQuestStarted(string questId)
        {
            QuestStarted?.Invoke(questId);
        }

        // PORTED_RVA: 0x5c5cc08
        private void CallQuestCompleted(string questId)
        {
            QuestCompleted?.Invoke(questId);
        }

        // PORTED_RVA: 0x5c5cc40
        private void CallTaskStarted(string questId, string taskId)
        {
            TaskStarted?.Invoke(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cc78
        private void CallTaskChanged(string questId, string taskId)
        {
            TaskChanged?.Invoke(questId, taskId);
        }

        // PORTED_RVA: 0x5c5ccb0
        private void CallTaskStateChanged(string questId, string taskId)
        {
            TaskStateChanged?.Invoke(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cce8
        private void CallTaskCompleted(string questId, string taskId)
        {
            TaskCompleted?.Invoke(questId, taskId);
        }

        // PORTED_RVA: 0x5c5cd20
        private void CallTaskProgressChanged(string questId, string taskId)
        {
            TaskProgressChanged?.Invoke(questId, taskId);
        }

        // PORTED_RVA: 0x5c5c1b4
        private void CallQuestAdded(string questId)
        {
            AddEvent?.Invoke(GetQuestInfo(questId));
        }

        // PORTED_RVA: 0x5c5cd3c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IQuest> pair in _activeQuests)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c5d1b8
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            _entityContext.ModelView.SecondsRate.OnTick -= OnTickRate;
            foreach (IQuest quest in _activeQuests.Values)
            {
                DetachQuest(quest);
                quest.Dispose();
            }
        }

        // PORTED_RVA: 0x5c5d5cc
        public int GetActiveQuestsOnLocation(string locationDescriptionId)
        {
            int count = 0;
            foreach (IQuest quest in _activeQuests.Values)
            {
                count += GetQuestInfo(quest.Id).GetActiveTasksInfo().Count(task => task.Description.Locations.Contains(locationDescriptionId));
            }
            return count;
        }
    }
}
