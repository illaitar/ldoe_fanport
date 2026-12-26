// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterStatsAmountEqualRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class CharacterStatsAmountEqualRequirementObserver : RequirementObserver<CharacterStatsAmountEqualRequirement>
    {
        private IResource _stat;

        // PORTED_RVA: 0x4788e6c
        public CharacterStatsAmountEqualRequirementObserver(IEntity entity, CharacterStatsAmountEqualRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4788ecc
        protected override void OnAttach()
        {
            _stat = _entity.Get<IResourceCollection>("stats")[_requirement.Stat];
            _stat.AmountChanged += OnStatChanged;
        }

        // PORTED_RVA: 0x47890fc
        protected override void OnDetach()
        {
            if (_stat != null)
            {
                _stat.AmountChanged -= OnStatChanged;
            }
        }

        // PORTED_RVA: 0x47891fc
        private void OnStatChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
