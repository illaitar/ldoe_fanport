// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerTransportIsBrokenRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class PlayerTransportIsBrokenRequirementObserver : RequirementObserver<PlayerTransportIsBrokenRequirement>
    {
        private IResource _health;

        // PORTED_RVA: 0x47bcd00
        public PlayerTransportIsBrokenRequirementObserver(IEntity entity, PlayerTransportIsBrokenRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bcd60
        protected override void OnAttach()
        {
            _health = ((Player)_entity).Transport.Get<TransportModel>(_requirement.TransportId).Health;
            _health.AmountChanged += OnHealthChanged;
        }

        // PORTED_RVA: 0x47bcee4
        protected override void OnDetach()
        {
            if (_health != null)
            {
                _health.AmountChanged -= OnHealthChanged;
            }
        }

        // PORTED_RVA: 0x47bcfe4
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
