// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BattlerTransportExistRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BattlerTransportExistRequirementObserver : RequirementObserver<BattlerTransportExistRequirement>
    {
        // PORTED_RVA: 0x4785720
        public BattlerTransportExistRequirementObserver(IEntity entity, BattlerTransportExistRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4785780
        protected override void OnAttach()
        {
            _entity.Context.Player.NewMercenaries.TransportUpdated += OnTransportChanged;
            _entity.Context.Player.NewMercenaries.Changed += OnTransportChanged;
        }

        // PORTED_RVA: 0x478594c
        private void OnTransportChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x4785994
        protected override void OnDetach()
        {
            _entity.Context.Player.NewMercenaries.TransportUpdated -= OnTransportChanged;
            _entity.Context.Player.NewMercenaries.Changed -= OnTransportChanged;
        }
    }
}
