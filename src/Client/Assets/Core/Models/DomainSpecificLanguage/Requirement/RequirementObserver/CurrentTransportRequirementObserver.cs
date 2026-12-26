// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CurrentTransportRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CurrentTransportRequirementObserver : RequirementObserver<CurrentTransportRequirement>
    {
        // PORTED_RVA: 0x478b88c
        public CurrentTransportRequirementObserver(IEntity entity, CurrentTransportRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478b8ec
        protected override void OnAttach()
        {
            _entity.Context.Player.Transport.CurrentTransportChanged += OnCurrentTransportChanged;
        }

        // PORTED_RVA: 0x478b9f8
        private void OnCurrentTransportChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478ba40
        protected override void OnDetach()
        {
            _entity.Context.Player.Transport.CurrentTransportChanged -= OnCurrentTransportChanged;
        }
    }
}
