// PORTED_CLASS: Assets.Core.Models.QuestsNew.TaskModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew.GameEventHandlers;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.QuestsNew
{
    public class TaskModel : ITask, IModel, ISerializableObject, ICountableTask
    {
        private readonly IEntityContext _entityContext;
        private readonly Func<bool> _isQuestInProcess;
        private readonly Dictionary<IGameEventHandlerDescription, int> _pendingEventCredits = new Dictionary<IGameEventHandlerDescription, int>();
        private IRequirementObserver _continueRequirementObserver;
        private IRequirementObserver _completeRequirementObserver;
        private EventSubscription _eventSubscription;
        private bool _attached;

        // PORTED_RVA: 0x5c5fa44
        // PORTED_RVA: 0x5c5faf4
        public event Action<string> ChangedEvent = delegate { };

        // PORTED_RVA: 0x5c5fba4
        // PORTED_RVA: 0x5c5fc54
        public event Action<string> StartEvent = delegate { };

        // PORTED_RVA: 0x5c5fd04
        // PORTED_RVA: 0x5c5fdb4
        public event Action<string> FinishEvent = delegate { };

        // PORTED_RVA: 0x5c5fe64
        // PORTED_RVA: 0x5c5ff14
        public event Action<TaskState> StateChangedEvent = delegate { };

        // PORTED_RVA: 0x5c5ffc4
        // PORTED_RVA: 0x5c60074
        public event Action<string, int> CounterChanged = delegate { };

        // PORTED_RVA: 0x5c60124
        public string Id { get; }

        // PORTED_RVA: 0x5c6012c
        // PORTED_RVA: 0x5c60134
        public TaskState State { get; private set; }

        // PORTED_RVA: 0x5c6013c
        // PORTED_RVA: 0x5c60144
        public int TaskCounter { get; private set; }

        // PORTED_RVA: 0x5c6014c
        // PORTED_RVA: 0x5c60154
        public string Location { get; private set; }

        // PORTED_RVA: 0x5c6015c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c60164
        public ITaskDescription Description { get; }

        // PORTED_RVA: 0x5c6016c
        ITaskViewDescription ITask.Description => Description;

        // PORTED_RVA: 0x5c60174
        public bool ForceIncrement => Description.ForceIncrement;

        // PORTED_RVA: 0x5c60218
        public TaskModel(string id, ITaskDescription description, IEntityContext entityContext, TaskState state, int taskCounter, string location, Func<bool> isQuestInProcess)
        {
            Id = id;
            Description = description;
            _entityContext = entityContext;
            _isQuestInProcess = isQuestInProcess;
            Location = location;
            State = state;
            TaskCounter = taskCounter;
        }

        // PORTED_RVA: 0x5c6065c
        public void Init()
        {
            if (State == TaskState.Paused || State == TaskState.InProcess)
            {
                SetStarted();
            }
            if (State != TaskState.Failed)
            {
                Attach();
            }
        }

        // PORTED_RVA: 0x5c60764
        private void Attach()
        {
            if (_attached)
            {
                return;
            }
            _attached = true;
            _eventSubscription = _entityContext.ModelView.GameEventsManager.Subscribe(Description.EventsHandlers, TryExecuteEventHandler);
            _completeRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                Description.CompleteRequirement.Type,
                _entityContext.Player,
                Description.CompleteRequirement);
            _completeRequirementObserver.Attach();
            _completeRequirementObserver.Changed += OnCompleteRequirementChanged;
        }

        // PORTED_RVA: 0x5c60d28
        private void Detach()
        {
            if (!_attached)
            {
                return;
            }
            _attached = false;
            _eventSubscription?.Dispose();
            _eventSubscription = null;
            if (_completeRequirementObserver != null)
            {
                _completeRequirementObserver.Detach();
                _completeRequirementObserver.Changed -= OnCompleteRequirementChanged;
            }
        }

        // PORTED_RVA: 0x5c60ec0
        private void TryExecuteEventHandler(IGameEventHandlerDescription handlerDescription, EventInvokeInfo eventInvokeInfo)
        {
            if (State == TaskState.Empty || State == TaskState.Ready)
            {
                TryAddPendingEventCredit(handlerDescription, eventInvokeInfo);
                return;
            }

            if (State != TaskState.InProcess)
            {
                return;
            }

            IGameEventData typedData = eventInvokeInfo.GetTypedData<IGameEventData>();
            if (typedData != null && !handlerDescription.CheckParameters(typedData))
            {
                return;
            }

            handlerDescription.Execute(this, _entityContext.Player, _entityContext.Arguments);
            CallChanged();
        }

        // PORTED_RVA: 0x5c61158
        private void TryAddPendingEventCredit(IGameEventHandlerDescription handlerDescription, EventInvokeInfo eventInvokeInfo)
        {
            if (!handlerDescription.CheckPreviousEventOnStart || !_isQuestInProcess())
            {
                return;
            }

            IGameEventData typedData = eventInvokeInfo.GetTypedData<IGameEventData>();
            if (typedData != null && !handlerDescription.CheckParameters(typedData))
            {
                return;
            }

            string location = Description.Location.GetLabel(_entityContext.Player, _entityContext.Arguments);
            if (!CheckLocation(location))
            {
                return;
            }

            if (!Description.ContinueRequirement.Check(_entityContext.Player, _entityContext.Arguments))
            {
                return;
            }

            _pendingEventCredits.TryGetValue(handlerDescription, out int credits);
            _pendingEventCredits[handlerDescription] = credits + 1;
        }

        // PORTED_RVA: 0x5c6180c
        private void ApplyPendingEventCredits()
        {
            if (State != TaskState.InProcess || _pendingEventCredits.Count == 0)
            {
                return;
            }

            using (_pendingEventCredits.ToListFromPool(out List<KeyValuePair<IGameEventHandlerDescription, int>> creditsList))
            {
                _pendingEventCredits.Clear();
                foreach (KeyValuePair<IGameEventHandlerDescription, int> pair in creditsList)
                {
                    IGameEventHandlerDescription handler = pair.Key;
                    int count = pair.Value;
                    for (int i = 0; i < count; i++)
                    {
                        handler.Execute(this, _entityContext.Player, _entityContext.Arguments);
                    }
                }
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5c61c68
        private void TryExecutePreviousEventHandlers()
        {
            foreach (IGameEventHandlerDescription handler in Description.EventsHandlers.Values)
            {
                if (!handler.CheckPreviousEventOnStart)
                {
                    continue;
                }

                if (handler.TryExecuteByCurrentState(this, _entityContext.Player, _entityContext.Arguments))
                {
                    _pendingEventCredits.Remove(handler);
                    CallChanged();
                }
            }
            ApplyPendingEventCredits();
        }

        // PORTED_RVA: 0x5c616c4
        private void CallChanged()
        {
            ChangedEvent(Id);
        }

        // PORTED_RVA: 0x5c6208c
        public void Start()
        {
            Location = Description.Location.GetLabel(_entityContext.Player, _entityContext.Arguments);
            SetStarted();
            TryExecutePreviousEventHandlers();
            StartEvent(Id);
            CallChanged();
        }

        // PORTED_RVA: 0x5c6069c
        private void SetStarted()
        {
            InitContinueRequirementObserver(Description, _entityContext.Player);
            UpdateTaskProcess();
            Attach();
        }

        // PORTED_RVA: 0x5c627a0
        public void IncrementTaskCounter(int incrementAmount, bool forceIncrement = false)
        {
            if (State != TaskState.InProcess && !forceIncrement)
            {
                return;
            }
            TaskCounter += incrementAmount;
            CounterChanged(Id, TaskCounter);
        }

        // PORTED_RVA: 0x5c627e8
        public void Fail()
        {
            if (State != TaskState.Paused && State != TaskState.InProcess)
            {
                return;
            }
            SetTaskState(TaskState.Failed);
        }

        // PORTED_RVA: 0x5c62860
        private void BeginTaskProcess()
        {
            SetTaskState(TaskState.InProcess);
            Description.ContinueReward.Award(_entityContext.Player, _entityContext.Arguments);
        }

        // PORTED_RVA: 0x5c62a7c
        private void PauseTaskProcess()
        {
            SetTaskState(TaskState.Paused);
        }

        // PORTED_RVA: 0x5c62a84
        private void EndTaskProcess()
        {
            SetTaskState(TaskState.Completed);
        }

        // PORTED_RVA: 0x5c62804
        private void SetTaskState(TaskState state)
        {
            if (State == state)
            {
                return;
            }
            State = state;
            StateChangedEvent(state);
            CallChanged();
        }

        // PORTED_RVA: 0x5c622ec
        private void InitContinueRequirementObserver(ITaskDescription description, IEntity player)
        {
            if (_continueRequirementObserver != null)
            {
                DisposeContinueRequirementObserver();
            }

            _continueRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                description.ContinueRequirement.Type,
                player,
                description.ContinueRequirement);
            _continueRequirementObserver.Attach();
            _continueRequirementObserver.Changed += OnContinueRequirementChanged;
        }

        // PORTED_RVA: 0x5c62a8c
        private void DisposeContinueRequirementObserver()
        {
            if (_continueRequirementObserver == null)
            {
                return;
            }
            _continueRequirementObserver.Detach();
            _continueRequirementObserver.Changed -= OnContinueRequirementChanged;
            _continueRequirementObserver = null;
        }

        // PORTED_RVA: 0x5c62c14
        public void Complete()
        {
            DisposeContinueRequirementObserver();
            Detach();
            EndTaskProcess();
            Description.CompleteReward.Award(_entityContext.Player, _entityContext.Arguments);
            FinishEvent(Id);
            CallChanged();
        }

        // PORTED_RVA: 0x5c62e78
        private void OnContinueRequirementChanged(IRequirementObserver observer)
        {
            if (State == TaskState.Failed)
            {
                return;
            }
            UpdateTaskProcess();
            ApplyPendingEventCredits();
        }

        // PORTED_RVA: 0x5c626cc
        private void UpdateTaskProcess()
        {
            if (CheckLocation(Location) && _continueRequirementObserver.Check())
            {
                BeginTaskProcess();
            }
            else
            {
                PauseTaskProcess();
            }
        }

        // PORTED_RVA: 0x5c62ea0
        public bool CheckLocation()
        {
            return CheckLocation(Location);
        }

        // PORTED_RVA: 0x5c616e8
        private bool CheckLocation(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return true;
            }
            GlobalMapMovement globalMap = _entityContext.Player.Get<GlobalMapMovement>("global_map");
            return globalMap.GlobalMapLocationDescription != null && location == globalMap.GlobalMapLocationDescription.Id;
        }

        // PORTED_RVA: 0x5c62ea8
        public bool CheckCompleteness()
        {
            if (State != TaskState.InProcess)
            {
                return false;
            }
            return Description.CompleteRequirement.Check(_entityContext.Player, _entityContext.Arguments);
        }

        // PORTED_RVA: 0x5c630d4
        private void OnCompleteRequirementChanged(IRequirementObserver observer)
        {
            if (State == TaskState.Completed || State == TaskState.Failed)
            {
                return;
            }
            CallChanged();
        }

        // PORTED_RVA: 0x5c6310c
        public void Reset()
        {
            TaskCounter = 0;
            _pendingEventCredits.Clear();
            SetTaskState(TaskState.Ready);
            CallChanged();
        }

        // PORTED_RVA: 0x5c63188
        public void Dispose()
        {
            _pendingEventCredits.Clear();
            DisposeContinueRequirementObserver();
            Detach();
        }

        // PORTED_RVA: 0x5c631e8
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
