// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterStatsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class CharacterStatsRequirementObserver : RequirementObserver<CharacterStatsRequirement>
    {
        private IResource _stat;

        // PORTED_RVA: 0x478961c
        public CharacterStatsRequirementObserver(IEntity entity, CharacterStatsRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478967c
        protected override void OnAttach()
        {
            _stat = _entity.Get<IResourceCollection>("stats")[_requirement.Stat];
            _stat.AmountChanged += OnStatChanged;
        }

        // PORTED_RVA: 0x47898ac
        protected override void OnDetach()
        {
            _stat.AmountChanged -= OnStatChanged;
        }

        // PORTED_RVA: 0x47899a0
        private void OnStatChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateCompletedState();
        }
    }
}
