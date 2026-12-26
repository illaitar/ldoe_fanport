// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.LocalTimerCompletedRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocalTimers;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class LocalTimerCompletedRequirementObserver : RequirementObserver<LocalTimerCompletedRequirement>
    {
        private readonly LocalTimersStorage _localTimersStorage;

        // PORTED_RVA: 0x47b4a50
        public LocalTimerCompletedRequirementObserver(IEntity entity, LocalTimerCompletedRequirement requirement)
            : base(entity, requirement)
        {
            _localTimersStorage = entity.Context.LocalTimersStorage;
        }

        // PORTED_RVA: 0x47b4b40
        protected override void OnAttach()
        {
            _localTimersStorage.TimerAdded += OnTimerChanged;
            _localTimersStorage.TimerRemoved += OnTimerChanged;
            _localTimersStorage.TimerCompleted += OnTimerChanged;
        }

        // PORTED_RVA: 0x47b4c38
        private void OnTimerChanged(ILocalTimer timer)
        {
            if (_requirement.LocalTimerId == timer.Id)
            {
                UpdateCompletedState();
            }
        }

        // PORTED_RVA: 0x47b4d24
        protected override void OnDetach()
        {
            _localTimersStorage.TimerAdded -= OnTimerChanged;
            _localTimersStorage.TimerRemoved -= OnTimerChanged;
            _localTimersStorage.TimerCompleted -= OnTimerChanged;
        }
    }
}
