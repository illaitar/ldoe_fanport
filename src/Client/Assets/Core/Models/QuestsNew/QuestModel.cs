// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.SerializableModels;
using Extensions;
using LdoeClient.Utils;

namespace Assets.Core.Models.QuestsNew
{
    public class QuestModel : IQuest, IModel, ISerializableObject
    {
        protected readonly INode _behaviour;
        private readonly IDictionary<string, ITask> _tasks;
        private readonly Dictionary<string, TaskState> _lastTaskStates = new Dictionary<string, TaskState>();
        private readonly IEntityContext _entityContext;
        private readonly IAnalyticsManager _analyticsManager;

        // PORTED_RVA: 0x5c5246c
        // PORTED_RVA: 0x5c5251c
        public event Action<string, bool> QuestPinned = delegate { };

        // PORTED_RVA: 0x5c525cc
        // PORTED_RVA: 0x5c5267c
        public event Action<string> QuestStartedEvent = delegate { };

        // PORTED_RVA: 0x5c5272c
        // PORTED_RVA: 0x5c527dc
        public event Action<string> QuestFinishedEvent = delegate { };

        // PORTED_RVA: 0x5c5288c
        // PORTED_RVA: 0x5c5293c
        public event Action<string> QuestRestartedEvent = delegate { };

        // PORTED_RVA: 0x5c529ec
        // PORTED_RVA: 0x5c52a9c
        public event Action<string> QuestCanceledEvent = delegate { };

        // PORTED_RVA: 0x5c52b4c
        // PORTED_RVA: 0x5c52bfc
        public event Action<string, string> TaskStartedEvent = delegate { };

        // PORTED_RVA: 0x5c52cac
        // PORTED_RVA: 0x5c52d5c
        public event Action<string, string> TaskFinishedEvent = delegate { };

        // PORTED_RVA: 0x5c52e0c
        // PORTED_RVA: 0x5c52ebc
        public event Action<string, string> TaskChangedEvent = delegate { };

        // PORTED_RVA: 0x5c52f6c
        // PORTED_RVA: 0x5c5301c
        public event Action<string, string> TaskStateChangedEvent = delegate { };

        // PORTED_RVA: 0x5c530cc
        // PORTED_RVA: 0x5c5317c
        public event Action<string, string> TaskProgressChanged = delegate { };

        // PORTED_RVA: 0x5c5322c
        public string Id => Description.Id;

        // PORTED_RVA: 0x5c53244
        public long StartTs { get; }

        // PORTED_RVA: 0x5c5324c
        public bool IsCompleted => State == QuestNodeState.Completed;

        // PORTED_RVA: 0x5c5325c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c53264
        // PORTED_RVA: 0x5c5326c
        public QuestNodeState State { get; private set; }

        // PORTED_RVA: 0x5c53274
        public QuestDescription Description { get; }

        // PORTED_RVA: 0x5c5327c
        IQuestViewDescription IQuest.Description => Description;

        // PORTED_RVA: 0x5c53284
        // PORTED_RVA: 0x5c5328c
        public bool IsPinnedByPlayer { get; private set; }

        // PORTED_RVA: 0x5c53294
        public IDictionary<string, ITask> Tasks => _tasks;

        // PORTED_RVA: 0x5c4de8c
        public QuestModel(QuestDescription description, IEntityContext entityContext, IDictionary<string, object> initNode, QuestNodeState state, IAnalyticsManager analyticsManager)
        {
            Description = description;
            _entityContext = entityContext;
            _analyticsManager = analyticsManager;
            StartTs = initNode.GetLong("start_ts", (long)entityContext.TsNow.Now);
            IsPinnedByPlayer = initNode.GetBool("pinned", false);
            State = state;
            _tasks = CreateTasks(Description, initNode, entityContext);
            _behaviour = CreateBehaviour(Description, _tasks, initNode);
        }

