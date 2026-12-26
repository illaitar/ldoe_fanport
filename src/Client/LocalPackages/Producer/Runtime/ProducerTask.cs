// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using LocalPackages.Producer.Common.Descriptions;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public abstract class ProducerTask
    {
        private readonly struct ValueInputSource
        {
            public readonly string NodeId;
            public readonly FlowPort Port;

            // PORTED_RVA: 0x5f100c4
            public ValueInputSource(string nodeId, FlowPort port)
            {
                NodeId = nodeId;
                Port = port;
            }
        }

        private readonly struct BoundDataResolver : BoundDataTemplate.IValueResolver
        {
            private readonly ProducerTask _task;

            // PORTED_RVA: 0x5f1145c
            public BoundDataResolver(ProducerTask task)
            {
                _task = task;
            }

            // PORTED_RVA: 0x5f11464
            public object Resolve(ProducerInputBinding binding)
            {
                return _task.ResolveBindingValueOrDefault(binding);
            }
        }

        private static readonly object DefaultIntValue = 0;
        private static readonly object DefaultFloatValue = 0f;
        private static readonly object DefaultBoolValue = false;
        private static readonly object DefaultBoundsListValue = new List<Bounds>();
        private static readonly object DefaultVector3Value = Vector3.zero;
        private Producer _producer;
        private ProducerOutputStore _outputs;
        private IReadOnlyDictionary<string, IProducerValueNode> _valueNodes;
        private ProducerValueEvaluation _valueEvaluation;
        private ProducerValueEvaluation _borrowedEvaluation;
        private ValueInputSource[] _valueInputs;
        private IReadOnlyList<string> _passThrough;
        private IReadOnlyList<IDictionary<string, object>> _passThroughEmissions;
        private IDictionary<string, object> _passThroughOutputs;
        private ProducerOutputSnapshot _deferredOutputs;
        private readonly ProducerTaskDescription _inputDescription;
        private Dictionary<string, BoundDataTemplate> _boundDataTemplatesByRoot;

        public event Action<ProducerTask> OnStarted;
        public event Action<ProducerTask> OnCompleted;
        public event Action<ProducerTask> OnFailed;
        public event Action<ProducerTask, ProducerTaskState> OnStateChanged;

        // PORTED_RVA: 0x5f0e300
        public IProducerTaskDescription Description { get; }

        // PORTED_RVA: 0x5f0e308
        // PORTED_RVA: 0x5f0e310
        public ProducerTaskState TaskState { get; private set; }

        // PORTED_RVA: 0x5f0e318
        public IProducerContext Context { get; }

        // PORTED_RVA: 0x5f0e320
        public ProducerOutputStore Outputs
        {
            get
            {
                if (_outputs == null)
                    _outputs = new ProducerOutputStore();

                return _outputs;
            }
        }

        // PORTED_RVA: 0x5f0e38c
        public ProducerValueResolver Values => new ProducerValueResolver(this);

        // PORTED_RVA: 0x5f0e3a8
        // PORTED_RVA: 0x5f0e3b0
        public int ArrivalCount { get; private set; }

        // PORTED_RVA: 0x5f0e3b8
        // PORTED_RVA: 0x5f0e3c0
        public ProducerTaskState? LastOutcome { get; private set; }

        // PORTED_RVA: 0x5f0e3c8
        public ProducerTaskState ShownState
        {
            get
            {
                if (TaskState == ProducerTaskState.Pending && LastOutcome.HasValue)
                    return LastOutcome.Value;

                return TaskState;
            }
        }

        // PORTED_RVA: 0x5f0e9a4
        public virtual bool NeedsTick => true;

        // PORTED_RVA: 0x5f0e9ac
        public virtual bool IsInstant => false;

        // PORTED_RVA: 0x5f0e9b4
        internal virtual bool IsGraphSink => false;

        // PORTED_RVA: 0x5f0effc
        // PORTED_RVA: 0x5f0f004
        internal int RuntimeIndex { get; private set; } = -1;

        // PORTED_RVA: 0x5f0f00c
        // PORTED_RVA: 0x5f0f014
        internal bool IsActiveInRun { get; private set; }

        // PORTED_RVA: 0x5f0f024
        protected internal Producer RuntimeProducer => _producer;

        // PORTED_RVA: 0x5f0f02c
        internal ProducerTaskDescription InputDescription => _inputDescription;

        // PORTED_RVA: 0x5f0f034
        internal bool HasInputBindings { get; }

        // PORTED_RVA: 0x5f10690
        protected internal static bool LogsTrace => false;

        // PORTED_RVA: 0x5f106f4
        internal virtual bool ReplaysSavedOutcome => false;

        // PORTED_RVA: 0x5f108fc
        protected internal ProducerObjectiveBinding ObjectiveBinding =>
            _producer != null ? _producer.ObjectiveBindingFor(this) : default;

        // PORTED_RVA: 0x5f10924
        protected ProducerScope LaunchScope
        {
            get
            {
                if (_producer != null)
                {
                    ProducerScope scope = _producer.LaunchScopeFor(this);
                    if (scope != null)
                        return scope;
                }

                return Context.Scope;
            }
        }

        // PORTED_RVA: 0x5f0f03c
        protected ProducerTask(IProducerTaskDescription description, IProducerContext context)
        {
            Description = description;
            Context = context;
            TaskState = ProducerTaskState.Pending;
            _inputDescription = description as ProducerTaskDescription;
            HasInputBindings = _inputDescription != null && _inputDescription.HasInputBindings;
        }

        // PORTED_RVA: 0x5f0e9bc
        internal virtual bool IsSpawnAlive(SpawnedEntity spawn) => false;

        // PORTED_RVA: 0x5f0e9c4
        internal virtual void CleanupSpawn(SpawnedEntity spawn)
        {
        }

        // PORTED_RVA: 0x5f0e9c8
        internal virtual void CleanupSpawnOnLeave(SpawnedEntity spawn)
        {
            CleanupSpawn(spawn);
        }

        // PORTED_RVA: 0x5f0e9d4
        internal void TrackSpawn(SpawnedEntity spawn)
        {
            if (spawn == null)
                return;

            if (spawn.CleanupOnLeave && !TryGiveToLocationVisit(spawn))
                spawn.CleanupOnEnd = true;

            Context.EntityTracker.TrackSpawn(spawn);
        }

        // PORTED_RVA: 0x5f0db10
        internal void ReleaseSpawn(SpawnedEntity spawn)
        {
            ReleaseSpawn(spawn, CleanupSpawn);
        }

        // PORTED_RVA: 0x5f0ee90
        private void ReleaseSpawn(SpawnedEntity spawn, Action<SpawnedEntity> cleanup)
        {
            Context.EntityTracker?.Events.Release(spawn);
            cleanup(spawn);
        }

        // PORTED_RVA: 0x5f0eaac
        private bool TryGiveToLocationVisit(SpawnedEntity spawn)
        {
            if (spawn.Location == null)
                return false;

            IEntityContext entityContext = Context.EntityContext;
            if (entityContext == null)
                return false;

            ProducerScope scope = entityContext.ProducerScopes?.ForLocation(spawn.Location);
            if (scope == null)
                return false;

            scope.Ended += () => ReleaseSpawn(spawn, CleanupSpawnOnLeave);
            return true;
        }

        // PORTED_RVA: 0x5f0f01c
        internal void SetActiveInRun(bool active)
        {
            IsActiveInRun = active;
        }

        // PORTED_RVA: 0x5f0f164
        public virtual bool TryStart()
        {
            if (TaskState != ProducerTaskState.Pending && TaskState != ProducerTaskState.Blocked)
                return false;

            if (_passThrough != null)
            {
                IReadOnlyList<string> pass = _passThrough;
                IReadOnlyList<IDictionary<string, object>> emissions = _passThroughEmissions;
                IDictionary<string, object> outputs = _passThroughOutputs;
                _passThrough = null;
                _passThroughEmissions = null;
                _passThroughOutputs = null;
                PassThrough(pass, emissions, outputs);
                return true;
            }

            bool prepared = PrepareValueInputs();
            SetState(ProducerTaskState.Running);
            if (!prepared)
            {
                Fail();
            }
            else
            {
                OnStart();
                _deferredOutputs = null;
                if (TaskState == ProducerTaskState.Running)
                    OnStarted?.Invoke(this);
            }

            _deferredOutputs = null;
            return true;
        }

        // PORTED_RVA: 0x5f0f9c8
        public virtual void Update()
        {
            if (TaskState != ProducerTaskState.Running)
                return;

            OnUpdate();
            if (TaskState == ProducerTaskState.Running && CanComplete())
                Complete();
        }

        // PORTED_RVA: 0x5f0fa80
        protected virtual bool CanComplete() => true;

        // PORTED_RVA: 0x5f0fa88
        public virtual void Stop()
        {
            _deferredOutputs = null;
            if (TaskState != ProducerTaskState.Running)
                return;

            OnStop();
            _valueEvaluation?.Reset();
            SetState(ProducerTaskState.Pending);
        }

        protected abstract void OnStart();

        // PORTED_RVA: 0x5f0fb70
        protected virtual void OnUpdate()
        {
        }

        // PORTED_RVA: 0x5f0fb74
        protected virtual void OnStop()
        {
        }

        // PORTED_RVA: 0x5f0fb78
        protected virtual void OnComplete()
        {
        }

        // PORTED_RVA: 0x5f0fb7c
        protected virtual void OnReset()
        {
        }

        // PORTED_RVA: 0x5f06cd8
        public void SetOutputStore(ProducerOutputStore outputs)
        {
            _outputs = outputs ?? new ProducerOutputStore();
        }

        // PORTED_RVA: 0x5f06d4c
        public void SetValueNodes(IReadOnlyDictionary<string, IProducerValueNode> nodes)
        {
            _valueNodes = nodes;
            _valueEvaluation = null;
            _valueInputs = CollectValueInputs(nodes);
        }

        // PORTED_RVA: 0x5f0fb80
        private ValueInputSource[] CollectValueInputs(IReadOnlyDictionary<string, IProducerValueNode> nodes)
        {
            if (nodes == null || !HasInputBindings || nodes.Count == 0)
                return null;

            List<ValueInputSource> list = null;
            foreach (ProducerInputBinding binding in _inputDescription.GetActiveInputBindings())
            {
                if (binding.Source == ProducerInputSource.NodeOutput
                    && !string.IsNullOrEmpty(binding.SourceNodeId)
                    && nodes.ContainsKey(binding.SourceNodeId))
                {
                    if (list == null)
                        list = new List<ValueInputSource>();

                    list.Add(new ValueInputSource(binding.SourceNodeId, new FlowPort(binding.SourcePort)));
                }
            }

            return list?.ToArray();
        }

        // PORTED_RVA: 0x5f0f74c
        private bool PrepareValueInputs()
        {
            if (_valueInputs == null)
                return true;

            if (_valueEvaluation == null)
                _valueEvaluation = new ProducerValueEvaluation(this, _valueNodes);

            _valueEvaluation.BeginActivation();
            for (int i = 0; i < _valueInputs.Length; i++)
            {
                if (!_valueEvaluation.Prepare(_valueInputs[i].NodeId, _valueInputs[i].Port))
                    return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5f10248
        internal void SetBorrowedEvaluation(ProducerValueEvaluation evaluation)
        {
            _borrowedEvaluation = evaluation;
        }

        // PORTED_RVA: 0x5f10250
        internal bool TryResolveNodeOutput(string nodeId, FlowPort port, out object value)
        {
            ProducerValueEvaluation evaluation = _borrowedEvaluation;
            if (evaluation == null && (_valueEvaluation == null || TaskState < ProducerTaskState.Running))
                return TryResolveStoredNodeOutput(nodeId, port, out value);

            return (evaluation ?? _valueEvaluation).TryResolve(nodeId, port, out value);
        }

        // PORTED_RVA: 0x5f1057c
        internal bool TryResolveNumericNodeOutput(string nodeId, FlowPort port, out NumericValue value)
        {
            ProducerValueEvaluation evaluation = _borrowedEvaluation;
            if (evaluation == null && (_valueEvaluation == null || TaskState < ProducerTaskState.Running))
            {
                value = default;
                return TryResolveStoredNodeOutput(nodeId, port, out object raw)
                    && NumericValue.TryFromObject(raw, out value);
            }

            return (evaluation ?? _valueEvaluation).TryResolveNumeric(nodeId, port, out value);
        }

        // PORTED_RVA: 0x5f10520
        internal bool TryResolveStoredNodeOutput(string nodeId, FlowPort port, out object value)
        {
            if (_deferredOutputs != null)
                return _deferredOutputs.TryGet(nodeId, port, out value);

            return Outputs.TryGet(nodeId, port, out value);
        }

        // PORTED_RVA: 0x5f10688
        internal void SetDeferredOutputs(ProducerOutputSnapshot outputs)
        {
            _deferredOutputs = outputs;
        }

        // PORTED_RVA: 0x5f06cac
        internal void SetRuntimeOwner(Producer producer, int runtimeIndex)
        {
            _producer = producer;
            RuntimeIndex = runtimeIndex;
        }

        // PORTED_RVA: 0x5f1069c
        internal virtual void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
        }

        // PORTED_RVA: 0x5f106a0
        public virtual void IncrementArrival()
        {
            ArrivalCount++;
        }

        // PORTED_RVA: 0x5f106b0
        internal void PassThroughOnNextStart(IReadOnlyList<string> pass, IReadOnlyList<IDictionary<string, object>> emissions, IDictionary<string, object> outputs)
        {
            _passThrough = pass;
            _passThroughEmissions = emissions;
            _passThroughOutputs = outputs;
        }

        // PORTED_RVA: 0x5f0f2fc
        private void PassThrough(IReadOnlyList<string> pass, IReadOnlyList<IDictionary<string, object>> emissions, IDictionary<string, object> outputs)
        {
            int lastIndex = pass.Count - 1;
            for (int i = 0; i < lastIndex; i++)
            {
                Outputs.RestoreForNode(Description.Id, emissions[i]);
                _producer?.ActivateTaskConnection(this, new FlowPort(pass[i]));
                if (!IsActiveInRun || TaskState != ProducerTaskState.Pending)
                    return;
            }

            Outputs.RestoreForNode(Description.Id, outputs);
            SetState(ProducerTaskState.Completed);
            OnCompleted?.Invoke(this);

            string completion = pass[lastIndex];
            if (completion == QuestFlowRecords.CompleteAllToken)
                _producer?.CompleteTaskWithAllConnections(this);
            else if (completion == QuestFlowRecords.EndBranchToken)
                _producer?.EndBranchTask(this);
            else
                _producer?.CompleteTask(this, QuestFlowRecords.CompletedPort(completion));
        }

        // PORTED_RVA: 0x5f10754
        public void Reset()
        {
            Reset(false);
        }

        // PORTED_RVA: 0x5f1075c
        internal void Reset(bool keepLastOutcome)
        {
            _passThrough = null;
            _passThroughEmissions = null;
            _passThroughOutputs = null;
            _deferredOutputs = null;
            ArrivalCount = 0;
            _valueEvaluation?.Reset();
            Outputs.ClearForNode(Description.Id);
            OnReset();
            SetState(ProducerTaskState.Pending);
            if (!keepLastOutcome)
                LastOutcome = null;
        }

        // PORTED_RVA: 0x5f108a4
        internal void ForgetLastOutcome()
        {
            LastOutcome = null;
        }

        // PORTED_RVA: 0x5f106fc
        protected void Activate(FlowPort port)
        {
            _producer?.ActivateTaskConnection(this, port);
        }

        // PORTED_RVA: 0x5f108ac
        protected bool HasActiveTasksIn(ProducerBranch branch, bool excludeSelf)
        {
            if (_producer == null)
                return false;

            return _producer.HasActiveTasksIn(branch, excludeSelf ? RuntimeIndex : -1);
        }

        // PORTED_RVA: 0x5f108d4
        protected void ResetFinishedIn(ProducerBranch branch, bool excludeSelf)
        {
            _producer?.ResetFinishedIn(branch, excludeSelf ? RuntimeIndex : -1);
        }

        // PORTED_RVA: 0x5f109ec
        protected internal ProducerBranchRun StartBranch(FlowPort port, ProducerScope parentScope, ProducerObjectiveBinding objectiveBinding, ProducerBranchRun watched = null)
        {
            return _producer != null ? _producer.StartBranch(this, port, parentScope, objectiveBinding, watched) : null;
        }

        // PORTED_RVA: 0x5f10a1c
        protected internal void StopBranch(ProducerBranchRun run)
        {
            _producer?.StopBranch(run);
        }

        // PORTED_RVA: 0x5f10a30
        protected internal void RunFinalizerBranch(FlowPort port, ProducerObjectiveBinding objectiveBinding)
        {
            _producer?.RunFinalizerBranch(this, port, objectiveBinding);
        }

        // PORTED_RVA: 0x5f10a58
        internal virtual bool TryFinishRun(ProducerOutcome outcome, object result) => false;

        // PORTED_RVA: 0x5f0fa20
        protected void Complete()
        {
            Complete(FlowPort.Default);
        }

        // PORTED_RVA: 0x5f10a60
        protected void Complete(FlowPort port)
        {
            if (TaskState != ProducerTaskState.Running)
                return;

            OnComplete();
            SetState(ProducerTaskState.Completed);
            OnCompleted?.Invoke(this);
            _producer?.CompleteTask(this, port);
        }

        // PORTED_RVA: 0x5f10b28
        protected void CompleteAll()
        {
            if (TaskState != ProducerTaskState.Running)
                return;

            OnComplete();
            SetState(ProducerTaskState.Completed);
            OnCompleted?.Invoke(this);
            _producer?.CompleteTaskWithAllConnections(this);
        }

        // PORTED_RVA: 0x5f10be8
        protected void EndBranch()
        {
            if (TaskState != ProducerTaskState.Running)
                return;

            OnComplete();
            SetState(ProducerTaskState.Completed);
            OnCompleted?.Invoke(this);
            _producer?.EndBranchTask(this);
        }

        // PORTED_RVA: 0x5f0f91c
        protected void Fail()
        {
            if (TaskState != ProducerTaskState.Running)
                return;

            SetState(ProducerTaskState.Failed);
            OnFailed?.Invoke(this);
            _producer?.FailTask(this);
        }

        // PORTED_RVA: 0x67a1c50
        protected T GetBoundDataInstance<T>(string rootJsonKey, object fallbackValue, ref BoundDataInstanceCache<T> cache, Func<object, T> build, T unboundValue)
        {
            if (cache == null)
            {
                BoundDataTemplate template = GetBoundDataTemplate(rootJsonKey, fallbackValue);
                if (!template.HasBindings)
                    return unboundValue;

                cache = new BoundDataInstanceCache<T>(template, build);
            }

            if (!cache.HasBindings)
                return unboundValue;

            return cache.GetOrBuild(new BoundDataResolver(this));
        }

        // PORTED_RVA: 0x5f10ca8
        private BoundDataTemplate GetBoundDataTemplate(string rootJsonKey, object fallbackValue)
        {
            if (_inputDescription == null)
                return BoundDataTemplate.Create(rootJsonKey, fallbackValue, null);

            return GetBoundDataTemplate(rootJsonKey, fallbackValue, _inputDescription);
        }

        // PORTED_RVA: 0x5f10d3c
        private BoundDataTemplate GetBoundDataTemplate(string rootJsonKey, object fallbackValue, ProducerTaskDescription taskDescription)
        {
            if (_boundDataTemplatesByRoot == null)
                _boundDataTemplatesByRoot = new Dictionary<string, BoundDataTemplate>();

            if (_boundDataTemplatesByRoot.TryGetValue(rootJsonKey, out BoundDataTemplate cached))
                return cached;

            BoundDataTemplate template = BoundDataTemplate.Create(rootJsonKey, fallbackValue, taskDescription.GetInputBindings());
            _boundDataTemplatesByRoot[rootJsonKey] = template;
            return template;
        }

        // PORTED_RVA: 0x5f10ea0
        public virtual string GetRuntimeDisplayValue() => null;

        // PORTED_RVA: 0x5f0f864
        protected void SetState(ProducerTaskState newState)
        {
            if (TaskState == newState)
                return;

            TaskState = newState;
            if (newState == ProducerTaskState.Blocked || newState == ProducerTaskState.Running)
                LastOutcome = null;
            else if (newState == ProducerTaskState.Completed || newState == ProducerTaskState.Failed)
                LastOutcome = newState;

            OnStateChanged?.Invoke(this, newState);
        }

        // PORTED_RVA: 0x5f10ea8
        private bool TryResolveInputBinding(ProducerInputBinding binding, out object value)
        {
            value = null;
            if (binding == null)
                return false;

            if (binding.Source == ProducerInputSource.NodeOutput)
                return TryResolveNodeOutput(binding.SourceNodeId, new FlowPort(binding.SourcePort), out value);

            string key = binding.BlackboardKey;
            if (string.IsNullOrEmpty(key))
                return false;

            return Context.TryGetRawValue(key, out value);
        }

        // PORTED_RVA: 0x5f10fdc
        private object ResolveBindingValueOrDefault(ProducerInputBinding binding)
        {
            if (!TryResolveInputBinding(binding, out object value))
                value = GetDefaultInputValue(binding);

            return value;
        }

        // PORTED_RVA: 0x5f11060
        private static object GetDefaultInputValue(ProducerInputBinding binding)
        {
            string valueType = binding?.ValueType;
            if (string.IsNullOrEmpty(valueType))
                return null;

            if (string.Equals(valueType, "int", StringComparison.OrdinalIgnoreCase))
                return DefaultIntValue;
            if (string.Equals(valueType, "float", StringComparison.OrdinalIgnoreCase))
                return DefaultFloatValue;
            if (string.Equals(valueType, "bool", StringComparison.OrdinalIgnoreCase))
                return DefaultBoolValue;
            if (string.Equals(valueType, "string", StringComparison.OrdinalIgnoreCase))
                return string.Empty;
            if (string.Equals(valueType, "vector3", StringComparison.OrdinalIgnoreCase))
                return DefaultVector3Value;
            if (string.Equals(valueType, "bounds_list", StringComparison.OrdinalIgnoreCase)
                || string.Equals(valueType, "boundslist", StringComparison.OrdinalIgnoreCase))
                return DefaultBoundsListValue;

            return null;
        }
    }
}
