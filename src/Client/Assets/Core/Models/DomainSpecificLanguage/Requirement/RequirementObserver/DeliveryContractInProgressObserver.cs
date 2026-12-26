// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DeliveryContractInProgressObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class DeliveryContractInProgressObserver : RequirementObserver<DeliveryContractInProgress>
    {
        private readonly PlayerStorageModel _storage;

        // PORTED_RVA: 0x478bd9c
        public DeliveryContractInProgressObserver(IEntity entity, DeliveryContractInProgress requirement)
            : base(entity, requirement)
        {
            _storage = _entity.Context.Player.PlayerStorages.GetModel(_requirement.DeliveryStorageId);
        }

        // PORTED_RVA: 0x478beb0
        protected override void OnAttach()
        {
            _storage.StorageChanged += OnStorageChanged;
        }

        // PORTED_RVA: 0x478bf40
        protected override void OnDetach()
        {
            _storage.StorageChanged -= OnStorageChanged;
        }

        // PORTED_RVA: 0x478bfd0
        private void OnStorageChanged()
        {
            UpdateCompletedState();
        }
    }
}
