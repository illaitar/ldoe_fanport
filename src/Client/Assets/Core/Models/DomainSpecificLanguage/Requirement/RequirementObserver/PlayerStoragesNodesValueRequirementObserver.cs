// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerStoragesNodesValueRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class PlayerStoragesNodesValueRequirementObserver : RequirementObserver<PlayerStoragesNodesValueRequirement>
    {
        private readonly PlayerStorageModel _storage;

        // PORTED_RVA: 0x47bc808
        public PlayerStoragesNodesValueRequirementObserver(IEntity entity, PlayerStoragesNodesValueRequirement requirement)
            : base(entity, requirement)
        {
            _storage = _entity.Context.Player.PlayerStorages.GetModel(_requirement.StorageId);
        }

        // PORTED_RVA: 0x47bc91c
        protected override void OnAttach()
        {
            _storage.StorageChanged += OnStorageChanged;
        }

        // PORTED_RVA: 0x47bc9ac
        protected override void OnDetach()
        {
            _storage.StorageChanged -= OnStorageChanged;
        }

        // PORTED_RVA: 0x47bca3c
        private void OnStorageChanged()
        {
            UpdateCompletedState();
        }
    }
}
