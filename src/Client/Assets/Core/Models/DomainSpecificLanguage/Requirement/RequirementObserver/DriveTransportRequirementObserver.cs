// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DriveTransportRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class DriveTransportRequirementObserver : RequirementObserver<DriveTransportRequirement>
    {
        // PORTED_RVA: 0x478ce60
        public DriveTransportRequirementObserver(IEntity entity, DriveTransportRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478cec0
        protected override void OnAttach()
        {
            _entity.Context.Player.Transport.CurrentTransportChanged += OnCurrentTransportChanged;
        }

        // PORTED_RVA: 0x478cfcc
        private void OnCurrentTransportChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478d014
        protected override void OnDetach()
        {
            _entity.Context.Player.Transport.CurrentTransportChanged -= OnCurrentTransportChanged;
        }
    }
}
