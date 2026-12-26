// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.MorningRequirementObserver
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class MorningRequirementObserver : RequirementObserver<MorningRequirement>
    {
        private DayNightTimeManager _dayNightTimeManager;

        // PORTED_RVA: 0x47b664c
        public MorningRequirementObserver(IEntity entity, MorningRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b66ac
        protected override void OnAttach()
        {
            _dayNightTimeManager = GameManager.Instance.DayNightTimeManager;
            _dayNightTimeManager.OnChangeState += OnChangeState;
        }

        // PORTED_RVA: 0x47b6784
        private void OnChangeState()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b67cc
        protected override void OnDetach()
        {
            if (_dayNightTimeManager != null)
            {
                _dayNightTimeManager.OnChangeState -= OnChangeState;
            }
        }
    }
}
