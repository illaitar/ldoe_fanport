// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.PauseReasonsTaskViewLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class PauseReasonsTaskViewLogic : QuestTaskViewLogicBase<PauseReasonsQuestTaskViewLogicDescription, IPauseReasonsQuestTaskViewLogicContainer>
    {
        private readonly Arguments.Arguments _args;
        private IQuestTaskViewPauseReasonDescription _currentActiveReason;
        private readonly List<IRequirementObserver> _reasonObservers;

        // PORTED_RVA: 0x5c74064
        public override int InitOrder => int.MaxValue;

        // PORTED_RVA: 0x5c7406c
        public PauseReasonsTaskViewLogic(GameManager manager, ITask task, ITaskViewDescription taskDescription, PauseReasonsQuestTaskViewLogicDescription logicDescription, IPauseReasonsQuestTaskViewLogicContainer container)
            : base(manager, task, taskDescription, logicDescription, container)
        {
            _args = new Arguments.Arguments();
            _args.AddEntity("player", _manager.Player);
            _args.AddEntity("location", _manager.EntityContext.Location);
            _args.AddEntity("character", _manager.Player.Character);

            _reasonObservers = new List<IRequirementObserver>(_logicDescription.PauseReasons.Count);
            foreach (IQuestTaskViewPauseReasonDescription reason in _logicDescription.PauseReasons)
            {
                _reasonObservers.Add(FactoryManager.Factory.Build<IRequirementObserver>(reason.Requirement.Type, _manager.Player, reason.Requirement));
            }
        }

        // PORTED_RVA: 0x5c746a0
        public override void OnInit()
        {
            Attach();
            ProcessTaskState();
        }

        // PORTED_RVA: 0x5c74ab4
        protected override void OnUpdate()
        {
            _currentActiveReason?.UpdateView(_manager, _args, _container);
        }

        // PORTED_RVA: 0x5c74b84
        protected override void OnVisibilityChange(bool isVisible)
        {
            _container.TriggerPauseReasonVisibility(isVisible);
        }

        // PORTED_RVA: 0x5c74c30
        private void OnTaskChanged(string taskId)
        {
            ProcessTaskState();
        }

        // PORTED_RVA: 0x5c749dc
        private void ProcessTaskState()
        {
            TaskState state = _task.State;
            if (state == TaskState.Paused)
            {
                SetAndRedrawPauseReason();
            }
            else if (state == TaskState.InProcess)
            {
                ResetPauseReason();
            }
        }

        // PORTED_RVA: 0x5c74c34
        private void ResetPauseReason()
        {
            ClearReason();
            _container.TriggerPauseReasonVisibility(false);
            SetVisibilityState(Type, false);
        }

        // PORTED_RVA: 0x5c74d18
        private void SetAndRedrawPauseReason()
        {
            IEither<Unit, IQuestTaskViewPauseReasonDescription> activeReason = _logicDescription.GetActiveReason(_manager.EntityContext);
            if (activeReason.IsLeft)
            {
                ClearReason();
                return;
            }

            _currentActiveReason = activeReason.AsRight;
            _currentActiveReason.Activate(_manager, _args, _container);
            _container.SetPauseReasonTerm(_currentActiveReason.Description);
            SetVisibilityState(Type, true);
        }

        // PORTED_RVA: 0x5c746b8
        private void Attach()
        {
            _task.ChangedEvent += OnTaskChanged;
            foreach (IRequirementObserver observer in _reasonObservers)
            {
                observer.Changed += OnPauseReasonsObserverChanged;
                observer.Attach();
            }
        }

        // PORTED_RVA: 0x5c750d8
        private void Detach()
        {
            _task.ChangedEvent -= OnTaskChanged;
            foreach (IRequirementObserver observer in _reasonObservers)
            {
                observer.Changed -= OnPauseReasonsObserverChanged;
                observer.Detach();
            }
        }

        // PORTED_RVA: 0x5c753fc
        private void OnPauseReasonsObserverChanged(IRequirementObserver observer)
        {
            if (_task.State == TaskState.Paused)
            {
                SetAndRedrawPauseReason();
            }
        }

        // PORTED_RVA: 0x5c75020
        private void ClearReason()
        {
            _currentActiveReason = null;
            _container.TriggerTaskTimerPauseReasonVisibility(false);
        }

        // PORTED_RVA: 0x5c754bc
        protected override void OnDispose()
        {
            Detach();
            ClearReason();
        }
    }
}