        // PORTED_RVA: 0x5c53810
        public void Init()
        {
            if (State != QuestNodeState.Completed)
            {
                Description.InitReward.Award(_entityContext.Player, _entityContext.Arguments);
            }

            InitTasks(_tasks.Values);
            if (State == QuestNodeState.InProcess && !GetActiveTasks().Any())
            {
                ActivateFirstNotCompletedTask();
            }
            ProcessTasksCompletedInIdle();
        }

        // PORTED_RVA: 0x5c532a4
        private Dictionary<string, ITask> CreateTasks(QuestDescription description, IDictionary<string, object> initNode, IEntityContext entityContext)
        {
            Dictionary<string, ITask> result = new Dictionary<string, ITask>();
            IDictionary<string, object> tasksNode = initNode.TryGetNode("tasks");
            foreach (KeyValuePair<string, ITaskDescription> pair in description.Tasks)
            {
                string taskId = pair.Key;
                ITaskDescription taskDescription = pair.Value;
                IDictionary<string, object> taskNode = tasksNode.TryGetNode(taskId);
                TaskState taskState = (TaskState)taskNode.GetInt("state", 0);
                int taskCounter = taskNode.GetInt("task_counter", 0);
                string location = taskNode.GetString("location", string.Empty);
                result[taskId] = new TaskModel(taskId, taskDescription, entityContext, taskState, taskCounter, location, () => State == QuestNodeState.InProcess);
            }
            return result;
        }

