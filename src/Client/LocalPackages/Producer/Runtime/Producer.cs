// PORTED_CLASS: LocalPackages.Producer.Runtime.Producer
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Tasks;

namespace LocalPackages.Producer.Runtime
{
    public class Producer
    {
        public delegate ProducerTask ProducerTaskFactory(string type, IProducerTaskDescription description, IProducerContext context);

        // PORTED_RVA: 0x5c2fc34
        public ProducerState State { get; private set; }

        // PORTED_RVA: 0x5c2fc44
        public object Result { get; private set; }

        // PORTED_RVA: 0x5c2fc54
        public ProducerOutcome? Outcome { get; private set; }

        // PORTED_RVA: 0x5c2fc64
        public ProducerFailure? Failure { get; private set; }

        // PORTED_RVA: 0x5c2fca4
        public ProducerHandle Handle { get; private set; }

        // PORTED_RVA: 0x5c2fcb4
        public ProducerScope RunScope { get; private set; }

        // PORTED_RVA: 0x5c2fcc4
        public string OwnerUid { get; private set; }

        // PORTED_RVA: 0x5c2fcd4
        public ProducerObjectiveBinding ObjectiveBinding { get; private set; }

        // PORTED_RVA: 0x5c2fcec
        public IProducerDescription Description { get; }

        // PORTED_RVA: 0x5c2fcf4
        public IProducerContext Context { get; }

        // PORTED_RVA: 0x5c2fcfc
        public ProducerOutputStore Outputs { get; } = new ProducerOutputStore();

        private readonly ProducerInstanceEvents _events;
        private readonly ProducerNodeSet _nodes = new ProducerNodeSet();
        private readonly ProducerFlow _flow;
        private readonly ProducerSpawnLedger _spawns;
        private readonly IDictionary<string, object> _initialBlackboard;
        private readonly ProducerTaskFactory _taskFactory;
        private IDictionary<string, object> _savedBlackboard;
        private QuestFlowMemory _memory;

        // PORTED_RVA: 0x5c2fe54
        public ProducerCheckpointStore CheckpointStore { get; private set; }

        internal const int MaxSyncActivationDepth = 64;

        // PORTED_RVA: 0x5c2fb94
        public string Id => Description.Id;

        // PORTED_RVA: 0x5c2fd04
        public event Action<Producer> OnCompleted
        {
            add => _events.Completed += value;
            remove => _events.Completed -= value;
        }

        // PORTED_RVA: 0x5c2fd34
        public event Action<Producer> OnFailed
        {
            add => _events.Failed += value;
            remove => _events.Failed -= value;
        }

        // PORTED_RVA: 0x5c2fd64
        public event Action<Producer> OnStopped
        {
            add => _events.Stopped += value;
            remove => _events.Stopped -= value;
        }

        // PORTED_RVA: 0x5c2fd94
        public event Action<Producer, ProducerTask> OnTaskStarted
        {
            add => _events.TaskStarted += value;
            remove => _events.TaskStarted -= value;
        }

        // PORTED_RVA: 0x5c2fdc4
        public event Action<Producer, ProducerTask> OnTaskCompleted
        {
            add => _events.TaskCompleted += value;
            remove => _events.TaskCompleted -= value;
        }

        // PORTED_RVA: 0x5c2fdf4
        public event Action<Producer, ProducerTask> OnTaskFailed
        {
            add => _events.TaskFailed += value;
            remove => _events.TaskFailed -= value;
        }

        // PORTED_RVA: 0x5c2fe24
        public event Action<Producer, ProducerTask> OnTaskStateChanged
        {
            add => _events.TaskStateChanged += value;
            remove => _events.TaskStateChanged -= value;
        }

        // PORTED_RVA: 0x5c30bf4
        public IReadOnlyList<ProducerTask> Tasks => _nodes.Nodes;

        // PORTED_RVA: 0x5c2fe64
        public void AttachCheckpointStore(ProducerCheckpointStore store)
        {
            if (State != ProducerState.Pending)
            {
                throw new InvalidOperationException("Checkpoint store must be attached before Start");
            }

            CheckpointStore = store;
        }

