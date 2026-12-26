// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerFlow
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Tasks;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerFlow
    {
        private readonly Producer _producer;
        private readonly ProducerNodeSet _nodes;
        private readonly List<ProducerTask> _active = new List<ProducerTask>();
        private readonly List<ProducerTask> _updateSnapshot = new List<ProducerTask>();
        private readonly List<ProducerTask> _pulseSnapshot = new List<ProducerTask>();
        private readonly HashSet<int> _lifecycleFinalizerVisited = new HashSet<int>();
        private readonly List<ProducerBranchRun> _branchRuns = new List<ProducerBranchRun>();
        private readonly List<ProducerTask> _deferred = new List<ProducerTask>();
        private ProducerBranchSet _rootWatchers;
        private bool[] _flowWatcherSlots;
        private bool[] _claimingWatcherSlots;
        private ProducerBranchRun _flowRun;
        private bool _flowClaimed;
        private readonly ProducerOutcomeClaims _claims = new ProducerOutcomeClaims();
        private readonly List<ProducerOutcomeClaims.Claim> _grantedClaims = new List<ProducerOutcomeClaims.Claim>();
        private ProducerPulse _pulse;
        private QuestFlowMemory _memory;
        private int _transitionDepth;
        private int _activationDepth;
        private bool _livesUntilScopeEnds;
        private bool _lifecycleFinalizerActive;
        private bool _transitionRemovedNode;
        private bool _branchMayHaveDrained;
        private bool _transitionEndedBranch;
        private bool _unhandledBranchTermination;

        // PORTED_RVA: 0x5d9595c
        public bool CanRunTransition
        {
            get
            {
                ProducerState state = _producer.State;
                if (state == ProducerState.Running)
                {
                    return true;
                }

                return state == ProducerState.Stopping && _lifecycleFinalizerActive;
            }
        }

        // PORTED_RVA: 0x5d95704
        public ProducerFlow(Producer producer, ProducerNodeSet nodes)
        {
            _producer = producer;
            _nodes = nodes;
        }

        // PORTED_RVA: 0x5d95954
        public void SetMemory(QuestFlowMemory memory)
        {
            _memory = memory;
        }

        // PORTED_RVA: 0x5d959a0
        public void ResetLifecycleVisited()
        {
            _lifecycleFinalizerVisited.Clear();
        }

        // PORTED_RVA: 0x5d959f0
        public void ActivateEntryAndWatchers(string resumeEntry = null)
        {
            _livesUntilScopeEnds = ProducerGraphKinds.IsBehavior(_producer.Description);
            if (_nodes.Graph == null)
            {
                return;
            }

            _transitionDepth++;
            try
            {
                ProducerBranchPorts rootWatcherPorts = ProducerBranchPorts.ForRoot(_producer.Description);
                _flowWatcherSlots = ResolveFlowWatcherSlots(rootWatcherPorts);
                _claimingWatcherSlots = ResolveClaimingWatcherSlots(rootWatcherPorts.All.Count);
                _flowRun = null;
                _flowClaimed = false;

                float outcomeWindow = _producer.Description is IProducerOutcomeWindowDescription windowDescription
                    ? windowDescription.OutcomeWindow
                    : 0f;
                _claims.Reset(outcomeWindow, TopClaimPriority());

                int entryIndex = _nodes.Graph.EntryIndex;
                if (resumeEntry != null && !_nodes.Graph.TryGetNodeIndex(resumeEntry, out entryIndex))
                {
                    throw new InvalidOperationException("Checkpoint entry '" + resumeEntry + "' not found");
                }

                if (_nodes.IsIndex(entryIndex))
                {
                    Activate(_nodes.Nodes[entryIndex]);
                }

                _rootWatchers = new ProducerBranchSet(_producer, null, rootWatcherPorts);
                if (_producer.State == ProducerState.Running)
                {
                    ProducerScope scope = _producer.RunScope ?? ProducerScope.CreateRoot(_producer);
                    _rootWatchers.Open(scope, default);
                    if (_producer.State == ProducerState.Running && _livesUntilScopeEnds && _nodes.Graph.OnPulseIndex >= 0)
                    {
                        _pulse = new ProducerPulse(_producer, this, _nodes, scope);
                        _pulse.Open();
                    }
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d967d0
        public void Activate(ProducerTask task, ProducerTask source = null)
        {
            if (task == null || !CanRunTransition || !_nodes.TryGetOwnedIndex(task, out int index))
            {
                return;
            }

            if (_lifecycleFinalizerActive && !_lifecycleFinalizerVisited.Add(index))
            {
                return;
            }

            if (!EnterSyncActivationDepth(task))
            {
                return;
            }

            bool enteredTransition = false;
            try
            {
                if (task.IsActiveInRun)
                {
                    _memory?.Join(task, source);
                    WakeActive(task);
                    return;
                }

                _transitionDepth++;
                enteredTransition = true;
                if (task.TaskState == ProducerTaskState.Completed)
                {
                    try
                    {
                        task.Reset();
                    }
                    catch (Exception ex)
                    {
                        _producer.Panic(
                            ProducerFailureCodes.NodeException,
                            "Reset",
                            task.Description?.Id,
                            "нода упала при сбросе",
                            ex);
                        return;
                    }

                    if (!CanRunTransition)
                    {
                        return;
                    }
                }

                AddActive(task);
                task.IncrementArrival();
                if (_memory != null && _memory.Arrive(task, source))
                {
                    _deferred.Add(task);
                    return;
                }

                StartActive(task);
            }
            finally
            {
                if (enteredTransition && --_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }

                ExitSyncActivationDepth();
            }
        }

        // PORTED_RVA: 0x5d970ac
        private void StartActive(ProducerTask task)
        {
            bool started;
            try
            {
                started = task.TryStart();
            }
            catch (Exception ex)
            {
                _producer.Panic(
                    ProducerFailureCodes.NodeException,
                    "Activate",
                    task.Description?.Id,
                    "нода упала при активации",
                    ex);
                return;
            }

            if (!started && task.TaskState != ProducerTaskState.Blocked)
            {
                RemoveActive(task);
            }
        }

        // PORTED_RVA: 0x5d972bc
        private void StartDeferred()
        {
            if (_deferred.Count == 0)
            {
                return;
            }

            ProducerTask[] tasks = _deferred.ToArray();
            _deferred.Clear();
            for (int i = 0; i < tasks.Length; i++)
            {
                if (!CanRunTransition)
                {
                    return;
                }

                ProducerTask task = tasks[i];
                if (!task.IsActiveInRun || task.TaskState != ProducerTaskState.Pending || !EnterSyncActivationDepth(task))
                {
                    continue;
                }

                _transitionDepth++;
                try
                {
                    StartActive(task);
                }
                finally
                {
                    if (--_transitionDepth == 0)
                    {
                        RunTransitionOutcomeChecks();
                    }

                    ExitSyncActivationDepth();
                }
            }
        }

        // PORTED_RVA: 0x5d974a8
        public void ActivateConnection(ProducerTask task, FlowPort port)
        {
            if (!CanRunTransition || !_nodes.TryGetOwnedIndex(task, out int index))
            {
                return;
            }

            _memory?.Emit(task, port);
            if (!CanRunTransition || task.IsGraphSink)
            {
                return;
            }

            if (_nodes.TryGetNext(index, port, out int nextIndex))
            {
                Activate(_nodes.Nodes[nextIndex], task);
            }
        }

        // PORTED_RVA: 0x5d975e4
        public void Complete(ProducerTask task, FlowPort port)
        {
            if (!CanRunTransition || !_nodes.TryGetOwnedIndex(task, out int index))
            {
                return;
            }

            if (_memory != null)
            {
                _memory.Finish(task, QuestFlowRecords.Completion(port));
            }

            if (!CanRunTransition)
            {
                return;
            }

            _transitionDepth++;
            try
            {
                RemoveActive(task);
                TakeFlow(task, index);

                bool progressed = false;
                if (!task.IsGraphSink && _nodes.TryGetNext(index, port, out int nextIndex))
                {
                    if (_pulse == null || !_pulse.TryCapture(index, port, nextIndex))
                    {
                        Activate(_nodes.Nodes[nextIndex], task);
                    }

                    progressed = true;
                }

                if (_producer.State == ProducerState.Running && !progressed && FindBranchRun(task) == null)
                {
                    _unhandledBranchTermination = true;
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d97a98
        public void CompleteAll(ProducerTask task)
        {
            if (!CanRunTransition || !_nodes.TryGetOwnedIndex(task, out int index))
            {
                return;
            }

            _memory?.Finish(task, "=*");
            if (!CanRunTransition)
            {
                return;
            }

            _transitionDepth++;
            try
            {
                RemoveActive(task);
                TakeFlow(task, index);

                bool progressed = false;
                if (!task.IsGraphSink && _nodes.Graph != null)
                {
                    int outgoingCount = _nodes.Graph.GetOutgoingCount(index);
                    for (int i = 0; i < outgoingCount; i++)
                    {
                        if (!CanRunTransition || task.TaskState != ProducerTaskState.Completed)
                        {
                            break;
                        }

                        int targetIndex = _nodes.Graph.GetOutgoingTargetIndex(index, i);
                        if (!_nodes.IsIndex(targetIndex))
                        {
                            continue;
                        }

                        if (_pulse == null || !_pulse.TryCapture(index, _nodes.Graph.GetOutgoingPort(index, i), targetIndex))
                        {
                            Activate(_nodes.Nodes[targetIndex], task);
                        }

                        progressed = true;
                    }
                }

                if (_producer.State == ProducerState.Running && !progressed && FindBranchRun(task) == null)
                {
                    _unhandledBranchTermination = true;
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d97e98
        public void EndBranch(ProducerTask task)
        {
            if (!CanRunTransition || !_nodes.TryGetOwnedIndex(task, out _))
            {
                return;
            }

            _memory?.Finish(task, "=.");
            if (!CanRunTransition)
            {
                return;
            }

            _transitionDepth++;
            try
            {
                RemoveActive(task);
                if (_producer.State == ProducerState.Running)
                {
                    _transitionEndedBranch = true;
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d98020
        public void FailFromNode(ProducerTask task)
        {
            if (!CanRunTransition || !_nodes.TryGetOwnedIndex(task, out _))
            {
                return;
            }

            RemoveActive(task);
            _producer.Panic(
                ProducerFailureCodes.NodeException,
                "Node",
                task?.Description?.Id,
                "нода '" + task?.Description?.Id + "' сообщила об ошибке");
        }

        // PORTED_RVA: 0x5d982b0
        internal void RunPulseWalk(int rootIndex)
        {
            if (!_nodes.IsIndex(rootIndex))
            {
                return;
            }

            _transitionDepth++;
            try
            {
                Activate(_nodes.Nodes[rootIndex]);
                SettlePulseDecisions();
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d98430
        private void SettlePulseDecisions()
        {
            int pass = 0;
            while (_producer.State == ProducerState.Running)
            {
                _pulseSnapshot.Clear();
                for (int i = 0; i < _active.Count; i++)
                {
                    ProducerTask task = _active[i];
                    if (task.TaskState == ProducerTaskState.Running && _nodes.Graph.IsPulseDecision(task.RuntimeIndex))
                    {
                        _pulseSnapshot.Add(task);
                    }
                }

                if (_pulseSnapshot.Count == 0)
                {
                    return;
                }

                if (pass == 64)
                {
                    _producer.Panic(
                        ProducerFailureCodes.ActivationDepthExceeded,
                        "Activate",
                        _pulseSnapshot[0].Description?.Id,
                        string.Format("пульс не успокоился за {0} проходов: цикл развилок в пути On Pulse", 64));
                    return;
                }

                for (int i = 0; i < _pulseSnapshot.Count; i++)
                {
                    ProducerTask task = _pulseSnapshot[i];
                    if (task.TaskState == ProducerTaskState.Running && !TryUpdateNode(task))
                    {
                        return;
                    }
                }

                pass++;
            }
        }

        // PORTED_RVA: 0x5d98988
        internal void ResetIdleNodes(IReadOnlyList<int> indices)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                if (_nodes.IsIndex(index) && !_nodes.Nodes[index].IsActiveInRun)
                {
                    SafeResetNode(_nodes.Nodes[index]);
                }
            }
        }

        // PORTED_RVA: 0x5d98c80
        public void RunLifecycleBranch(int rootIndex, string branchName)
        {
            if (!_nodes.IsIndex(rootIndex))
            {
                return;
            }

            _lifecycleFinalizerActive = true;
            try
            {
                Activate(_nodes.Nodes[rootIndex]);
                if (_producer.State == ProducerState.Stopping && _active.Count != 0)
                {
                    _producer.Panic(
                        ProducerFailureCodes.IncompleteFinalizer,
                        branchName,
                        _nodes.Nodes[rootIndex].Description.Id,
                        string.Format(
                            "ветка {0} оставила активными {1} ноду(ы) вместо того, чтобы отработать синхронно; в финализаторах жизненного цикла допустимы только IsInstant-ноды",
                            branchName,
                            _active.Count));
                }
            }
            finally
            {
                _lifecycleFinalizerActive = false;
            }
        }

        // PORTED_RVA: 0x5d98fac
        public ProducerBranchRun StartBranch(
            ProducerTask owner,
            FlowPort port,
            ProducerScope parentScope,
            ProducerObjectiveBinding objectiveBinding,
            ProducerBranchRun watched)
        {
            if (!CanRunTransition || parentScope == null || _nodes.Graph == null)
            {
                return null;
            }

            ProducerTask root = null;
            ProducerBranch branch;
            if (owner == null)
            {
                if (!_nodes.Graph.TryGetRootWatcher(port, out int rootIndex, out branch) || !_nodes.IsIndex(rootIndex))
                {
                    return null;
                }

                root = _nodes.Nodes[rootIndex];
            }
            else
            {
                if (!_nodes.TryGetOwnedIndex(owner, out int ownerIndex))
                {
                    return null;
                }

                branch = _nodes.Graph.GetBranch(ownerIndex, port);
            }

            if (branch.IsEmpty)
            {
                return null;
            }

            ProducerBranchRun run = new ProducerBranchRun(_producer, owner, port, branch, objectiveBinding, watched);
            if (root != null)
            {
                run.RootIndex = root.RuntimeIndex;
                run.IsFlow = IsFlowWatcherPort(port);
                if (run.IsFlow && _flowClaimed)
                {
                    return null;
                }
            }

            return Launch(run, parentScope, root);
        }

        // PORTED_RVA: 0x5d99620
        public void ClaimOutcome(ClaimFlowTask task)
        {
            if (!CanRunTransition || !task.IsActiveInRun)
            {
                return;
            }

            ProducerBranchRun watcher = FindFlowWatcherRun(task);
            if (_flowClaimed)
            {
                if (watcher == _flowRun)
                {
                    task.GrantOutcome();
                }

                return;
            }

            IProducerClock clock = _producer.Context?.Clock;
            _claims.Add(new ProducerOutcomeClaims.Claim(task, watcher), clock);
            if (_claims.IsDue(clock))
            {
                ResolveOutcome();
            }
        }

        // PORTED_RVA: 0x5d99890
        private void ResolveOutcome()
        {
            if (_claims.Count == 0)
            {
                return;
            }

            if (_flowClaimed || _producer.State != ProducerState.Running)
            {
                _claims.Clear();
                return;
            }

            _grantedClaims.Clear();
            ProducerOutcomeClaims.Claim winner = _claims.TakeWinner(_grantedClaims);
            ProducerOutcomeClaims.Claim[] granted = _grantedClaims.ToArray();
            _grantedClaims.Clear();

            _transitionDepth++;
            try
            {
                if (winner.Watcher == null)
                {
                    ClaimMainFlow();
                }
                else
                {
                    GiveFlowTo(winner.Watcher);
                }

                for (int i = 0; i < granted.Length; i++)
                {
                    if (_producer.State != ProducerState.Running)
                    {
                        break;
                    }

                    ClaimFlowTask task = granted[i].Task;
                    if (task.IsActiveInRun && task.TaskState == ProducerTaskState.Running)
                    {
                        task.GrantOutcome();
                    }
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d99bf4
        private void ClaimMainFlow()
        {
            _flowClaimed = true;
            _rootWatchers?.Retire(run => run.IsFlow && !run.TookFlow);
        }

        // PORTED_RVA: 0x5d978dc
        private void TakeFlow(ProducerTask task, int taskIndex)
        {
            if (_flowClaimed || !HasFlowWatchers() || _rootWatchers == null || _producer.State != ProducerState.Running)
            {
                return;
            }

            ProducerBranchRun run = FindBranchRun(task);
            if (run == null || !run.IsRootWatcher || !run.IsFlow || run.TookFlow || run.RootIndex != taskIndex || ClaimsAtNode(run))
            {
                return;
            }

            GiveFlowTo(run);
        }

        // PORTED_RVA: 0x5d99aec
        private void GiveFlowTo(ProducerBranchRun run)
        {
            run.TookFlow = true;
            _flowRun = run;
            _flowClaimed = true;
            StopMainFlow();
            _rootWatchers?.Retire(other => other != run && other.IsFlow);
        }

        // PORTED_RVA: 0x5d99d34
        private bool ClaimsAtNode(ProducerBranchRun run)
        {
            if (_claimingWatcherSlots == null)
            {
                return false;
            }

            if (!ProducerBranchPorts.TryGetNumber(run.Port.Name, "watcher_", out int number))
            {
                return false;
            }

            return number > 0 && number <= _claimingWatcherSlots.Length && _claimingWatcherSlots[number - 1];
        }

        // PORTED_RVA: 0x5d997ac
        private ProducerBranchRun FindFlowWatcherRun(ProducerTask task)
        {
            for (int i = _branchRuns.Count - 1; i >= 0; i--)
            {
                ProducerBranchRun run = _branchRuns[i];
                if (run.IsRootWatcher && run.IsFlow && run.Branch.Contains(task.RuntimeIndex))
                {
                    return run;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5d99e60
        private void StopMainFlow()
        {
            if (_nodes.Graph == null)
            {
                return;
            }

            List<ProducerTask> mainFlowNodes = null;
            for (int i = 0; i < _active.Count; i++)
            {
                ProducerTask task = _active[i];
                if (!_nodes.Graph.IsWatcherBranchNode(task.RuntimeIndex))
                {
                    if (mainFlowNodes == null)
                    {
                        mainFlowNodes = new List<ProducerTask>();
                    }

                    mainFlowNodes.Add(task);
                }
            }

            if (mainFlowNodes == null)
            {
                return;
            }

            _transitionDepth++;
            try
            {
                List<ProducerTask> runningToStop = null;
                foreach (ProducerTask task in mainFlowNodes)
                {
                    RemoveActive(task);
                    if (task.TaskState == ProducerTaskState.Running)
                    {
                        if (runningToStop == null)
                        {
                            runningToStop = new List<ProducerTask>();
                        }

                        runningToStop.Add(task);
                    }
                }

                if (runningToStop != null)
                {
                    foreach (ProducerTask task in runningToStop)
                    {
                        SafeStopNode(task);
                    }
                }

                foreach (ProducerTask task in mainFlowNodes)
                {
                    SafeResetNode(task);
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d99cf4
        private bool HasFlowWatchers()
        {
            if (_flowWatcherSlots == null)
            {
                return false;
            }

            for (int i = 0; i < _flowWatcherSlots.Length; i++)
            {
                if (_flowWatcherSlots[i])
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d991cc
        private bool IsFlowWatcherPort(FlowPort port)
        {
            if (_flowWatcherSlots == null)
            {
                return false;
            }

            if (!ProducerBranchPorts.TryGetNumber(port.Name, "watcher_", out int number))
            {
                return false;
            }

            return number > 0 && number <= _flowWatcherSlots.Length && _flowWatcherSlots[number - 1];
        }

        // PORTED_RVA: 0x5d96000
        private bool[] ResolveFlowWatcherSlots(ProducerBranchPorts rootWatcherPorts)
        {
            bool[] slots = new bool[rootWatcherPorts.All.Count];
            for (int i = 0; i < rootWatcherPorts.All.Count; i++)
            {
                slots[i] = rootWatcherPorts.All[i].IsFlow || BranchHoldsProducer(_nodes.Graph.GetRootWatcherReachability(i));
            }

            return slots;
        }

        // PORTED_RVA: 0x5d9a440
        private bool BranchHoldsProducer(bool[] branch)
        {
            if (branch == null)
            {
                return false;
            }

            for (int i = 0; i < branch.Length && i < _nodes.Nodes.Count; i++)
            {
                if (!branch[i])
                {
                    continue;
                }

                if (ProducerNodeSchema.HoldsProducer(_nodes.Nodes[i].Description?.GetType()))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d96248
        private bool[] ResolveClaimingWatcherSlots(int count)
        {
            bool[] slots = new bool[count];
            for (int i = 0; i < count; i++)
            {
                bool[] reachability = _nodes.Graph.GetRootWatcherReachability(i);
                if (reachability == null)
                {
                    continue;
                }

                for (int j = 0; j < reachability.Length && j < _nodes.Nodes.Count; j++)
                {
                    if (reachability[j] && _nodes.Nodes[j].Description is ClaimFlowTaskDescription)
                    {
                        slots[i] = true;
                    }
                }
            }

            return slots;
        }

        // PORTED_RVA: 0x5d964ac
        private int TopClaimPriority()
        {
            int top = 0;
            bool found = false;
            foreach (ProducerTask node in _nodes.Nodes)
            {
                if (node.Description is ClaimFlowTaskDescription claim)
                {
                    top = !found || claim.OutcomePriority > top ? claim.OutcomePriority : top;
                    found = true;
                }
            }

            return top;
        }

        // PORTED_RVA: 0x5d9a628
        internal ProducerBranchRun StartPulseChain(int sourceIndex, FlowPort port, int targetIndex, ProducerScope parentScope)
        {
            if (!CanRunTransition || parentScope == null || _nodes.Graph == null)
            {
                return null;
            }

            ProducerTask owner = null;
            ProducerTask root = null;
            ProducerBranch branch;
            if (sourceIndex < 0)
            {
                if (!_nodes.IsIndex(targetIndex))
                {
                    return null;
                }

                root = _nodes.Nodes[targetIndex];
                branch = _nodes.Graph.GetRootBranch(targetIndex);
            }
            else
            {
                if (!_nodes.IsIndex(sourceIndex))
                {
                    return null;
                }

                owner = _nodes.Nodes[sourceIndex];
                branch = _nodes.Graph.GetBranch(sourceIndex, port);
            }

            if (branch.IsEmpty)
            {
                return null;
            }

            ProducerBranchRun run = new ProducerBranchRun(_producer, owner, port, branch, default, null)
            {
                IsPulseChain = true
            };
            return Launch(run, parentScope, root);
        }

        // PORTED_RVA: 0x5d992e0
        private ProducerBranchRun Launch(ProducerBranchRun run, ProducerScope parentScope, ProducerTask root)
        {
            run.Scope = parentScope.CreateChild(run);
            if (run.Scope == null)
            {
                return null;
            }

            for (int i = 0; i < _nodes.Nodes.Count; i++)
            {
                if (run.Branch.Contains(i))
                {
                    _nodes.Nodes[i].ForgetLastOutcome();
                }
            }

            _branchRuns.Add(run);
            run.Scope.Ended += () => StopBranch(run);
            if (root != null)
            {
                Activate(root);
            }
            else
            {
                ActivateConnection(run.Owner, run.Port);
            }

            return run;
        }

        // PORTED_RVA: 0x5d9a878
        public void StopBranch(ProducerBranchRun run)
        {
            if (run != null)
            {
                StopBranch(run, run.Branch, keepLastOutcome: true);
            }
        }

        // PORTED_RVA: 0x5d9a88c
        internal void StopBranch(ProducerBranchRun run, ProducerBranch region, bool keepLastOutcome)
        {
            if (run == null || !_branchRuns.Remove(run))
            {
                return;
            }

            run.IsRunning = false;
            bool savedRemovedNode = _transitionRemovedNode;
            _transitionDepth++;
            try
            {
                List<ProducerTask> runningToStop = null;
                for (int i = 0; i < _nodes.Nodes.Count; i++)
                {
                    ProducerTask node = _nodes.Nodes[i];
                    if (region.Contains(i))
                    {
                        RemoveActive(node);
                        if (node.TaskState == ProducerTaskState.Running)
                        {
                            if (runningToStop == null)
                            {
                                runningToStop = new List<ProducerTask>();
                            }

                            runningToStop.Add(node);
                        }
                    }
                }

                if (runningToStop != null)
                {
                    foreach (ProducerTask node in runningToStop)
                    {
                        SafeStopNode(node);
                    }
                }

                for (int i = 0; i < _nodes.Nodes.Count; i++)
                {
                    if (region.Contains(i))
                    {
                        SafeResetNode(_nodes.Nodes[i], keepLastOutcome);
                    }
                }

                _producer.ReleaseBranchSpawns(region);
                if (run.IsRootWatcher)
                {
                    _transitionRemovedNode = savedRemovedNode;
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }

            run.Scope?.End();
        }

        // PORTED_RVA: 0x5d9aea8
        public void StopRegion(ProducerBranch region)
        {
            _transitionDepth++;
            try
            {
                List<ProducerTask> runningToStop = null;
                for (int i = 0; i < _nodes.Nodes.Count; i++)
                {
                    if (!region.Contains(i))
                    {
                        continue;
                    }

                    ProducerTask node = _nodes.Nodes[i];
                    RemoveActive(node);
                    if (node.TaskState == ProducerTaskState.Running)
                    {
                        if (runningToStop == null)
                        {
                            runningToStop = new List<ProducerTask>();
                        }

                        runningToStop.Add(node);
                    }
                }

                if (runningToStop != null)
                {
                    foreach (ProducerTask node in runningToStop)
                    {
                        SafeStopNode(node);
                    }
                }

                for (int i = 0; i < _nodes.Nodes.Count; i++)
                {
                    if (region.Contains(i))
                    {
                        SafeResetNode(_nodes.Nodes[i]);
                    }
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }
            }
        }

        // PORTED_RVA: 0x5d9b428
        public void ResetFinished(ProducerBranch branch, int excludedIndex)
        {
            for (int i = 0; i < _nodes.Nodes.Count; i++)
            {
                if (i == excludedIndex || !branch.Contains(i))
                {
                    continue;
                }

                ProducerTask node = _nodes.Nodes[i];
                if (node.IsActiveInRun)
                {
                    continue;
                }

                if (node.TaskState == ProducerTaskState.Completed)
                {
                    SafeResetNode(node);
                }
                else
                {
                    node.ForgetLastOutcome();
                }
            }
        }

        // PORTED_RVA: 0x5d9b5dc
        public void ForgetBranchRuns()
        {
            _rootWatchers = null;
            _flowRun = null;
            _claims.Clear();
            _pulse = null;
            if (_branchRuns.Count == 0)
            {
                return;
            }

            List<ProducerBranchRun> runs = new List<ProducerBranchRun>(_branchRuns);
            _branchRuns.Clear();
            foreach (ProducerBranchRun run in runs)
            {
                run.IsRunning = false;
                run.Scope?.End();
            }
        }

        // PORTED_RVA: 0x5d9b7f4
        public void RunFinalizerBranch(ProducerTask owner, FlowPort port, ProducerObjectiveBinding objectiveBinding)
        {
            bool enteredFinalizer = false;
            if (_producer.State == ProducerState.Stopping && !_lifecycleFinalizerActive)
            {
                _lifecycleFinalizerActive = true;
                enteredFinalizer = true;
            }

            try
            {
                ProducerScope scope = _producer.LaunchScopeFor(owner);
                if (scope == null || !scope.IsAlive)
                {
                    scope = ProducerScope.CreateRoot(owner);
                }

                ProducerBranchRun run = StartBranch(owner, port, scope, objectiveBinding, null);
                if (run != null)
                {
                    StopBranch(run, run.Branch, keepLastOutcome: true);
                }
            }
            finally
            {
                if (enteredFinalizer)
                {
                    _lifecycleFinalizerActive = false;
                }
            }
        }

        // PORTED_RVA: 0x5d979b0
        public ProducerBranchRun FindBranchRun(ProducerTask task)
        {
            if (task == null || _branchRuns.Count == 0)
            {
                return null;
            }

            for (int i = _branchRuns.Count - 1; i >= 0; i--)
            {
                if (_branchRuns[i].Branch.Contains(task.RuntimeIndex))
                {
                    return _branchRuns[i];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5d9b920
        public bool TryFinishRun(ProducerTask task, ProducerOutcome outcome, object result)
        {
            if (task == null)
            {
                return false;
            }

            for (int i = _branchRuns.Count - 1; i >= 0; i--)
            {
                ProducerBranchRun run = _branchRuns[i];
                if (run.Owner != null && run.Branch.Contains(task.RuntimeIndex) && run.Owner.TryFinishRun(outcome, result))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d9ba24
        public void CancelActive()
        {
            _deferred.Clear();
            _claims.Clear();
            if (_active.Count == 0)
            {
                return;
            }

            List<ProducerTask> active = new List<ProducerTask>(_active);
            _active.Clear();
            foreach (ProducerTask task in active)
            {
                task.SetActiveInRun(false);
            }

            foreach (ProducerTask task in active)
            {
                SafeStopNode(task);
            }
        }

        // PORTED_RVA: 0x5d9bcdc
        public void Tick()
        {
            try
            {
                _updateSnapshot.Clear();
                for (int i = 0; i < _active.Count; i++)
                {
                    _updateSnapshot.Add(_active[i]);
                }

                for (int i = 0; i < _updateSnapshot.Count; i++)
                {
                    ProducerTask task = _updateSnapshot[i];
                    if (task.TaskState == ProducerTaskState.Running && !TryUpdateNode(task))
                    {
                        return;
                    }
                }

                _pulse?.Tick();
                if (_producer.State != ProducerState.Running)
                {
                    return;
                }

                if (_rootWatchers != null)
                {
                    _rootWatchers.Tick();
                }

                if (_producer.State != ProducerState.Running)
                {
                    return;
                }

                if (_claims.IsDue(_producer.Context?.Clock))
                {
                    ResolveOutcome();
                    if (_producer.State != ProducerState.Running)
                    {
                        return;
                    }
                }

                CheckDeadlock();
            }
            catch (Exception ex)
            {
                _producer.Panic(
                    ProducerFailureCodes.UpdateException,
                    "Update",
                    null,
                    "продюсер упал при обновлении",
                    ex);
            }
        }

        // PORTED_RVA: 0x5d98754
        private bool TryUpdateNode(ProducerTask task)
        {
            if (!EnterSyncActivationDepth(task))
            {
                return false;
            }

            try
            {
                try
                {
                    task.Update();
                }
                catch (Exception ex)
                {
                    _producer.Panic(
                        ProducerFailureCodes.UpdateException,
                        "Update",
                        task.Description?.Id,
                        "нода упала при обновлении",
                        ex);
                    return false;
                }
            }
            finally
            {
                ExitSyncActivationDepth();
            }

            return _producer.State == ProducerState.Running;
        }

        // PORTED_RVA: 0x5d9c1c4
        public bool HasActiveMainFlowNodes(ProducerTask except = null)
        {
            for (int i = 0; i < _active.Count; i++)
            {
                ProducerTask task = _active[i];
                if (task == except)
                {
                    continue;
                }

                if (_nodes.Graph == null || !_nodes.Graph.IsWatcherBranchNode(task.RuntimeIndex) || IsInFlowRun(task.RuntimeIndex))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d9c310
        public bool HasActiveIn(ProducerBranch branch, int excludedIndex)
        {
            if (branch.IsEmpty)
            {
                return false;
            }

            for (int i = 0; i < _active.Count; i++)
            {
                int index = _active[i].RuntimeIndex;
                if (index >= 0 && index != excludedIndex && branch.Contains(index))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d9c3e4
        internal bool IsInCurrentPulse(ProducerTask task)
        {
            return _pulse != null && _nodes.TryGetOwnedIndex(task, out int index) && _pulse.Covers(index);
        }

        // PORTED_RVA: 0x5d9c444
        public bool HasActiveInBranch(string sourceTaskId, FlowPort sourcePort, string excludedTaskId)
        {
            if (_active.Count == 0 || _nodes.Graph == null)
            {
                return false;
            }

            if (!_nodes.Graph.TryGetNodeIndex(sourceTaskId, out int sourceIndex))
            {
                return false;
            }

            ProducerBranch branch = _nodes.Graph.GetBranch(sourceIndex, sourcePort);
            return HasActiveIn(branch, _nodes.IndexOf(excludedTaskId));
        }

        // PORTED_RVA: 0x5d9c528
        public bool HasActiveExcept(string taskId)
        {
            foreach (ProducerTask task in _active)
            {
                if (task.Description?.Id != taskId)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d96d48
        private void WakeActive(ProducerTask task)
        {
            if (task.TaskState == ProducerTaskState.Running)
            {
                task.IncrementArrival();
                return;
            }

            if (task.TaskState != ProducerTaskState.Blocked || !EnterSyncActivationDepth(task))
            {
                return;
            }

            _transitionDepth++;
            try
            {
                task.IncrementArrival();
                bool started;
                try
                {
                    started = task.TryStart();
                }
                catch (Exception ex)
                {
                    _producer.Panic(
                        ProducerFailureCodes.NodeException,
                        "Activate",
                        task.Description?.Id,
                        "нода упала при активации",
                        ex);
                    return;
                }

                if (!started && task.TaskState != ProducerTaskState.Blocked)
                {
                    RemoveActive(task);
                }
            }
            finally
            {
                if (--_transitionDepth == 0)
                {
                    RunTransitionOutcomeChecks();
                }

                ExitSyncActivationDepth();
            }
        }

        // PORTED_RVA: 0x5d9c70c
        private void CheckSilence()
        {
            bool removedNode = _transitionRemovedNode;
            bool endedBranch = _transitionEndedBranch;
            _transitionRemovedNode = false;
            _transitionEndedBranch = false;
            if (_livesUntilScopeEnds || !removedNode || _producer.State != ProducerState.Running)
            {
                return;
            }

            if (HasActiveMainFlowNodes())
            {
                return;
            }

            if (!endedBranch || _unhandledBranchTermination)
            {
                _producer.Panic(
                    ProducerFailureCodes.Silence,
                    "Transition",
                    null,
                    "все активные ноды закончились, так и не дойдя до Outcome");
                return;
            }

            if (HasFlowDrainHolder())
            {
                return;
            }

            _producer.RequestFinish(ProducerOutcome.Completed, null);
        }

        // PORTED_RVA: 0x5d9c8e4
        private void RunTransitionOutcomeChecks()
        {
            StartDeferred();
            CheckSilence();
            CheckDeadlock();
            NotifyDrainedBranches();
        }

        // PORTED_RVA: 0x5d9c90c
        private void NotifyDrainedBranches()
        {
            if (!_branchMayHaveDrained || _producer.State != ProducerState.Running)
            {
                return;
            }

            _branchMayHaveDrained = false;
            List<ProducerBranchRun> drained = null;
            foreach (ProducerBranchRun run in _branchRuns)
            {
                if (run.Drained != null && !HasActiveIn(run.Branch, -1))
                {
                    if (drained == null)
                    {
                        drained = new List<ProducerBranchRun>();
                    }

                    drained.Add(run);
                }
            }

            if (drained == null)
            {
                return;
            }

            foreach (ProducerBranchRun run in drained)
            {
                Action<ProducerBranchRun> callback = run.Drained;
                run.Drained = null;
                if (callback != null && run.IsRunning && _producer.State == ProducerState.Running)
                {
                    callback(run);
                }
            }
        }

        // PORTED_RVA: 0x5d9c0a0
        private void CheckDeadlock()
        {
            if (!CanRunTransition || _active.Count == 0)
            {
                return;
            }

            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].TaskState != ProducerTaskState.Blocked)
                {
                    return;
                }
            }

            _producer.Panic(
                ProducerFailureCodes.Deadlock,
                "Transition",
                null,
                "все активные ноды в Blocked и ждут приходов, которых уже не будет");
        }

        // PORTED_RVA: 0x5d9c81c
        private bool HasFlowDrainHolder()
        {
            for (int i = 0; i < _branchRuns.Count; i++)
            {
                ProducerBranchRun run = _branchRuns[i];
                if (run.IsRunning && run.IsRootWatcher && run.IsFlow && HasActiveIn(run.Branch, -1))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5d9c2c8
        private bool IsInFlowRun(int nodeIndex)
        {
            return _flowRun != null && _flowRun.IsRunning && _flowRun.Branch.Contains(nodeIndex);
        }

        // PORTED_RVA: 0x5d96ff0
        private void AddActive(ProducerTask task)
        {
            _active.Add(task);
            task.SetActiveInRun(true);
        }

        // PORTED_RVA: 0x5d97214
        private void RemoveActive(ProducerTask task)
        {
            if (!_active.Remove(task))
            {
                return;
            }

            if (_claims.Count > 0)
            {
                _claims.Withdraw(task);
            }

            task.SetActiveInRun(false);
            _transitionRemovedNode = true;
            _branchMayHaveDrained = true;
        }

        // PORTED_RVA: 0x5d9a3a8
        private void SafeStopNode(ProducerTask task)
        {
            if (task == null)
            {
                return;
            }

            try
            {
                task.Stop();
            }
            catch (Exception ex)
            {
                LogNodeException(task, ex);
            }
        }

        // PORTED_RVA: 0x5d98bec
        private void SafeResetNode(ProducerTask task, bool keepLastOutcome = false)
        {
            try
            {
                task.Reset(keepLastOutcome);
            }
            catch (Exception ex)
            {
                LogNodeException(task, ex);
            }
        }

        // PORTED_RVA: 0x5d96ba8
        private bool EnterSyncActivationDepth(ProducerTask task)
        {
            if (_activationDepth < 64)
            {
                _activationDepth++;
                return true;
            }

            _producer.Panic(
                ProducerFailureCodes.ActivationDepthExceeded,
                "Activate",
                task?.Description?.Id,
                string.Format("глубина синхронных активаций превысила {0}", 64));
            return false;
        }

        // PORTED_RVA: 0x5d9cc78
        private void ExitSyncActivationDepth()
        {
            if (_activationDepth > 0)
            {
                _activationDepth--;
            }
        }

        // PORTED_RVA: 0x5d96fec
        private void LogNodeException(ProducerTask task, Exception exception)
        {
        }
    }
}
