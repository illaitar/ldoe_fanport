// PORTED_CLASS: Assets.Core.Models.Producers.ProducerQuestTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.SerializableModels;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public sealed class ProducerQuestTask : ITask, IModel, ISerializableObject, ICountableTask, IProducerObjective
    {
        private readonly ObjectiveTaskDescription _objective;
        private readonly int _target;
        private readonly IDictionary<string, object> _continueRequirement;
        private readonly IEntityContext _entityContext;
        private readonly HashSet<string> _passedProgressBranches;
        private IRequirementObserver _continueObserver;
        private bool _attached;

        public event Action<string> ChangedEvent = delegate { };
        public event Action<string> StartEvent = delegate { };
        public event Action<string> FinishEvent = delegate { };
        public event Action<TaskState> StateChangedEvent = delegate { };
        public event Action<string, int> CounterChanged = delegate { };

        // PORTED_RVA: 0x5c8a224
        public string Id { get; }

        // PORTED_RVA: 0x5c8a22c
        // PORTED_RVA: 0x5c8a234
        public TaskState State { get; private set; }

        // PORTED_RVA: 0x5c8a23c
        // PORTED_RVA: 0x5c8a244
        public int TaskCounter { get; private set; }

        // PORTED_RVA: 0x5c8a24c
        // PORTED_RVA: 0x5c8a254
        public bool Rewarded { get; private set; }

        // PORTED_RVA: 0x5c8a25c
        public IReadOnlyCollection<string> PassedProgressBranches => _passedProgressBranches;

        // PORTED_RVA: 0x5c8a264
        public string Location => _objective.Locations.Count == 1 ? _objective.Locations[0] : null;

        // PORTED_RVA: 0x5c8a2e8
        public bool ForceIncrement => false;

        // PORTED_RVA: 0x5c8a2f0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c8a2f8
        public bool IsCompleted => State == TaskState.Completed;

        // PORTED_RVA: 0x5c8a308
        public bool IsFailed => State == TaskState.Failed;

        // PORTED_RVA: 0x5c8a318
        public bool IsActive => State == TaskState.InProcess;

        // PORTED_RVA: 0x5c8a328
        public bool IsStarted => State == TaskState.Paused || State == TaskState.InProcess;

        // PORTED_RVA: 0x5c8a33c
        public ITaskViewDescription Description { get; }

        // PORTED_RVA: 0x5c8a344
        public ITaskTipDescription Arrow => _attached ? _objective.Arrow : null;

        // PORTED_RVA: 0x5c85410
        public ProducerQuestTask(
            ProducerQuestTaskDescription description,
            IEntityContext entityContext,
            TaskState state,
            int taskCounter,
            bool rewarded,
            IEnumerable<string> passedProgressBranches = null)
        {
            Id = description.Objective.Objective;
            _objective = description.Objective;
            _target = description.Target;
            _continueRequirement = description.ContinueRequirement;
            _entityContext = entityContext;
            State = state;
            TaskCounter = taskCounter;
            Rewarded = rewarded;
            _passedProgressBranches = passedProgressBranches != null
                ? new HashSet<string>(passedProgressBranches)
                : new HashSet<string>();
            Description = description.WithTip(new ProducerArrowsTipDescription(this));
        }

        // PORTED_RVA: 0x5c8a400
        public void Init()
        {
            if (IsStarted)
            {
                Attach();
            }
        }

        // PORTED_RVA: 0x5c8a7cc
        public void Start()
        {
            Activate();
        }

        // PORTED_RVA: 0x5c8a7d0
        public void Activate()
        {
            if ((uint)State > 1)
            {
                return;
            }

            Attach();
            StartEvent(Id);
            ChangedEvent(Id);
        }

        // PORTED_RVA: 0x5c8a854
        public void Progress(int amount)
        {
            if (amount > 0)
            {
                AddToCounter(amount, false);
            }
        }

        // PORTED_RVA: 0x5c8a94c
        public void IncrementTaskCounter(int incrementAmount, bool forceIncrement = false)
        {
            if (_objective.HasProgress)
            {
                return;
            }

            AddToCounter(incrementAmount, forceIncrement);
        }

        // PORTED_RVA: 0x5c8a868
        private void AddToCounter(int incrementAmount, bool forceIncrement)
        {
            if (State == TaskState.InProcess || forceIncrement)
            {
                int next = Math.Min(TaskCounter + incrementAmount, _target);
                if (next != TaskCounter)
                {
                    TaskCounter = next;
                    CounterChanged(Id, next);
                    ChangedEvent(Id);
                }
            }
        }

        // PORTED_RVA: 0x5c8a9e0
        public void Complete()
        {
            if (State == TaskState.Completed)
            {
                return;
            }

            Detach();
            SetState(TaskState.Completed);
            if (!Rewarded)
            {
                Rewarded = true;
                foreach (IReward reward in _objective.Rewards)
                {
                    reward.Award(_entityContext.Player, _entityContext.Arguments);
                }
            }

            FinishEvent(Id);
            ChangedEvent(Id);
        }

        // PORTED_RVA: 0x5c8b074
        public void Reset()
        {
            Detach();
            TaskCounter = 0;
            _passedProgressBranches.Clear();
            SetState(TaskState.Ready);
            ChangedEvent(Id);
        }

        // PORTED_RVA: 0x5c8b0f8
        public void ResetProgress()
        {
            if (TaskCounter == 0 && _passedProgressBranches.Count == 0)
            {
                return;
            }

            _passedProgressBranches.Clear();
            int prevCounter = TaskCounter;
            TaskCounter = 0;
            if (prevCounter != 0)
            {
                CounterChanged(Id, 0);
            }

            ChangedEvent(Id);
        }

        // PORTED_RVA: 0x5c8b1c0
        public bool HasPassedProgressBranch(string port)
        {
            return _passedProgressBranches.Contains(port);
        }

        // PORTED_RVA: 0x5c8b218
        public void PassProgressBranch(string port)
        {
            if (_passedProgressBranches.Add(port))
            {
                ChangedEvent(Id);
            }
        }

        // PORTED_RVA: 0x5c86bd0
        public void Restart()
        {
            Rewarded = false;
            Reset();
        }

        // PORTED_RVA: 0x5c8b29c
        public void Fail()
        {
            if (IsStarted)
            {
                Detach();
                SetState(TaskState.Failed);
            }
        }

        // PORTED_RVA: 0x5c8b2cc
        public void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x5c8b2d0
        public bool CheckLocation()
        {
            if (!_objective.HasLocation)
            {
                return true;
            }

            GlobalMapMovement gmm = _entityContext.Player.Get<GlobalMapMovement>("global_map");
            if (gmm.GlobalMapLocationDescription == null)
            {
                return false;
            }

            return _objective.Locations.Contains(gmm.GlobalMapLocationDescription.Id);
        }

        // PORTED_RVA: 0x5c8b414
        public bool CheckCompleteness()
        {
            return State == TaskState.InProcess && TaskCounter >= _target;
        }

        // PORTED_RVA: 0x5c8b43c
        public void Serialize(ISerializeWriter writer)
        {
        }

        // PORTED_RVA: 0x5c8a418
        private void Attach()
        {
            if (_attached)
            {
                return;
            }

            _attached = true;
            if (_continueRequirement != null)
            {
                IRequirement req = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(_continueRequirement);
                _continueObserver = FactoryManager.Factory.Build<IRequirementObserver>(req.Type, new object[] { _entityContext.Player, req });
                _continueObserver.Attach();
                _continueObserver.Changed += OnContinueChanged;
            }

            UpdateProcess();
        }

        // PORTED_RVA: 0x5c8ae90
        private void Detach()
        {
            if (!_attached)
            {
                return;
            }

            _attached = false;
            if (_continueObserver != null)
            {
                _continueObserver.Changed -= OnContinueChanged;
                _continueObserver.Detach();
                _continueObserver = null;
            }
        }

        // PORTED_RVA: 0x5c8b528
        private void OnContinueChanged(IRequirementObserver observer)
        {
            UpdateProcess();
        }

        // PORTED_RVA: 0x5c8b440
        private void UpdateProcess()
        {
            TaskState next = CheckLocation() && (_continueObserver == null || _continueObserver.Check())
                ? TaskState.InProcess
                : TaskState.Paused;
            SetState(next);
        }

        // PORTED_RVA: 0x5c8b018
        private void SetState(TaskState state)
        {
            if (State != state)
            {
                State = state;
                StateChangedEvent(state);
                ChangedEvent(Id);
            }
        }

        // PORTED_RVA: 0x5c8a830
        private void CallChanged()
        {
            ChangedEvent(Id);
        }
    }
}