        // PORTED_RVA: 0x5c2fec0
        public void SaveCheckpoint(string checkpointId)
        {
            if (!(Description is IProducerPersistenceDescription persistenceDescription)
                || persistenceDescription.Persistence == null
                || CheckpointStore == null)
            {
                throw new InvalidOperationException("Producer has no checkpoint persistence");
            }

            Dictionary<string, string> resumeEntries = ProducerPersistenceDescription.GetResumeEntries(Description);
            if (!resumeEntries.ContainsKey(checkpointId))
            {
                throw new InvalidOperationException("Unknown checkpoint '" + checkpointId + "'");
            }

            IDictionary<string, object> snapshot = ProducerBlackboardSnapshot.Capture(Description, Context);
            CheckpointStore.Set(Id, checkpointId, snapshot);
        }

        // PORTED_RVA: 0x5c300a4
        private string PrepareCheckpoint()
        {
            ProducerPersistenceDescription persistence = (Description as IProducerPersistenceDescription)?.Persistence;
            if (persistence == null)
            {
                if (HasCheckpointNodes() && ProducerPersistenceDescription.GetResumeEntries(Description).Count > 0)
                {
                    throw new InvalidOperationException("Checkpoint nodes require producer persistence settings");
                }

                return null;
            }

            Dictionary<string, string> resumeEntries = ProducerPersistenceDescription.GetResumeEntries(Description);
            if (CheckpointStore == null)
            {
                throw new InvalidOperationException("Checkpoint store is unavailable in this scope");
            }

            ProducerBlackboardSnapshot.Declarations(Description);
            if (resumeEntries.Count == 0)
            {
                throw new InvalidOperationException("Persistent producer requires at least one checkpoint");
            }

            ProducerManager manager = Context.EntityContext?.ProducerManager;
            foreach (IProducerTaskDescription task in Description.Tasks)
            {
                string reason = ProducerPersistenceDescription.GetUnsupportedNodeReason(
                    task,
                    persistence.Scope,
                    id => manager != null && manager.IsQuestGraph(id));
                if (reason != null)
                {
                    throw new InvalidOperationException("Checkpoint node '" + task.Id + "': " + reason);
                }
            }

            Context.EntityTracker.RecreateCharactersOnResume = true;
            if (CheckpointStore.InvalidRecords.TryGetValue(Id, out string invalidReason))
            {
                throw new InvalidOperationException("Saved checkpoint is malformed and was kept: " + invalidReason);
            }

            if (!CheckpointStore.TryGet(Id, out ProducerCheckpointRecord record))
            {
                return null;
            }

            string incompatibility = ProducerPersistenceDescription.FindIncompatibility(Description, record);
            if (incompatibility != null)
            {
                throw new InvalidOperationException("Saved checkpoint is incompatible with the producer graph and was kept; add a producer_checkpoint migration: " + incompatibility);
            }

            ProducerBlackboardSnapshot.Restore(Description, Context, record.Blackboard);
            return resumeEntries[record.Checkpoint];
        }

        // PORTED_RVA: 0x5c30a10
        private bool HasCheckpointNodes()
        {
            IList<IProducerTaskDescription> tasks = Description.Tasks;
            if (tasks == null)
            {
                return false;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] is CheckpointTaskDescription)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c30c0c
        public Producer(
            IProducerDescription description,
            IEntityContext entityContext,
            IDictionary<string, object> initialBlackboard = default,
            ProducerTaskFactory taskFactory = default,
            IProducerClock clock = default,
            GameEventsManager gameEventsManager = default)
        {
            Description = description;
            Context = new ProducerContext(entityContext, clock, gameEventsManager);
            State = ProducerState.Pending;
            _initialBlackboard = initialBlackboard;
            _taskFactory = taskFactory;
            _events = new ProducerInstanceEvents(this);
            _flow = new ProducerFlow(this, _nodes);
            _spawns = new ProducerSpawnLedger(Context, _nodes);
        }

        // PORTED_RVA: 0x5c30e30
        public Producer(
            IProducerDescription description,
            IProducerContext sharedContext,
            ProducerTaskFactory taskFactory = default)
        {
            Description = description;
            Context = sharedContext;
            State = ProducerState.Pending;
            _taskFactory = taskFactory;
            _events = new ProducerInstanceEvents(this);
            _flow = new ProducerFlow(this, _nodes);
            _spawns = new ProducerSpawnLedger(Context, _nodes);
        }

        // PORTED_RVA: 0x5c31004
        internal void SetHandle(ProducerHandle handle)
        {
            Handle = handle;
        }

        // PORTED_RVA: 0x5c3100c
        internal void SetRunScope(ProducerScope scope)
        {
            RunScope = scope;
        }

        // PORTED_RVA: 0x5c31014
        internal void SetOwnerUid(string ownerUid)
        {
            OwnerUid = ownerUid;
        }

