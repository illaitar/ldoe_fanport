// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EveningRequirementObserver
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EveningRequirementObserver : RequirementObserver<EveningRequirement>
    {
        private DayNightTimeManager _dayNightTimeManager;

        // PORTED_RVA: 0x478eb80
        public EveningRequirementObserver(IEntity entity, EveningRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478ebe0
        protected override void OnAttach()
        {
            _dayNightTimeManager = GameManager.Instance.DayNightTimeManager;
            _dayNightTimeManager.OnChangeState += OnChangeState;
        }

        // PORTED_RVA: 0x478ecb8
        private void OnChangeState()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478ed00
        protected override void OnDetach()
        {
            if (_dayNightTimeManager != null)
            {
                _dayNightTimeManager.OnChangeState -= OnChangeState;
            }
        }
    }
}
