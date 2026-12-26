// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.NightRequirementObserver
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class NightRequirementObserver : RequirementObserver<NightRequirement>
    {
        private DayNightTimeManager _dayNightTimeManager;

        // PORTED_RVA: 0x47b689c
        public NightRequirementObserver(IEntity entity, NightRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b68fc
        protected override void OnAttach()
        {
            _dayNightTimeManager = GameManager.Instance.DayNightTimeManager;
            _dayNightTimeManager.OnChangeState += OnChangeState;
        }

        // PORTED_RVA: 0x47b69d4
        private void OnChangeState()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b6a1c
        protected override void OnDetach()
        {
            if (_dayNightTimeManager != null)
            {
                _dayNightTimeManager.OnChangeState -= OnChangeState;
            }
        }
    }
}