        // PORTED_RVA: 0x5c53780
        private INode CreateBehaviour(QuestDescription description, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
        {
            string nodeType = description.TasksOrder.GetString("type", string.Empty);
            if (nodeType == "single")
            {
                return new SingleNode(description.TasksOrder, tasks, initNode);
            }
            if (nodeType == "linear")
            {
                return new LinearNode(description.TasksOrder, tasks, initNode);
            }
            if (nodeType == "parallel")
            {
                return new ParallelNode(description.TasksOrder, tasks, initNode);
            }
            return null;
        }

        // PORTED_RVA: 0x5c53a84
        private void InitTasks(IEnumerable<ITask> tasks)
        {
            foreach (ITask task in tasks)
            {
                task.Init();
                _lastTaskStates[task.Id] = task.State;
                task.ChangedEvent += OnTaskChanged;
                task.StartEvent += OnTaskStarted;
                task.FinishEvent += OnTaskFinished;
                task.CounterChanged += OnTaskCounterChanged;
            }
        }

        // PORTED_RVA: 0x5c5329c
        private void SetQuestState(QuestNodeState state)
        {
            State = state;
        }

        // PORTED_RVA: 0x5c547d0
        public void Start()
        {
            _behaviour.TryStart();
            SetQuestState(QuestNodeState.InProcess);
            Description.ActivateReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestActivated(Description.Id);
            QuestStartedEvent(Description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c54b68
        public void Restart(ICollection<string> resetTaskIds = null)
        {
            ICollection<ITask> tasks = _tasks.Values;
            DisposeTasks(tasks);
            if (resetTaskIds != null && resetTaskIds.Count > 0)
            {
                foreach (string taskId in resetTaskIds)
                {
                    _behaviour.Reset(taskId);
                }
            }
            else
            {
                _behaviour.Reset();
            }

            InitTasks(tasks);
            _behaviour.TryStart();
            SetQuestState(QuestNodeState.InProcess);
            Description.RestartReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestRestarted(Description.Id);
            QuestRestartedEvent(Description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c55848
        public void Pin()
        {
            IsPinnedByPlayer = true;
            CallQuestPinned(true);
            MarkSave();
        }

        // PORTED_RVA: 0x5c5589c
        public void Unpin()
        {
            IsPinnedByPlayer = false;
            CallQuestPinned(false);
            MarkSave();
        }

        // PORTED_RVA: 0x5c55864
        private void CallQuestPinned(bool value)
        {
            QuestPinned(Description.Id, value);
        }

        // PORTED_RVA: 0x5c558b4
        public void Cancel()
        {
            Description.CancelReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestCanceled(Description.Id);
            QuestCanceledEvent(Description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c55b04
        public bool ExpiringCheck()
        {
            if (!Description.IsExpiring || State == QuestNodeState.Completed)
            {
                return false;
            }
            double now = _entityContext.TsNow.Now;
            double expireTs = Description.ExpireTsAmount.Generate(_entityContext.Player, _entityContext.Arguments);
            return now >= expireTs;
        }

        // PORTED_RVA: 0x5c55db4
        public bool TryFailTask(string taskId)
        {
            if (_tasks.TryGetValue(taskId, out ITask task))
            {
                task.Fail();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5c542b0
        private void ActivateFirstNotCompletedTask()
        {
            if (!_behaviour.TryStart())
            {
                FinishQuest();
            }
        }

        // PORTED_RVA: 0x5c5436c
        private void ProcessTasksCompletedInIdle()
        {
            foreach (ITask task in _tasks.Values)
            {
                if (task.State != TaskState.Completed && task.CheckCompleteness())
                {
                    ProcessChangedTask(task.Id);
                }
            }
        }

        // PORTED_RVA: 0x5c561d4
        private void ProcessChangedTask(string taskId)
        {
            if (_tasks[taskId].CheckCompleteness())
            {
                CompleteTask(taskId);
            }
            else if (_tasks[taskId].State == TaskState.Failed)
            {
                _behaviour.TryFail(taskId);
            }

            TaskChangedEvent(Description.Id, taskId);
            MarkSave();
        }

        // PORTED_RVA: 0x5c564c4
        public void ForceComplete()
        {
            if (State != QuestNodeState.InProcess)
            {
                return;
            }

            bool isQuestFinished = false;
            while (!isQuestFinished && GetActiveTasks().Any())
            {
                foreach (ITask task in GetActiveTasks())
                {
                    TryCompleteTask(task.Id, out isQuestFinished);
                    if (isQuestFinished)
                    {
                        break;
                    }
                }
            }

            if (isQuestFinished)
            {
                FinishQuest();
            }
        }

        // PORTED_RVA: 0x5c56488
        public void CompleteTask(string taskId)
        {
            TryCompleteTask(taskId, out bool isQuestFinished);
            if (isQuestFinished)
            {
                FinishQuest();
            }
        }

        // PORTED_RVA: 0x5c56880
        private void TryCompleteTask(string taskId, out bool isQuestFinished)
        {
            isQuestFinished = false;
            List<INode> pathNodes = new List<INode>();
            if (_behaviour.TryComplete(taskId, pathNodes))
            {
                INode nextNode = pathNodes.FirstOrDefault(node => node.State == QuestNodeState.Ready || node.State == QuestNodeState.InProcess);
                if (nextNode != null && nextNode.TryStart())
                {
                    return;
                }
            }
            isQuestFinished = true;
        }

        // PORTED_RVA: 0x5c56ac4
        private void OnTaskChanged(string taskId)
        {
            TaskState previousState = _lastTaskStates[taskId];
            ProcessChangedTask(taskId);
            TaskState currentState = _tasks[taskId].State;
            if (previousState != currentState)
            {
                _lastTaskStates[taskId] = currentState;
                TaskStateChangedEvent(Description.Id, taskId);
            }
        }

        // PORTED_RVA: 0x5c56c90
        private void OnTaskStarted(string taskId)
        {
            TaskStartedEvent(Description.Id, taskId);
        }

        // PORTED_RVA: 0x5c56cc4
        private void OnTaskFinished(string taskId)
        {
            _analyticsManager.QuestTaskCompleted(Description.Id, taskId);
            TaskFinishedEvent(Description.Id, taskId);
        }

        // PORTED_RVA: 0x5c56db0
        private void OnTaskCounterChanged(string taskId, int _)
        {
            TaskProgressChanged(Description.Id, taskId);
        }

        // PORTED_RVA: 0x5c54130
        public IEnumerable<ITask> GetActiveTasks()
        {
            return _tasks.Values.Where(taskModel => taskModel.State == TaskState.Paused || taskModel.State == TaskState.InProcess);
        }

        // PORTED_RVA: 0x5c56de4
        public IEnumerable<ITask> GetCurrentStepTasks()
        {
            return CollectCurrentStepTasks(_behaviour);
        }

        // PORTED_RVA: 0x5c56dec
        private IEnumerable<ITask> CollectCurrentStepTasks(INode node)
        {
            if (node == null)
            {
                yield break;
            }

            if (node is SingleNode singleNode)
            {
                yield return _tasks[singleNode.TaskId];
                yield break;
            }

            if (node is ParallelNode)
            {
                foreach (INode child in node.Children)
                {
                    foreach (ITask task in CollectCurrentStepTasks(child))
                    {
                        yield return task;
                    }
                }
                yield break;
            }

            if (node is LinearNode)
            {
                INode currentChild = GetCurrentChildNode(node);
                if (currentChild == null)
                {
                    yield break;
                }
                foreach (ITask task in CollectCurrentStepTasks(currentChild))
                {
                    yield return task;
                }
            }
        }

        // PORTED_RVA: 0x5c56e7c
        private INode GetCurrentChildNode(INode node)
        {
            foreach (INode child in node.Children)
            {
                if (!IsNodeFinished(child))
                {
                    return child;
                }
            }
            return node.Children.LastOrDefault();
        }

        // PORTED_RVA: 0x5c57250
        private bool IsNodeFinished(INode node)
        {
            if (node is SingleNode singleNode)
            {
                TaskState state = _tasks[singleNode.TaskId].State;
                return state == TaskState.Completed || state == TaskState.Failed;
            }

            foreach (INode child in node.Children)
            {
                if (!IsNodeFinished(child))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5c55ef8
        private void FinishQuest()
        {
            DisposeTasks(_tasks.Values);
            SetQuestState(QuestNodeState.Completed);
            Description.CompleteReward.Award(_entityContext.Player, _entityContext.Arguments);
            _analyticsManager.QuestCompleted(Description.Id);
            QuestFinishedEvent(Description.Id);
            MarkSave();
        }

        // PORTED_RVA: 0x5c54aa0
        private static void MarkSave()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c57698
        public void Dispose()
        {
            DisposeTasks(_tasks.Values);
        }

        // PORTED_RVA: 0x5c55294
        private void DisposeTasks(IEnumerable<ITask> tasks)
        {
            foreach (ITask task in tasks)
            {
                task.ChangedEvent -= OnTaskChanged;
                task.StartEvent -= OnTaskStarted;
                task.FinishEvent -= OnTaskFinished;
                task.CounterChanged -= OnTaskCounterChanged;
                task.Dispose();
            }
        }

        // PORTED_RVA: 0x5c57748
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("state", (int)State);
            writer.NextValue();
            if (IsPinnedByPlayer)
            {
                writer.WriteKeyValue("pinned", true);
                writer.NextValue();
            }
            SerializeTasks(writer);
            writer.NextValue();
            writer.WriteKeyValue("start_ts", StartTs);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c57af4
        private void SerializeTasks(ISerializeWriter writer)
        {
            writer.WriteKey("tasks");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, ITask> pair in _tasks)
            {
                string taskId = pair.Key;
                ITask task = pair.Value;
                TaskState state = task.State;
                if (state != TaskState.Paused && state != TaskState.InProcess && state != TaskState.Completed && state != TaskState.Failed && task.TaskCounter <= 0)
                {
                    continue;
                }

                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKey(taskId);
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("state", (int)task.State);
                writer.NextValue();
                writer.WriteKeyValue("task_counter", task.TaskCounter);
                if (task.State != TaskState.Completed && !string.IsNullOrEmpty(task.Location))
                {
                    writer.NextValue();
                    writer.WriteKeyValue("location", task.Location);
                }
                writer.WriteDictionaryEnd();
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
