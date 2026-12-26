// PORTED_CLASS: Assets.Core.Models.Producers.ProducerQuest
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.SerializableModels;
using Extensions;
using LdoeClient.Utils;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public sealed class ProducerQuest : IQuest, IModel, ISerializableObject, IProducerObjectives
    {
        private const string BlackboardKey = "producer_blackboard";
        private const string ResultKey = "producer_result";
        private const string PassedProgressBranchesKey = "passed_progress_branches";
        private const string FlowKey = "flow";

        private readonly ProducerQuestDescription _description;
        private readonly IEntityContext _entityContext;
        private readonly IAnalyticsManager _analyticsManager;
        private readonly Dictionary<string, ITask> _tasks = new Dictionary<string, ITask>();
        private readonly Dictionary<string, TaskState> _lastTaskStates = new Dictionary<string, TaskState>();
        private IDictionary<string, object> _blackboard;
        private object _savedResult;
        private string _resultError;
        private string _blackboardError;
        private string _flowError;
        private object _invalidBlackboard;
        private object _invalidFlow;
        private bool _attached;
        private readonly int _ownerThreadId = Environment.CurrentManagedThreadId;
        private IDictionary<string, object> _saveState;
        private int _changes;
        private int _preparedChanges;

        public event Action<string, bool> QuestPinned = delegate { };
        public event Action<string> QuestStartedEvent = delegate { };
        public event Action<string> QuestFinishedEvent = delegate { };
        public event Action<string> QuestRestartedEvent = delegate { };
        public event Action<string> QuestCanceledEvent = delegate { };
        public event Action<string, string> TaskStartedEvent = delegate { };
        public event Action<string, string> TaskFinishedEvent = delegate { };
        public event Action<string, string> TaskChangedEvent = delegate { };
        public event Action<string, string> TaskStateChangedEvent = delegate { };
        public event Action<string, string> TaskProgressChanged = delegate { };
        internal event Action<string> Restarting = delegate { };

        // PORTED_RVA: 0x5c83fb8
        public string Id => _description.Id;

        // PORTED_RVA: 0x5c83fd0
        public string QuestId => _description.Id;

        // PORTED_RVA: 0x5c83fe8
        public long StartTs { get; }

        // PORTED_RVA: 0x5c83ff0
        // PORTED_RVA: 0x5c83ff8
        public QuestNodeState State { get; private set; }

        // PORTED_RVA: 0x5c84000
        public IDictionary<string, ITask> Tasks => _tasks;

        // PORTED_RVA: 0x5c84008
        public IQuestViewDescription Description => _description;

        // PORTED_RVA: 0x5c84010
        // PORTED_RVA: 0x5c84018
        public bool IsPinnedByPlayer { get; private set; }

        // PORTED_RVA: 0x5c84020
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c84028
        // PORTED_RVA: 0x5c84030
        public object Result { get; private set; }

        // PORTED_RVA: 0x5c84038
        internal string ResultError => _resultError;

        // PORTED_RVA: 0x5c84040
        internal string RuntimeSaveError => _blackboardError ?? _flowError ?? FlowRecords.Error;

        // PORTED_RVA: 0x5c84070
        public QuestFlowRecords FlowRecords { get; }

        // PORTED_RVA: 0x5c84078
        // PORTED_RVA: 0x5c84080
        public IDictionary<string, object> Blackboard
        {
            get => _blackboard;
            set
            {
                _blackboard = value;
                _blackboardError = null;
                _invalidBlackboard = null;
                MarkSave();
            }
        }

        // PORTED_RVA: 0x5c84198
        public ProducerQuest(
            ProducerQuestDescription description,
            IEntityContext entityContext,
            IDictionary<string, object> initNode,
            QuestNodeState state,
            IAnalyticsManager analyticsManager)
        {
            _description = description;
            _entityContext = entityContext;
            _analyticsManager = analyticsManager;

            double now = entityContext.TsNow.Now;
            long defaultStartTs = double.IsPositiveInfinity(now) ? long.MinValue : (long)now;
            StartTs = initNode.GetLong("start_ts", defaultStartTs);
            IsPinnedByPlayer = initNode.GetBool("pinned", false);

            if (initNode.TryGetValue(BlackboardKey, out object rawBlackboard))
            {
                if (rawBlackboard is IDictionary<string, object> dict)
                {
                    _blackboard = dict;
                }
                else
                {
                    _invalidBlackboard = ProducerCheckpointStore.CloneValue(rawBlackboard);
                    _blackboardError = "Saved quest blackboard must be a dictionary";
                }
            }

            ReadResult(initNode);

            object rawFlow = null;
            if (initNode.TryGetValue(FlowKey, out rawFlow) && !(rawFlow is IDictionary<string, object>))
            {
                _invalidFlow = ProducerCheckpointStore.CloneValue(rawFlow);
                _flowError = "Saved quest flow must be a dictionary";
            }

            FlowRecords = QuestFlowRecords.Restore(rawFlow as IDictionary<string, object>);
            FlowRecords.Changed += MarkSave;
            State = state;

            IDictionary<string, object> tasksNode = initNode.TryGetNode("tasks");
            foreach (ProducerQuestTaskDescription taskDesc in description.Tasks)
            {
                IDictionary<string, object> taskNode = tasksNode.TryGetNode(taskDesc.Objective.Objective);
                TaskState savedState = (TaskState)taskNode.GetInt("state", 0);
                TaskState taskState = state == QuestNodeState.Completed && (savedState == TaskState.Paused || savedState == TaskState.InProcess)
                    ? TaskState.Failed
                    : savedState;
                int counter = taskNode.GetInt("task_counter", 0);
                bool rewarded = taskNode.GetBool("rewarded", false);
                List<string> passedBranches = taskNode.GetStringList(PassedProgressBranchesKey);
                _tasks[taskDesc.Objective.Objective] = new ProducerQuestTask(taskDesc, entityContext, taskState, counter, rewarded, passedBranches);
            }

            PrepareForSave();
        }

        // PORTED_RVA: 0x5c85bf4
        public IProducerObjective Find(string objectiveId)
        {
            if (objectiveId != null && _tasks.TryGetValue(objectiveId, out ITask task))
            {
                return (ProducerQuestTask)task;
            }

            return null;
        }

        // PORTED_RVA: 0x5c85c9c
        public void Init()
        {
            if (_attached)
            {
                return;
            }

            _attached = true;
            foreach (ITask task in _tasks.Values)
            {
                task.Init();
                _lastTaskStates[task.Id] = task.State;
                task.ChangedEvent += OnTaskChanged;
                task.StartEvent += OnTaskStarted;
                task.FinishEvent += OnTaskFinished;
                ((ICountableTask)task).CounterChanged += OnTaskCounterChanged;
            }
        }

        // PORTED_RVA: 0x5c8621c
        public void Start()
        {
            State = QuestNodeState.InProcess;
            _description.ActivateReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestActivated(_description.Id);
            QuestStartedEvent(_description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c86478
        public void Restart(ICollection<string> resetTaskIds = null)
        {
            if (resetTaskIds != null && resetTaskIds.Count > 0)
            {
                if (RuntimeSaveError != null)
                {
                    throw new InvalidOperationException($"Quest '{Id}' needs a full restart: {RuntimeSaveError}");
                }

                Restarting(_description.Id);
            }

            foreach (ITask task in _tasks.Values)
            {
                if (resetTaskIds == null || resetTaskIds.Count <= 0 || resetTaskIds.Contains(task.Id))
                {
                    ((ProducerQuestTask)task).Restart();
                }
            }

            if (resetTaskIds == null || resetTaskIds.Count <= 0)
            {
                FlowRecords.Clear();
                _blackboard = null;
                _invalidBlackboard = null;
                _blackboardError = null;
                _invalidFlow = null;
                _flowError = null;
            }

            Result = null;
            _savedResult = null;
            _resultError = null;
            State = QuestNodeState.InProcess;
            _description.RestartReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestRestarted(_description.Id);
            QuestRestartedEvent(_description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c86bd8
        public void Pin()
        {
            IsPinnedByPlayer = true;
            QuestPinned(_description.Id, true);
            MarkSave();
        }

        // PORTED_RVA: 0x5c86c20
        public void Unpin()
        {
            IsPinnedByPlayer = false;
            QuestPinned(_description.Id, false);
            MarkSave();
        }

        // PORTED_RVA: 0x5c86c64
        public void Cancel()
        {
            _description.CancelReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestCanceled(_description.Id);
            QuestCanceledEvent(_description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c86eb8
        public void ForceComplete()
        {
            if (State != QuestNodeState.InProcess)
            {
                return;
            }

            foreach (ITask task in _tasks.Values)
            {
                task.Complete();
            }

            Finish(null);
        }

        // PORTED_RVA: 0x5c87098
        public void Finish(object result)
        {
            if (State != QuestNodeState.InProcess)
            {
                return;
            }

            SetResult(result);
            foreach (ITask task in _tasks.Values)
            {
                task.Fail();
                task.Dispose();
            }

            _blackboard = null;
            FlowRecords.Clear();
            State = QuestNodeState.Completed;
            _description.CompleteReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestCompleted(_description.Id);
            QuestFinishedEvent(_description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c87598
        public void CompleteTask(string taskId)
        {
            if (_tasks.TryGetValue(taskId, out ITask task))
            {
                task.Complete();
            }
        }

        // PORTED_RVA: 0x5c87680
        public bool ExpiringCheck()
        {
            return false;
        }

        // PORTED_RVA: 0x5c87688
        public bool TryFailTask(string taskId)
        {
            if (_tasks.TryGetValue(taskId, out ITask task))
            {
                task.Fail();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5c87778
        public IEnumerable<ITask> GetActiveTasks()
        {
            foreach (ITask task in _tasks.Values)
            {
                if (task.State == TaskState.Paused || task.State == TaskState.InProcess)
                {
                    yield return task;
                }
            }
        }

        // PORTED_RVA: 0x5c8782c
        public IEnumerable<ITask> GetCurrentStepTasks()
        {
            return GetActiveTasks();
        }

        // PORTED_RVA: 0x5c87830
        public void Dispose()
        {
            if (!_attached)
            {
                return;
            }

            _attached = false;
            foreach (ITask task in _tasks.Values)
            {
                task.ChangedEvent -= OnTaskChanged;
                task.StartEvent -= OnTaskStarted;
                task.FinishEvent -= OnTaskFinished;
                ((ICountableTask)task).CounterChanged -= OnTaskCounterChanged;
                task.Dispose();
            }
        }

        // PORTED_RVA: 0x5c8519c
        private void ReadResult(IDictionary<string, object> initNode)
        {
            if (!initNode.ContainsKey(ResultKey))
            {
                return;
            }

            _savedResult = initNode[ResultKey];
            if (!(_savedResult is IDictionary<string, object> dict))
            {
                try
                {
                    throw new InvalidOperationException("Saved quest result must be a dictionary");
                }
                catch (InvalidOperationException ex)
                {
                    _resultError = ex.Message;
                    return;
                }
            }

            Result = ProducerBlackboardSnapshot.RestoreValue(dict);
        }

        // PORTED_RVA: 0x5c87534
        private void SetResult(object result)
        {
            object saved = result == null ? null : ProducerBlackboardSnapshot.CaptureValue(result);
            Result = result;
            _savedResult = saved;
            _resultError = null;
        }

        // PORTED_RVA: 0x5c858d0
        public void PrepareForSave()
        {
            if (Environment.CurrentManagedThreadId != _ownerThreadId)
            {
                throw new InvalidOperationException($"Quest '{Id}' must be prepared for saving on its owning thread");
            }

            _preparedChanges = Volatile.Read(ref _changes);
            Dictionary<string, object> saveState = new Dictionary<string, object>();
            saveState["state"] = (int)State;
            if (IsPinnedByPlayer)
            {
                saveState["pinned"] = true;
            }

            saveState["tasks"] = CaptureTasks();
            saveState["start_ts"] = StartTs;

            if (_blackboard != null)
            {
                saveState[BlackboardKey] = ProducerCheckpointStore.CloneValue(_blackboard);
            }
            else if (_blackboardError != null)
            {
                saveState[BlackboardKey] = ProducerCheckpointStore.CloneValue(_invalidBlackboard);
            }

            if (_savedResult != null || _resultError != null)
            {
                saveState[ResultKey] = ProducerCheckpointStore.CloneValue(_savedResult);
            }

            if (_flowError != null)
            {
                saveState[FlowKey] = ProducerCheckpointStore.CloneValue(_invalidFlow);
            }
            else if (!FlowRecords.IsEmpty)
            {
                saveState[FlowKey] = FlowRecords.Capture();
            }

            Volatile.Write(ref _saveState, saveState);
        }

        // PORTED_RVA: 0x5c8834c
        public void Serialize(ISerializeWriter writer)
        {
            IDictionary<string, object> saveState = Volatile.Read(ref _saveState);
            int changes = Volatile.Read(ref _changes);
            int preparedChanges = Volatile.Read(ref _preparedChanges);
            if (changes != preparedChanges)
            {
                throw new InvalidOperationException($"Quest '{Id}' changed after its save snapshot");
            }

            ProducerCheckpointStore.WriteRaw(writer, saveState);
        }

        // PORTED_RVA: 0x5c87cb4
        private IDictionary<string, object> CaptureTasks()
        {
            Dictionary<string, object> captured = new Dictionary<string, object>();
            foreach (KeyValuePair<string, ITask> pair in _tasks)
            {
                string key = pair.Key;
                ITask task = pair.Value;
                ProducerQuestTask producerTask = task as ProducerQuestTask;
                bool rewarded = producerTask != null && producerTask.Rewarded;
                int branchCount = producerTask != null && producerTask.PassedProgressBranches != null
                    ? producerTask.PassedProgressBranches.Count
                    : 0;

                if ((uint)task.State <= 1 && ((ICountableTask)task).TaskCounter <= 0 && !rewarded && branchCount <= 0)
                {
                    continue;
                }

                Dictionary<string, object> entry = new Dictionary<string, object>();
                entry["state"] = (int)task.State;
                entry["task_counter"] = ((ICountableTask)task).TaskCounter;
                if (rewarded)
                {
                    entry["rewarded"] = true;
                }

                if (branchCount > 0)
                {
                    entry[PassedProgressBranchesKey] = new List<string>(producerTask.PassedProgressBranches);
                }

                captured[key] = entry;
            }

            return captured;
        }

        // PORTED_RVA: 0x5c88414
        private void OnTaskChanged(string taskId)
        {
            ITask task = _tasks[taskId];
            if (task.CheckCompleteness())
            {
                task.Complete();
            }

            TaskChangedEvent(_description.Id, taskId);
            MarkSave();

            TaskState state = task.State;
            if (_lastTaskStates.TryGetValue(taskId, out TaskState lastState) && lastState == state)
            {
                return;
            }

            _lastTaskStates[taskId] = state;
            TaskStateChangedEvent(_description.Id, taskId);
        }

        // PORTED_RVA: 0x5c88678
        private void OnTaskStarted(string taskId)
        {
            TaskStartedEvent(_description.Id, taskId);
        }

        // PORTED_RVA: 0x5c886ac
        private void OnTaskFinished(string taskId)
        {
            _analyticsManager.QuestTaskCompleted(_description.Id, taskId);
            TaskFinishedEvent(_description.Id, taskId);
        }

        // PORTED_RVA: 0x5c88798
        private void OnTaskCounterChanged(string taskId, int _)
        {
            TaskProgressChanged(_description.Id, taskId);
        }

        // PORTED_RVA: 0x5c840bc
        internal void MarkSave()
        {
            Volatile.Write(ref _changes, _changes + 1);
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
