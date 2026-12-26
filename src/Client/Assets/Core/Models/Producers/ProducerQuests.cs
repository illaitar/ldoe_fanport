// PORTED_CLASS: Assets.Core.Models.Producers.ProducerQuests
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Location;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Users;
using Kefir.Blackboard;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public sealed class ProducerQuests : IProducerQuestJournal
    {
        private enum Change
        {
            Started = 0,
            Completed = 1,
            Cancelled = 2,
        }

        private sealed class QuestRun
        {
            public readonly ProducerQuest Quest;
            public Producer Producer;
            public bool Dirty;
            private readonly Dictionary<string, BlackboardVariable> _watched = new Dictionary<string, BlackboardVariable>();
            private string[] _keys;
            private ProducerContext _watchedContext;

            // PORTED_RVA: 0x5c8f090
            public QuestRun(ProducerQuest quest, Producer producer)
            {
                Quest = quest;
                Producer = producer;
            }

            // PORTED_RVA: 0x5c8f148
            public void Watch()
            {
                if (Producer == null)
                {
                    return;
                }

                IDictionary<string, object> blackboard = Producer.Description.Blackboard;
                if (blackboard == null)
                {
                    return;
                }

                if (_watchedContext == null && Producer.Context is ProducerContext pc)
                {
                    _watchedContext = pc;
                    _watchedContext.BlackboardStructureChanged += OnStructureChanged;
                }

                if (_keys == null)
                {
                    _keys = new string[blackboard.Count];
                    blackboard.Keys.CopyTo(_keys, 0);
                }

                for (int i = 0; i < _keys.Length; i++)
                {
                    string key = _keys[i];
                    BlackboardVariable variable = Producer.Context.GetVariable(key);
                    _watched.TryGetValue(key, out BlackboardVariable prev);
                    if (variable != prev)
                    {
                        if (prev != null)
                        {
                            prev.OnChanged -= OnChanged;
                        }

                        if (variable != null)
                        {
                            variable.OnChanged += OnChanged;
                        }

                        _watched[key] = variable;
                        if (variable != null || prev != null)
                        {
                            Dirty = true;
                            Quest.MarkSave();
                        }
                    }
                }
            }

            // PORTED_RVA: 0x5c8fb5c
            public void Unwatch()
            {
                if (_watchedContext != null)
                {
                    _watchedContext.BlackboardStructureChanged -= OnStructureChanged;
                    _watchedContext = null;
                }

                foreach (BlackboardVariable variable in _watched.Values)
                {
                    if (variable != null)
                    {
                        variable.OnChanged -= OnChanged;
                    }
                }

                _watched.Clear();
                Dirty = false;
            }

            // PORTED_RVA: 0x5c8fda0
            private void OnChanged(BlackboardVariable variable)
            {
                Dirty = true;
                Quest.MarkSave();
            }

            // PORTED_RVA: 0x5c8fdc0
            private void OnStructureChanged(string key)
            {
                if (Producer.Description.Blackboard.ContainsKey(key))
                {
                    Dirty = true;
                    Quest.MarkSave();
                    Watch();
                }
            }
        }

        private readonly ProducerManager _manager;
        private readonly ProducerScopes _scopes;
        private readonly QuestCatalog _catalog;
        private readonly Dictionary<string, QuestRun> _runs = new Dictionary<string, QuestRun>();
        private readonly List<(string, Change)> _changes = new List<(string, Change)>();
        private Player _player;
        private string _issuing;

        // PORTED_RVA: 0x5c8c8f4
        public ProducerQuests(ProducerManager manager, ProducerScopes scopes, QuestCatalog catalog)
        {
            _manager = manager;
            _scopes = scopes;
            _catalog = catalog;
        }

        // PORTED_RVA: 0x5c8ca14
        public void Attach(Player player)
        {
            if (player == null || _player != null || player.QuestsCollection == null)
            {
                return;
            }

            _player = player;
            QuestsCollection collection = player.QuestsCollection;
            collection.AddEvent += OnQuestAdded;
            collection.CancelEvent += OnQuestCanceled;
            collection.QuestCompleted += OnQuestCompleted;

            _manager.OnCompleted += OnRunEnded;
            _manager.OnStopped += OnRunEnded;
            _manager.OnFailed += OnRunEnded;

            List<ProducerQuest> toStart = new List<ProducerQuest>();
            foreach (IQuest quest in collection.ActiveQuests.Values)
            {
                if (quest is ProducerQuest pq && pq.State == QuestNodeState.InProcess)
                {
                    toStart.Add(pq);
                }
            }

            foreach (ProducerQuest pq in toStart)
            {
                Start(pq);
            }

            ReleaseEndedQuestScenarioRequests();
        }

        // PORTED_RVA: 0x5c8d7f0
        public void Detach()
        {
            if (_player == null)
            {
                return;
            }

            PrepareForSave();
            QuestsCollection collection = _player.QuestsCollection;
            collection.AddEvent -= OnQuestAdded;
            collection.CancelEvent -= OnQuestCanceled;
            collection.QuestCompleted -= OnQuestCompleted;

            _manager.OnCompleted -= OnRunEnded;
            _manager.OnStopped -= OnRunEnded;
            _manager.OnFailed -= OnRunEnded;

            foreach (QuestRun run in _runs.Values)
            {
                Unwatch(run);
            }

            _runs.Clear();
            _changes.Clear();
            _player = null;
        }

        // PORTED_RVA: 0x5c8e040
        public void Tick()
        {
            if (_player == null)
            {
                return;
            }

            for (int i = 0; i < _changes.Count; i++)
            {
                (string questId, Change change) = _changes[i];
                switch (change)
                {
                    case Change.Started:
                        End(questId, ProducerOutcome.Stopped);
                        if (_player.QuestsCollection.ActiveQuests.TryGetValue(questId, out IQuest quest)
                            && quest is ProducerQuest pq
                            && pq.State == QuestNodeState.InProcess)
                        {
                            Start(pq);
                        }
                        break;
                    case Change.Completed:
                        End(questId, ProducerOutcome.Completed);
                        ReleaseScenarioRequests(questId);
                        break;
                    case Change.Cancelled:
                        End(questId, ProducerOutcome.Stopped);
                        ReleaseScenarioRequests(questId);
                        break;
                }
            }

            _changes.Clear();
        }

        // PORTED_RVA: 0x5c8dba8
        public void PrepareForSave(Player player = null)
        {
            Player target = _player ?? player;
            if (target == null || target.QuestsCollection == null)
            {
                return;
            }

            CaptureBlackboards();
            foreach (IQuest quest in target.QuestsCollection.ActiveQuests.Values)
            {
                if (quest is ProducerQuest pq)
                {
                    pq.PrepareForSave();
                }
            }
        }

        // PORTED_RVA: 0x5c8e51c
        private void OnQuestAdded(IQuestInfo quest)
        {
            if (quest.Id == _issuing)
            {
                return;
            }

            if (_player.QuestsCollection.ActiveQuests.TryGetValue(quest.Id, out IQuest q) && q is ProducerQuest)
            {
                _changes.Add((quest.Id, Change.Started));
            }
        }

        // PORTED_RVA: 0x5c8e7fc
        private void OnQuestCompleted(string questId)
        {
            ReleaseScenarioRequests(questId);
            if (_runs.ContainsKey(questId))
            {
                _changes.Add((questId, Change.Completed));
            }
        }

        // PORTED_RVA: 0x5c8e914
        private void OnQuestCanceled(IQuest quest)
        {
            ReleaseScenarioRequests(quest.Id);
            if (quest is ProducerQuest)
            {
                _changes.Add((quest.Id, Change.Cancelled));
            }
        }

        // PORTED_RVA: 0x5c8e310
        private void ReleaseScenarioRequests(string questId)
        {
            if (!_catalog.IsProducerQuest(questId))
            {
                return;
            }

            PlayerStorageModels storages = _player.PlayerStorages;
            if (!storages.HasModel(LocationScenarioRequestHelper.StorageKey))
            {
                return;
            }

            PlayerStorageModel storage = storages.GetModel(LocationScenarioRequestHelper.StorageKey);
            List<string> locationIds = new List<string>(storage.PropertiesNode.Keys);
            for (int i = 0; i < locationIds.Count; i++)
            {
                string locationId = locationIds[i];
                IDictionary<string, object> requests = LocationScenarioRequestHelper.RequestsOf(storage, locationId);
                List<string> scenarioIds = new List<string>(requests.Keys);
                for (int j = 0; j < scenarioIds.Count; j++)
                {
                    LocationScenarioRequestHelper.Release(storages, locationId, scenarioIds[j], questId);
                }
            }
        }

        // PORTED_RVA: 0x5c8d4f4
        private void ReleaseEndedQuestScenarioRequests()
        {
            if (!(_player.PlayerStorages.HasModel(LocationScenarioRequestHelper.StorageKey)))
            {
                return;
            }

            HashSet<string> owners = new HashSet<string>();
            LocationScenarioRequestHelper.CollectOwners(_player.PlayerStorages, owners);
            foreach (string owner in owners)
            {
                if (_catalog.IsProducerQuest(owner))
                {
                    if (!_player.QuestsCollection.ActiveQuests.TryGetValue(owner, out IQuest quest)
                        || !(quest is ProducerQuest pq)
                        || pq.State != QuestNodeState.InProcess)
                    {
                        LocationScenarioRequestHelper.ReleaseOwner(_player.PlayerStorages, owner);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5c8eaf8
        public ProducerStartResult Issue(string questId)
        {
            if (_player == null)
            {
                return Rejected(questId, "журнал квестов ещё не подключён к игроку");
            }

            if (!_catalog.IsProducerQuest(questId))
            {
                return Rejected(questId, "квест с таким id лежит в quests, а не в графе квеста");
            }

            QuestsCollection collection = _player.QuestsCollection;
            if (!collection.ActiveQuests.ContainsKey(questId))
            {
                string prevIssuing = _issuing;
                _issuing = questId;
                try
                {
                    collection.StartNewQuest(questId);
                }
                finally
                {
                    _issuing = prevIssuing;
                }
            }

            if (!collection.ActiveQuests.TryGetValue(questId, out IQuest q) || !(q is ProducerQuest pq))
            {
                return Rejected(questId, "журнал не выдал квест");
            }

            switch (pq.State)
            {
                case QuestNodeState.InProcess:
                    return Start(pq);
                case QuestNodeState.Completed:
                    if (pq.ResultError != null)
                    {
                        return Rejected(questId, "результат завершения повреждён: " + pq.ResultError);
                    }

                    ProducerOutcomeEvent outcome = new ProducerOutcomeEvent(
                        default,
                        questId,
                        ProducerOutcome.Completed,
                        pq.Result,
                        null,
                        null);
                    return new ProducerStartResult(default, outcome, null);
                default:
                    return Rejected(questId, string.Format("квест в состоянии {0}", pq.State));
            }
        }

        // PORTED_RVA: 0x5c8ef18
        private static ProducerStartResult Rejected(string questId, string reason)
        {
            ProducerFailure failure = new ProducerFailure(
                ProducerFailureCodes.StartRejected,
                "Issue",
                null,
                "Не удалось выдать квест '" + questId + "': " + reason,
                null);
            return new ProducerStartResult(default, null, failure);
        }

        // PORTED_RVA: 0x5c8d104
        private ProducerStartResult Start(ProducerQuest quest)
        {
            if (quest.RuntimeSaveError != null)
            {
                return Rejected(quest.Id, "сохранение повреждено: " + quest.RuntimeSaveError);
            }

            if (_runs.TryGetValue(quest.Id, out QuestRun existing))
            {
                return new ProducerStartResult(existing.Producer.Handle, null, null);
            }

            ProducerStartResult result = _manager.StartQuestRun(quest.Id, _scopes.Root, quest, quest.Blackboard);
            if (result.CompletedSynchronously && result.SynchronousOutcome.Value.Outcome == ProducerOutcome.Completed)
            {
                quest.Finish(result.SynchronousOutcome.Value.Result);
                return result;
            }

            Producer producer = _manager.Get(result.Handle);
            if (producer == null)
            {
                return result;
            }

            QuestRun run = new QuestRun(quest, producer);
            _runs[quest.Id] = run;
            quest.Restarting += OnQuestRestarting;
            run.Watch();
            SaveBlackboard(run);
            return result;
        }

        // PORTED_RVA: 0x5c8e248
        private void End(string questId, ProducerOutcome outcome)
        {
            if (_runs.Remove(questId, out QuestRun run))
            {
                Unwatch(run);
                Producer producer = run.Producer;
                run.Producer = null;
                if (producer != null)
                {
                    if (outcome == ProducerOutcome.Completed)
                    {
                        _manager.Complete(producer.Handle);
                    }
                    else
                    {
                        _manager.Stop(producer.Handle);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5c8f738
        private void OnRunEnded(ProducerOutcomeEvent outcome)
        {
            foreach (KeyValuePair<string, QuestRun> pair in _runs)
            {
                string questId = pair.Key;
                QuestRun run = pair.Value;
                if (run.Producer != null && run.Producer.Handle == outcome.Handle)
                {
                    bool pending = IsPending(questId);
                    if (!pending && outcome.Outcome != ProducerOutcome.Completed && run.Quest.State == QuestNodeState.InProcess)
                    {
                        SaveBlackboard(run);
                    }

                    Unwatch(run);
                    run.Producer = null;
                    _runs.Remove(questId);
                    if (!pending && outcome.Outcome == ProducerOutcome.Completed)
                    {
                        run.Quest.Finish(outcome.Result);
                    }

                    break;
                }
            }
        }

        // PORTED_RVA: 0x5c8fac8
        private void OnQuestRestarting(string questId)
        {
            if (_runs.TryGetValue(questId, out QuestRun run) && !IsPending(questId) && run.Producer != null)
            {
                SaveBlackboard(run);
            }
        }

        // PORTED_RVA: 0x5c8dfa4
        private void Unwatch(QuestRun run)
        {
            run.Quest.Restarting -= OnQuestRestarting;
            run.Unwatch();
        }

        // PORTED_RVA: 0x5c8f984
        private bool IsPending(string questId)
        {
            foreach ((string pendingId, Change _) in _changes)
            {
                if (pendingId == questId)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c8e364
        private void CaptureBlackboards()
        {
            foreach (QuestRun run in _runs.Values)
            {
                if (run.Producer != null && run.Quest.State == QuestNodeState.InProcess && !IsPending(run.Quest.Id) && run.Dirty)
                {
                    SaveBlackboard(run);
                }
            }
        }

        // PORTED_RVA: 0x5c8f65c
        private static void SaveBlackboard(QuestRun run)
        {
            Producer producer = run.Producer;
            run.Quest.Blackboard = ProducerBlackboardSnapshot.Capture(producer.Description, producer.Context);
            run.Dirty = false;
        }
    }
}
