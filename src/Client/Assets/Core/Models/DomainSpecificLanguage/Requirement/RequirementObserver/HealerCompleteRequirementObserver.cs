// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HealerCompleteRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class HealerCompleteRequirementObserver : RequirementObserver<HealerCompleteRequirement>
    {
        private readonly IPlayerHealerModel _healer;

        // PORTED_RVA: 0x47b0c60
        public HealerCompleteRequirementObserver(IEntity entity, HealerCompleteRequirement requirement)
            : base(entity, requirement)
        {
            _healer = _entity.Get<IPlayerHealerModel>("healer");
        }

        // PORTED_RVA: 0x47b0d7c
        protected override void OnAttach()
        {
            _healer.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x47b0e6c
        protected override void OnDetach()
        {
            _healer.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x47b0f60
        private void OnComplete()
        {
            UpdateCompletedState();
        }
    }
}