        // PORTED_RVA: 0x5c3101c
        internal void RebindOwner(string ownerUid)
        {
            OwnerUid = ownerUid;
            Context.EntityTracker.Clear("owner");
            if (!string.IsNullOrEmpty(ownerUid))
            {
                Context.EntityTracker.Track("owner", ownerUid);
            }
        }

        // PORTED_RVA: 0x5c3119c
        internal void SetObjectiveBinding(ProducerObjectiveBinding binding)
        {
            ObjectiveBinding = binding;
        }

        // PORTED_RVA: 0x5c311a8
        internal void SetSavedBlackboard(IDictionary<string, object> snapshot)
        {
            _savedBlackboard = snapshot;
        }

        // PORTED_RVA: 0x5c311b0
        public void Start()
        {
            if (State != ProducerState.Pending)
            {
                return;
            }

            State = ProducerState.Running;

            try
            {
                Outputs.Clear();
                if (Description.Blackboard != null)
                {
                    foreach (KeyValuePair<string, object> pair in Description.Blackboard)
                    {
                        Context.SetIfNotExists(pair.Key, ProducerBlackboardSnapshot.CopyDefault(pair.Value));
                    }
                }

                if (_initialBlackboard != null)
                {
                    foreach (KeyValuePair<string, object> pair in _initialBlackboard)
                    {
                        Context.Set(pair.Key, pair.Value);
                    }
                }

                if (_savedBlackboard != null)
                {
                    ProducerBlackboardSnapshot.Restore(Description, Context, _savedBlackboard);
                }

                _ = ProducerTask.LogsTrace;
                string resumeEntry = PrepareCheckpoint();

                if (!_nodes.TryBuild(Description, _taskFactory, this, Outputs, _events.Follow, out ProducerFailure? failure))
                {
                    Panic(failure.Value);
                    return;
                }

                if (State != ProducerState.Running)
                {
                    return;
                }

                if (ProducerGraphKinds.IsQuest(Description) && ObjectiveBinding.Objectives != null)
                {
                    QuestFlowRecords records = ObjectiveBinding.Objectives.FlowRecords;
                    if (records != null)
                    {
                        _memory = new QuestFlowMemory(_nodes, records);
                        _flow.SetMemory(_memory);
                    }
                }

                _flow.ActivateEntryAndWatchers(resumeEntry);
            }
            catch (Exception exception)
            {
                Panic(ProducerFailureCodes.StartException, "Start", null, "продюсер не смог запуститься", exception);
            }
        }

        // PORTED_RVA: 0x5c31de4
        public int AliveCount(string group)
        {
            return _spawns.CountAlive(group ?? string.Empty);
        }

        // PORTED_RVA: 0x5c31e1c
        public int AliveCountAll()
        {
            return _spawns.CountAlive(null);
        }

        // PORTED_RVA: 0x5c31e40
        internal bool HasWatchedWork(ProducerTask watcher)
        {
            ProducerBranchRun run = _flow.FindBranchRun(watcher);
            if (run == null || run.IsRootWatcher || run.IsPulseChain)
            {
                return _flow.HasActiveMainFlowNodes(watcher);
            }

            if (run.Watched == null || !run.Watched.IsRunning)
            {
                return false;
            }

            return _flow.HasActiveIn(run.Watched.Branch, watcher.RuntimeIndex);
        }

        // PORTED_RVA: 0x5c31ee0
        internal int AliveCountWatchedBy(ProducerTask watcher, string group)
        {
            ProducerBranchRun run = _flow.FindBranchRun(watcher);
            if (run == null || run.IsRootWatcher || run.IsPulseChain)
            {
                return _spawns.CountAlive(group);
            }

            return run.Watched == null ? 0 : _spawns.CountAlive(group, run.Watched.Branch);
        }

        // PORTED_RVA: 0x5c31fd8
        public bool HasActiveTasksExcept(string taskId)
        {
            return _flow.HasActiveExcept(taskId);
        }

        // PORTED_RVA: 0x5c31ff0
        public bool HasActiveMainFlowNodes(ProducerTask except = default)
        {
            return _flow.HasActiveMainFlowNodes(except);
        }

        // PORTED_RVA: 0x5c32008
        public bool HasActiveTasksInBranch(string sourceTaskId, FlowPort sourcePort, string excludedTaskId)
        {
            return _flow.HasActiveInBranch(sourceTaskId, sourcePort, excludedTaskId);
        }

