// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterStatsAmountRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class CharacterStatsAmountRequirementObserver : RequirementObserver<CharacterStatsAmountRequirement>
    {
        private IResource _stat;

        // PORTED_RVA: 0x4789244
        public CharacterStatsAmountRequirementObserver(IEntity entity, CharacterStatsAmountRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47892a4
        protected override void OnAttach()
        {
            _stat = _entity.Get<IResourceCollection>("stats")[_requirement.Stat];
            _stat.AmountChanged += OnStatChanged;
        }

        // PORTED_RVA: 0x47894d4
        protected override void OnDetach()
        {
            if (_stat != null)
            {
                _stat.AmountChanged -= OnStatChanged;
            }
        }

        // PORTED_RVA: 0x47895d4
        private void OnStatChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
