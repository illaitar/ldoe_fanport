// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.StatMaxRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class StatMaxRequirementObserver : RequirementObserver<StatMaxRequirement>
    {
        private LimitedResource _stat;

        // PORTED_RVA: 0x47c1f54
        public StatMaxRequirementObserver(IEntity entity, StatMaxRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c1fb4
        protected override void OnAttach()
        {
            _stat = _entity.Get<IResourceCollection>("stats").Get<LimitedResource>(_requirement.Stat);
            _stat.AmountChanged += OnStatChanged;
            _stat.BoostChanged += OnStatChanged;
        }

        // PORTED_RVA: 0x47c21ec
        protected override void OnDetach()
        {
            if (_stat != null)
            {
                _stat.AmountChanged -= OnStatChanged;
                _stat.BoostChanged -= OnStatChanged;
            }
        }

        // PORTED_RVA: 0x47c22e0
        private void OnStatChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