        // PORTED_RVA: 0x5c32020
        internal bool HasActiveTasksIn(ProducerBranch branch, int excludedIndex)
        {
            return _flow.HasActiveIn(branch, excludedIndex);
        }

        // PORTED_RVA: 0x5c32038
        internal bool IsInCurrentPulse(ProducerTask task)
        {
            return _flow.IsInCurrentPulse(task);
        }

        // PORTED_RVA: 0x5c32050
        public ProducerTask GetTask(string taskId)
        {
            return _nodes.Find(taskId);
        }

        // PORTED_RVA: 0x5c32068
        internal void ActivateNode(ProducerTask task)
        {
            _flow.Activate(task);
        }

        // PORTED_RVA: 0x5c32084
        internal void ActivateTaskConnection(ProducerTask task, FlowPort port)
        {
            _flow.ActivateConnection(task, port);
        }

        // PORTED_RVA: 0x5c3209c
        internal void CompleteTask(ProducerTask task, FlowPort port)
        {
            _flow.Complete(task, port);
        }

        // PORTED_RVA: 0x5c320b4
        internal void CompleteTaskWithAllConnections(ProducerTask task)
        {
            _flow.CompleteAll(task);
        }

        // PORTED_RVA: 0x5c320cc
        internal void EndBranchTask(ProducerTask task)
        {
            _flow.EndBranch(task);
        }

        // PORTED_RVA: 0x5c320e4
        internal void FailTask(ProducerTask task)
        {
            _flow.FailFromNode(task);
        }

        // PORTED_RVA: 0x5c320fc
        internal ProducerBranchRun StartBranch(
            ProducerTask owner,
            FlowPort port,
            ProducerScope parentScope,
            ProducerObjectiveBinding objectiveBinding,
            ProducerBranchRun watched)
        {
            return _flow.StartBranch(owner, port, parentScope, objectiveBinding, watched);
        }

        // PORTED_RVA: 0x5c32114
        internal void StopBranch(ProducerBranchRun run)
        {
            _flow.StopBranch(run);
        }

        // PORTED_RVA: 0x5c3212c
        internal void ClaimOutcome(ClaimFlowTask task)
        {
            _flow.ClaimOutcome(task);
        }

        // PORTED_RVA: 0x5c32144
        internal void StopRegion(ProducerBranch region)
        {
            _flow.StopRegion(region);
            _memory?.Forget(region);
            _spawns.CleanupBranch(region);
        }

        // PORTED_RVA: 0x5c32198
        internal bool HasSavedLoopDecision(ProducerTask task)
        {
            return _memory != null && _memory.HasSavedLoopDecision(task);
        }

        // PORTED_RVA: 0x5c321ac
        internal bool TryReplayLoopDecision(ProducerTask task, out string decision)
        {
            decision = null;
            return _memory != null && _memory.TryReplayLoopDecision(task, out decision);
        }

        // PORTED_RVA: 0x5c321fc
        internal void RecordLoopDecision(ProducerTask task, string decision)
        {
            _memory?.RecordLoopDecision(task, decision);
        }

        // PORTED_RVA: 0x5c32210
        internal void ResetFinishedIn(ProducerBranch branch, int excludedIndex)
        {
            _flow.ResetFinished(branch, excludedIndex);
        }

        // PORTED_RVA: 0x5c32228
        internal void RunFinalizerBranch(ProducerTask owner, FlowPort port, ProducerObjectiveBinding objectiveBinding)
        {
            _flow.RunFinalizerBranch(owner, port, objectiveBinding);
        }

        // PORTED_RVA: 0x5c32240
        internal bool TryFinishRun(ProducerTask task, ProducerOutcome outcome, object result)
        {
            return _flow.TryFinishRun(task, outcome, result);
        }

        // PORTED_RVA: 0x5c32258
        internal void ReleaseBranchSpawns(ProducerBranch branch)
        {
            _spawns.CleanupBranch(branch);
        }

        // PORTED_RVA: 0x5c32270
        public ProducerObjectiveBinding ObjectiveBindingFor(ProducerTask task)
        {
            ProducerBranchRun run = _flow.FindBranchRun(task);
            if (run != null && !run.ObjectiveBinding.IsEmpty)
            {
                return run.ObjectiveBinding;
            }

            return ObjectiveBinding;
        }

        // PORTED_RVA: 0x5c322e0
        public ProducerScope LaunchScopeFor(ProducerTask task)
        {
            ProducerBranchRun run = _flow.FindBranchRun(task);
            if (run != null && run.Scope != null && run.Scope.IsAlive)
            {
                return run.Scope;
            }

            return RunScope;
        }

