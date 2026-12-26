// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DayRequirementObserver
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class DayRequirementObserver : RequirementObserver<DayRequirement>
    {
        private DayNightTimeManager _dayNightTimeManager;

        // PORTED_RVA: 0x478bb4c
        public DayRequirementObserver(IEntity entity, DayRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478bbac
        protected override void OnAttach()
        {
            _dayNightTimeManager = GameManager.Instance.DayNightTimeManager;
            _dayNightTimeManager.OnChangeState += OnChangeState;
        }

        // PORTED_RVA: 0x478bc84
        private void OnChangeState()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478bccc
        protected override void OnDetach()
        {
            if (_dayNightTimeManager != null)
            {
                _dayNightTimeManager.OnChangeState -= OnChangeState;
            }
        }
    }
}
