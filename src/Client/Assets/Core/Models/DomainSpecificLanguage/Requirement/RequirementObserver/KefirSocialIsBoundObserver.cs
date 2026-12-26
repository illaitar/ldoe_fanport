// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.KefirSocialIsBoundObserver
using Assets.Core.Models.Entity;
using Client.Auth.Session;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class KefirSocialIsBoundObserver : RequirementObserver<KefirSocialIsBound>
    {
        private IGameSession _session;

        // PORTED_RVA: 0x47b42e0
        public KefirSocialIsBoundObserver(IEntity entity, KefirSocialIsBound requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b4340
        protected override void OnAttach()
        {
            _session = _entity.Context.GameSessionManager?.CurrentSession;
            if (_session != null)
            {
                _session.IdentityChanged += OnIdentityChanged;
            }
        }

        // PORTED_RVA: 0x47b455c
        private void OnIdentityChanged(PlayerIdentity identity)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b45a4
        protected override void OnDetach()
        {
            if (_session != null)
            {
                _session.IdentityChanged -= OnIdentityChanged;
            }
        }
    }
}
