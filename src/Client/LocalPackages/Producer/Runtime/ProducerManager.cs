// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public class ProducerManager : IDisposable
    {
        private sealed class NewestFirstComparer : IComparer<ProducerRun>
        {
            // PORTED_RVA: 0x5f05c60
            public NewestFirstComparer()
            {
            }

            // PORTED_RVA: 0x5f05c30
            public int Compare(ProducerRun x, ProducerRun y)
            {
                return y.Handle.Id.CompareTo(x.Handle.Id);
            }
        }

        private sealed class QuestRun
        {
            public readonly IDictionary<string, object> SavedBlackboard;

            // PORTED_RVA: 0x5f05c68
            public QuestRun(IDictionary<string, object> savedBlackboard)
            {
                SavedBlackboard = savedBlackboard;
            }
        }

        private readonly ProducerFactory _factory;
        private readonly ProducerRegistry _registry;
        private readonly ProducerEvents _events;
        private readonly ProducerOutcomeLog _outcomeLog;
        private readonly ProducerOutcomeQueue _outcomes;
        private readonly List<ProducerRun> _updateSnapshot;
        // PORTED_RVA: 0x5da2a6c
        private static readonly IComparer<ProducerRun> NewestFirst = new NewestFirstComparer();
        private bool _disposed;
        private int _startDepth;
        private IProducerQuestJournal _questJournal;

        public event Action<ProducerHandle, Producer> OnStarted
        {
            // PORTED_RVA: 0x5d9df80
            add => _events.Started += value;
            // PORTED_RVA: 0x5d9df94
            remove => _events.Started -= value;
        }

        public event Action<ProducerOutcomeEvent> OnCompleted
        {
            // PORTED_RVA: 0x5d9dfa8
            add => _events.Completed += value;
            // PORTED_RVA: 0x5d9dfbc
            remove => _events.Completed -= value;
        }

        public event Action<ProducerOutcomeEvent> OnStopped
        {
            // PORTED_RVA: 0x5d9dfd0
            add => _events.Stopped += value;
            // PORTED_RVA: 0x5d9dfe4
            remove => _events.Stopped -= value;
        }

        public event Action<ProducerOutcomeEvent> OnFailed
        {
            // PORTED_RVA: 0x5d9dff8
            add => _events.Failed += value;
            // PORTED_RVA: 0x5d9e00c
            remove => _events.Failed -= value;
        }

        // PORTED_RVA: 0x5d9e020
        public ProducerInteractionOverrides InteractionOverrides { get; }

        // PORTED_RVA: 0x5d9e028
        public ProducerManager(
            IReadOnlyDictionary<string, IProducerDescription> descriptions,
            IEntityContext entityContext,
            Producer.ProducerTaskFactory taskFactory,
            IProducerClock clock = default,
            GameEventsManager gameEventsManager = default)
        {
            _events = new ProducerEvents();
            _outcomeLog = new ProducerOutcomeLog();
            _updateSnapshot = new List<ProducerRun>();
            InteractionOverrides = new ProducerInteractionOverrides();
            _factory = new ProducerFactory(descriptions, entityContext, taskFactory, clock, gameEventsManager);
            _registry = new ProducerRegistry(StopEverythingIn);
            _outcomes = new ProducerOutcomeQueue(_events.RaiseOutcome);
        }

        // PORTED_RVA: 0x5d9e2cc
        public ProducerHandle Start(string descriptionId, ProducerScope scope, ProducerStartArgs args = default)
        {
            if (_factory.IsQuestGraph(descriptionId))
            {
                return IssueQuest(descriptionId, args, "Start").Handle;
            }

            return TryStart(descriptionId, scope, args, "Start", null, out _);
        }

        // PORTED_RVA: 0x5d9f340
        public ProducerStartResult StartWithResult(string descriptionId, ProducerScope scope, ProducerStartArgs args = default)
        {
            if (_factory.IsQuestGraph(descriptionId))
            {
                return IssueQuest(descriptionId, args, "Start");
            }

            return StartCapturing(descriptionId, scope, args, "Start", null);
        }

        // PORTED_RVA: 0x5d9f434
        private ProducerStartResult StartCapturing(
            string descriptionId,
            ProducerScope scope,
            ProducerStartArgs args,
            string stage,
            QuestRun quest)
        {
            List<ProducerOutcomeEvent> captured = new List<ProducerOutcomeEvent>();
            // PORTED_RVA: 0x5f05ca0
            void Capture(ProducerOutcomeEvent outcome) => captured.Add(outcome);

            _events.Completed += Capture;
            _events.Stopped += Capture;
            _events.Failed += Capture;
            try
            {
                ProducerHandle handle = TryStart(descriptionId, scope, args, stage, quest, out ProducerFailure? rejection);
                for (int i = captured.Count - 1; i >= 0; i--)
                {
                    if (captured[i].Handle == handle)
                    {
                        return new ProducerStartResult(handle, captured[i], null);
                    }
                }

                if (_outcomeLog.TryFindLast(handle, out ProducerOutcomeEvent last))
                {
                    return new ProducerStartResult(handle, last, null);
                }

                return new ProducerStartResult(handle, null, rejection);
            }
            finally
            {
                _events.Completed -= Capture;
                _events.Stopped -= Capture;
                _events.Failed -= Capture;
            }
        }

        // PORTED_RVA: 0x5d9f908
        public ProducerHandle StartUnique(string descriptionId, ProducerScope scope, ProducerStartArgs args = default)
        {
            if (scope == null)
            {
                return Reject(ProducerFailureCodes.StartRejected, "StartUnique", descriptionId, "нужен скоуп");
            }

            if (_disposed)
            {
                return Reject(ProducerFailureCodes.ManagerDisposed, "StartUnique", descriptionId, "менеджер уже уничтожен");
            }

            ProducerRun existing = _registry.Find(descriptionId, scope);
            if (existing != null)
            {
                if (!args.IsEmpty)
                {
                    _ = string.Join(", ", args.Overrides.Keys);
                }

                return existing.Handle;
            }

            return Start(descriptionId, scope, args);
        }

        // PORTED_RVA: 0x5d9fbd4
        public ProducerStartResult StartQuestRun(
            string questId,
            ProducerScope scope,
            IProducerObjectives objectives,
            IDictionary<string, object> savedBlackboard)
        {
            ProducerStartArgs args = new ProducerStartArgs(null, null, new ProducerObjectiveBinding(objectives, null));
            QuestRun quest = new QuestRun(savedBlackboard);
            return StartCapturing(questId, scope, args, "StartQuestRun", quest);
        }

        // PORTED_RVA: 0x5d9fcfc
        public void AttachQuestJournal(IProducerQuestJournal journal)
        {
            _questJournal = journal;
        }

        // PORTED_RVA: 0x5d8111c
        public bool IsQuestGraph(string descriptionId)
        {
            return _factory.IsQuestGraph(descriptionId);
        }

        // PORTED_RVA: 0x5d9e3bc
        private ProducerStartResult IssueQuest(string questId, ProducerStartArgs args, string stage)
        {
            ProducerFailure? rejection = FindQuestRejection(questId, args, stage) ?? FindDepthRejection(stage);
            if (rejection.HasValue)
            {
                Reject(rejection.Value);
                return new ProducerStartResult(default, null, rejection);
            }

            _startDepth++;
            try
            {
                ProducerStartResult result = _questJournal.Issue(questId);
                if (!result.HasHandle && !result.CompletedSynchronously && result.Rejection.HasValue)
                {
                    Reject(result.Rejection.Value);
                }

                return result;
            }
            catch (Exception ex)
            {
                ProducerFailure failure = new ProducerFailure(
                    ProducerFailureCodes.ManagerStartException,
                    stage,
                    null,
                    "журнал квестов не смог выдать квест '" + questId + "'",
                    ex.ToString());
                Reject(failure);
                return new ProducerStartResult(default, null, failure);
            }
            finally
            {
                _startDepth--;
            }
        }

        // PORTED_RVA: 0x5d9fd04
        private ProducerFailure? FindQuestRejection(string questId, ProducerStartArgs args, string stage)
        {
            string code;
            string reason;
            if (_disposed)
            {
                code = ProducerFailureCodes.ManagerDisposed;
                reason = "менеджер уже уничтожен";
            }
            else if (_questJournal == null)
            {
                code = ProducerFailureCodes.StartRejected;
                reason = "граф квеста выдаёт журнал квестов, а он не подключён";
            }
            else if (args.IsEmpty && args.SharedBlackboard == null)
            {
                return null;
            }
            else
            {
                code = ProducerFailureCodes.InvalidStartArguments;
                reason = "квесту нельзя передать аргументы или общий блекборд";
            }

            return StartRejection(code, stage, questId, reason);
        }

        // PORTED_RVA: 0x5da00f4
        public bool Complete(ProducerHandle handle)
        {
            if (_disposed)
            {
                return false;
            }

            ProducerRun run = _registry.Find(handle);
            return run != null && run.Producer.RequestFinish(ProducerOutcome.Completed, null);
        }

        // PORTED_RVA: 0x5da0140
        public bool Stop(ProducerHandle handle)
        {
            if (_disposed)
            {
                return false;
            }

            ProducerRun run = _registry.Find(handle);
            return run != null && run.Producer.RequestStop();
        }

        // PORTED_RVA: 0x5da0184
        public bool RebindOwner(ProducerHandle handle, string ownerUid)
        {
            if (_disposed)
            {
                return false;
            }

            ProducerRun run = _registry.Find(handle);
            if (run == null)
            {
                return false;
            }

            run.Producer.RebindOwner(ownerUid);
            return true;
        }

        // PORTED_RVA: 0x5da01d4
        public bool IsAlive(ProducerHandle handle)
        {
            return _registry.IsLive(handle);
        }

        // PORTED_RVA: 0x5da01ec
        public Producer Get(ProducerHandle handle)
        {
            return _registry.Find(handle)?.Producer;
        }

        // PORTED_RVA: 0x5da0214
        public ProducerHandle GetParent(ProducerHandle handle)
        {
            ProducerRun run = _registry.Find(handle);
            Producer parent = ParentOf(run);
            if (parent != null && _registry.IsLive(parent.Handle))
            {
                return parent.Handle;
            }

            return default;
        }

        // PORTED_RVA: 0x5da0368
        public IReadOnlyList<ProducerHandle> GetChildren(ProducerHandle handle)
        {
            ProducerRun parentRun = _registry.Find(handle);
            if (parentRun == null)
            {
                return Array.Empty<ProducerHandle>();
            }

            List<ProducerRun> runs = new List<ProducerRun>();
            _registry.CollectAll(runs);
            runs.RemoveAll(child => ParentOf(child) != parentRun.Producer);
            return HandlesOf(runs);
        }

        // PORTED_RVA: 0x5da02bc
        private static Producer ParentOf(ProducerRun run)
        {
            if (run == null || run.Scope == null)
            {
                return null;
            }

            object owner = run.Scope.Owner;
            if (owner is Producer producer)
            {
                return producer;
            }

            if (owner is ProducerBranchRun branchRun)
            {
                return branchRun.Producer;
            }

            return null;
        }

        // PORTED_RVA: 0x5da0870
        public bool IsAnyRunning(string descriptionId)
        {
            return _registry.RunsOf(descriptionId).Count > 0;
        }

        // PORTED_RVA: 0x5da0934
        public IReadOnlyList<Producer> GetRunning(string descriptionId)
        {
            IReadOnlyList<ProducerRun> runs = _registry.RunsOf(descriptionId);
            List<Producer> result = new List<Producer>(runs.Count);
            for (int i = 0; i < runs.Count; i++)
            {
                result.Add(runs[i].Producer);
            }

            return result;
        }

        // PORTED_RVA: 0x5da0b9c
        public RunningProducers GetRunningProducers(string descriptionId)
        {
            return _registry.ProducersOf(descriptionId);
        }

        // PORTED_RVA: 0x5da0bb4
        public IReadOnlyList<ProducerHandle> GetRunningHandles(string descriptionId)
        {
            return HandlesOf(_registry.RunsOf(descriptionId));
        }

        // PORTED_RVA: 0x5da0c2c
        public IReadOnlyList<ProducerHandle> GetAllRunning()
        {
            List<ProducerRun> runs = new List<ProducerRun>();
            _registry.CollectAll(runs);
            return HandlesOf(runs);
        }

        // PORTED_RVA: 0x5da0cdc
        public IReadOnlyList<ProducerOutcomeEvent> GetOutcomeHistory()
        {
            return _outcomeLog.Snapshot();
        }

        // PORTED_RVA: 0x5da0cf4
        public void Update()
        {
            if (_disposed)
            {
                return;
            }

            _updateSnapshot.Clear();
            _registry.CollectAll(_updateSnapshot);
            _updateSnapshot.Sort(NewestFirst);
            try
            {
                foreach (ProducerRun run in _updateSnapshot)
                {
                    if (_registry.IsLive(run.Handle) && run.Producer.State == ProducerState.Running)
                    {
                        try
                        {
                            run.Producer.Update();
                        }
                        catch (Exception ex)
                        {
                            run.Producer.FailFromManager(
                                ProducerFailureCodes.ManagerUpdateException,
                                "ManagerUpdate",
                                "обновление продюсера вылезло за границы своего экземпляра",
                                ex);
                            if (_registry.IsLive(run.Handle))
                            {
                                HandleOutcome(run, ProducerOutcome.Failed);
                            }
                        }
                    }
                }
            }
            finally
            {
                _updateSnapshot.Clear();
            }
        }

        // PORTED_RVA: 0x5da12fc
        public IReadOnlyList<string> ResumeSavedProducers(ProducerScope scope)
        {
            IReadOnlyList<string> savedIds = _factory.SavedCheckpointIds(scope);
            foreach (string id in savedIds)
            {
                StartUnique(id, scope);
            }

            return savedIds;
        }

        // PORTED_RVA: 0x5da15d4
        public void AutostartProducers(ProducerScope scope, IReadOnlyCollection<string> excludedIds = default)
        {
            HashSet<string> excluded = excludedIds == null ? null : new HashSet<string>(excludedIds);
            foreach (string id in _factory.AutostartIds())
            {
                if (excluded == null || !excluded.Contains(id))
                {
                    StartUnique(id, scope);
                }
            }
        }

        // PORTED_RVA: 0x5da1928
        public void Dispose()
        {
            TearDownEveryRun(true);
        }

        // PORTED_RVA: 0x5da1b4c
        public void Shutdown()
        {
            TearDownEveryRun(false);
        }

        // PORTED_RVA: 0x5da1930
        private void TearDownEveryRun(bool stopContent)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            List<ProducerRun> runs = new List<ProducerRun>();
            _registry.CollectAll(runs);
            foreach (ProducerRun run in runs)
            {
                if (_registry.IsLive(run.Handle))
                {
                    QuiesceAndRelease(run, stopContent);
                }
            }

            _registry.Clear();
            _outcomeLog.Clear();
            _outcomes.Clear();
            InteractionOverrides.Clear();
        }

        // PORTED_RVA: 0x5d9ea54
        private ProducerHandle TryStart(
            string descriptionId,
            ProducerScope scope,
            ProducerStartArgs args,
            string stage,
            QuestRun quest,
            out ProducerFailure? rejection)
        {
            rejection = FindStateRejection(descriptionId, scope, stage) ?? FindDepthRejection(stage);
            if (rejection.HasValue)
            {
                return Reject(rejection.Value);
            }

            _startDepth++;
            try
            {
                if (!_factory.TryCreate(descriptionId, args, out Producer producer, out ProducerFailure createFailure))
                {
                    rejection = createFailure;
                    return Reject(createFailure);
                }

                if (quest != null)
                {
                    if (!ProducerGraphKinds.IsQuest(producer.Description))
                    {
                        ProducerFailure notQuestFailure = new ProducerFailure(
                            ProducerFailureCodes.StartRejected,
                            stage,
                            null,
                            "'" + descriptionId + "' не граф квеста");
                        rejection = notQuestFailure;
                        return Reject(notQuestFailure);
                    }

                    producer.SetSavedBlackboard(quest.SavedBlackboard);
                }

                if (producer.Description is IProducerPersistenceDescription persistenceDescription &&
                    persistenceDescription.Persistence != null &&
                    !args.IsEmpty)
                {
                    ProducerFailure persistenceFailure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        stage,
                        null,
                        "Checkpoint producers cannot persist start argument overrides");
                    rejection = persistenceFailure;
                    return Reject(persistenceFailure);
                }

                return Launch(descriptionId, scope, producer, stage, out rejection);
            }
            catch (Exception ex)
            {
                ProducerFailure failure = new ProducerFailure(
                    ProducerFailureCodes.ManagerStartException,
                    stage,
                    null,
                    "Продюсер '" + descriptionId + "' не смог запуститься",
                    ex.ToString());
                rejection = failure;
                return Reject(failure);
            }
            finally
            {
                _startDepth--;
            }
        }

        // PORTED_RVA: 0x5da1d7c
        private ProducerHandle Launch(
            string descriptionId,
            ProducerScope scope,
            Producer producer,
            string stage,
            out ProducerFailure? rejection)
        {
            rejection = FindStateRejection(descriptionId, scope, stage);
            if (rejection.HasValue)
            {
                return Reject(rejection.Value);
            }

            if (producer.Description is IProducerPersistenceDescription persistenceDescription &&
                persistenceDescription.Persistence != null)
            {
                ProducerCheckpointStore store = null;
                if (persistenceDescription.Persistence.Scope == "player" && scope.Parent == null)
                {
                    store = ProducerCheckpointStorage.ForPlayer(producer.Context.EntityContext?.Player);
                }
                else if (persistenceDescription.Persistence.Scope == "location" && scope.Owner is LocationModel location)
                {
                    store = ProducerCheckpointStorage.ForLocation(producer.Context.EntityContext?.Player, location);
                }

                if (store != null && store.Error == null && string.IsNullOrEmpty(producer.OwnerUid))
                {
                    foreach (ProducerRun existing in _registry.RunsOf(descriptionId))
                    {
                        if (existing.Producer.CheckpointStore == store)
                        {
                            return existing.Handle;
                        }
                    }

                    producer.AttachCheckpointStore(store);
                }
                else
                {
                    ProducerFailure persistenceFailure = new ProducerFailure(
                        ProducerFailureCodes.InvalidStartArguments,
                        stage,
                        null,
                        "Checkpoint producer requires a supported store and no entity owner");
                    rejection = persistenceFailure;
                    return Reject(persistenceFailure);
                }
            }

            ProducerRun run = _registry.Register(descriptionId, producer, scope);
            run.WatchOutcome(HandleOutcome);
            producer.SetHandle(run.Handle);
            producer.Context.AttachScope(scope);
            producer.SetRunScope(scope.CreateChild(producer));
            try
            {
                producer.Start();
            }
            catch (Exception ex)
            {
                producer.FailFromManager(
                    ProducerFailureCodes.ManagerStartException,
                    "Start",
                    "старт продюсера вылез за границы своего экземпляра",
                    ex);
                if (_registry.IsLive(run.Handle))
                {
                    HandleOutcome(run, ProducerOutcome.Failed);
                }
            }

            if (_registry.IsLive(run.Handle))
            {
                _events.RaiseStarted(run.Handle, producer);
            }

            return run.Handle;
        }

        // PORTED_RVA: 0x5da10b4
        private void HandleOutcome(ProducerRun run, ProducerOutcome outcome)
        {
            if (!_registry.IsLive(run.Handle))
            {
                return;
            }

            using (_outcomes.BeginHandling())
            {
                run.Producer.RunScope?.End();
                ProducerFinalSnapshot snapshot = CaptureSnapshot(run);
                ProducerOutcomeEvent evt = new ProducerOutcomeEvent(
                    run.Handle,
                    run.DescriptionId,
                    outcome,
                    run.Producer.Result,
                    run.Producer.Failure,
                    snapshot);
                run.FreezeBlackboardLinks(snapshot);
                _registry.Release(run);
                _outcomeLog.Add(evt);
                _outcomes.Enqueue(evt);
            }
        }

        // PORTED_RVA: 0x5da1b54
        private void QuiesceAndRelease(ProducerRun run, bool stopContent)
        {
            run.StopWatchingOutcome();
            if (stopContent)
            {
                run.Producer.RequestStop();
            }

            run.Producer.RunScope?.End();
            run.FreezeBlackboardLinks(null);
        }

        // PORTED_RVA: 0x5da2858
        private void StopEverythingIn(ProducerScope scope)
        {
            if (_disposed)
            {
                return;
            }

            IReadOnlyList<ProducerRun> runs = _registry.RunsIn(scope);
            if (runs.Count == 0)
            {
                return;
            }

            List<ProducerRun> snapshot = new List<ProducerRun>(runs);
            foreach (ProducerRun run in snapshot)
            {
                Stop(run.Handle);
            }
        }

        // PORTED_RVA: 0x5da1bd4
        private ProducerFailure? FindStateRejection(string descriptionId, ProducerScope scope, string stage)
        {
            string code;
            string reason;
            if (scope == null)
            {
                code = ProducerFailureCodes.StartRejected;
                reason = "нужен скоуп";
            }
            else if (_disposed)
            {
                code = ProducerFailureCodes.ManagerDisposed;
                reason = "менеджер уже уничтожен";
            }
            else if (scope.IsAlive)
            {
                return null;
            }
            else
            {
                code = ProducerFailureCodes.ScopeEnded;
                reason = "скоуп уже мёртв";
            }

            return StartRejection(code, stage, descriptionId, reason);
        }

        // PORTED_RVA: 0x5d9feb8
        private ProducerFailure? FindDepthRejection(string stage)
        {
            if (_startDepth < Producer.MaxSyncActivationDepth)
            {
                return null;
            }

            return new ProducerFailure(
                ProducerFailureCodes.ActivationDepthExceeded,
                stage,
                null,
                string.Format("глубина синхронных запусков продюсеров превысила {0}", Producer.MaxSyncActivationDepth));
        }

        // PORTED_RVA: 0x5da003c
        private static ProducerFailure StartRejection(string code, string stage, string descriptionId, string reason)
        {
            return new ProducerFailure(
                code,
                stage,
                null,
                "Не удалось запустить продюсер '" + descriptionId + "': " + reason);
        }

        // PORTED_RVA: 0x5d9fb2c
        private static ProducerHandle Reject(string code, string stage, string descriptionId, string reason)
        {
            return Reject(StartRejection(code, stage, descriptionId, reason));
        }

        // PORTED_RVA: 0x5d9ffd8
        private static ProducerHandle Reject(ProducerFailure rejection)
        {
            if (!string.IsNullOrEmpty(rejection.ExceptionText))
            {
                _ = rejection.Message + ": " + rejection.ExceptionText;
            }

            return default;
        }

        // PORTED_RVA: 0x5da27a0
        private static ProducerFinalSnapshot CaptureSnapshot(ProducerRun run)
        {
            return ProducerFinalSnapshot.Capture(run.Producer, run.Handle);
        }

        // PORTED_RVA: 0x5da0560
        private static IReadOnlyList<ProducerHandle> HandlesOf(IReadOnlyList<ProducerRun> runs)
        {
            if (runs.Count == 0)
            {
                return Array.Empty<ProducerHandle>();
            }

            List<ProducerHandle> result = new List<ProducerHandle>(runs.Count);
            for (int i = 0; i < runs.Count; i++)
            {
                result.Add(runs[i].Handle);
            }

            return result;
        }
    }
}
