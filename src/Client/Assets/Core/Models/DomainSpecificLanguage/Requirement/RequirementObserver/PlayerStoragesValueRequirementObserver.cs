// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerStoragesValueRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class PlayerStoragesValueRequirementObserver : RequirementObserver<PlayerStoragesValueRequirement>
    {
        private readonly PlayerStorageModel _storage;

        // PORTED_RVA: 0x47bca84
        public PlayerStoragesValueRequirementObserver(IEntity entity, PlayerStoragesValueRequirement requirement)
            : base(entity, requirement)
        {
            _storage = _entity.Context.Player.PlayerStorages.GetModel(_requirement.StorageId);
        }

        // PORTED_RVA: 0x47bcb98
        protected override void OnAttach()
        {
            _storage.StorageChanged += OnStorageChanged;
        }

        // PORTED_RVA: 0x47bcc28
        protected override void OnDetach()
        {
            _storage.StorageChanged -= OnStorageChanged;
        }

        // PORTED_RVA: 0x47bccb8
        private void OnStorageChanged()
        {
            UpdateCompletedState();
        }
    }
}
