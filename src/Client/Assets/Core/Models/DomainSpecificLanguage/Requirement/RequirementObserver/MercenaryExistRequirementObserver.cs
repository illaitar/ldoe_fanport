// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.MercenaryExistRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class MercenaryExistRequirementObserver : RequirementObserver<MercenaryExistRequirement>
    {
        // PORTED_RVA: 0x47b620c
        public MercenaryExistRequirementObserver(IEntity entity, MercenaryExistRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b626c
        protected override void OnAttach()
        {
            _entity.Context.Player.NewMercenaries.Changed += OnMercenariesChanged;
            _entity.Context.Player.NewMercenaries.CollectionUpdated += OnMercenariesChanged;
        }

        // PORTED_RVA: 0x47b6438
        private void OnMercenariesChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b6480
        protected override void OnDetach()
        {
            _entity.Context.Player.NewMercenaries.Changed -= OnMercenariesChanged;
            _entity.Context.Player.NewMercenaries.CollectionUpdated -= OnMercenariesChanged;
        }
    }
}