        // PORTED_RVA: 0x5c3231c
        internal bool RequestFinish(ProducerOutcome outcome, object result)
        {
            if (State != ProducerState.Running)
            {
                return false;
            }

            if (outcome == ProducerOutcome.Failed)
            {
                Panic(
                    ProducerFailureCodes.InvalidFinishOutcome,
                    "Finish",
                    null,
                    string.Format("нода Outcome вернула исход Failed (result='{0}'), а поддерживаются только completed и stopped", result));
                return true;
            }

            if (outcome != ProducerOutcome.Completed && outcome != ProducerOutcome.Stopped)
            {
                Panic(
                    ProducerFailureCodes.UnsupportedFinishOutcome,
                    "Finish",
                    null,
                    string.Format("нода Outcome вернула неподдерживаемый исход '{0}'", outcome));
                return true;
            }

            State = ProducerState.Stopping;
            Result = result;
            Outcome = outcome;
            _flow.ResetLifecycleVisited();
            _flow.CancelActive();
            _flow.ForgetBranchRuns();
            if (State != ProducerState.Stopping)
            {
                return true;
            }

            _spawns.CleanupRunEnd();
            if (outcome == ProducerOutcome.Completed)
            {
                ActivateOnCompletedRoot();
                if (State != ProducerState.Stopping)
                {
                    return true;
                }

                ActivateOnAnyOutcomeRoot();
                if (State != ProducerState.Stopping)
                {
                    return true;
                }

                CheckpointStore?.Remove(Id);
                State = ProducerState.Completed;
                _events.RaiseCompleted();
            }
            else
            {
                ActivateOnStoppedRoot();
                if (State != ProducerState.Stopping)
                {
                    return true;
                }

                ActivateOnAnyOutcomeRoot();
                if (State != ProducerState.Stopping)
                {
                    return true;
                }

                State = ProducerState.Stopped;
                _events.RaiseStopped();
            }

            return true;
        }

        // PORTED_RVA: 0x5c326f8
        internal bool RequestStop()
        {
            if (State != ProducerState.Running)
            {
                return false;
            }

            State = ProducerState.Stopping;
            Outcome = ProducerOutcome.Stopped;
            _flow.ResetLifecycleVisited();
            _flow.CancelActive();
            _flow.ForgetBranchRuns();
            if (State != ProducerState.Stopping)
            {
                return true;
            }

            _spawns.CleanupRunEnd();
            ActivateOnStoppedRoot();
            if (State != ProducerState.Stopping)
            {
                return true;
            }

            ActivateOnAnyOutcomeRoot();
            if (State != ProducerState.Stopping)
            {
                return true;
            }

            State = ProducerState.Stopped;
            _events.RaiseStopped();
            return true;
        }

        // PORTED_RVA: 0x5c31d48
        internal void Panic(string code, string stage, string nodeId, string message, Exception exception = default)
        {
            Panic(new ProducerFailure(code, stage, nodeId, message, exception?.ToString()));
        }

        // PORTED_RVA: 0x5c31c50
        private void Panic(ProducerFailure failure)
        {
            if (!_flow.CanRunTransition)
            {
                return;
            }

            Failure = failure;
            State = ProducerState.Failed;
            _flow.CancelActive();
            _flow.ForgetBranchRuns();
            _spawns.CleanupRunEnd();
            _events.RaiseFailed();
        }

        // PORTED_RVA: 0x5c32800
        internal void FailFromManager(string code, string stage, string message, Exception exception)
        {
            Panic(code, stage, null, message, exception);
        }

        // PORTED_RVA: 0x5c32688
        private void ActivateOnCompletedRoot()
        {
            _flow.RunLifecycleBranch(_nodes.Graph?.OnCompletedIndex ?? -1, "on-completed");
        }

        // PORTED_RVA: 0x5c32598
        private void ActivateOnStoppedRoot()
        {
            _flow.RunLifecycleBranch(_nodes.Graph?.OnStoppedIndex ?? -1, "on-stopped");
        }

        // PORTED_RVA: 0x5c32608
        private void ActivateOnAnyOutcomeRoot()
        {
            _flow.ResetLifecycleVisited();
            _flow.RunLifecycleBranch(_nodes.Graph?.OnAnyOutcomeIndex ?? -1, "on-any-outcome");
        }

        // PORTED_RVA: 0x5c32810
        public void Update()
        {
            if (State != ProducerState.Running)
            {
                return;
            }

            _flow.Tick();
        }
    }
}
