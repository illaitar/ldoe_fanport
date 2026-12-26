// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsConsumableRewardResourceTsToRecoverySource
using System;
using Assets.Core.Models.Entity;
using Models.Resources;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsConsumableRewardResourceTsToRecoverySource : IResourceBindingsSyncSource
    {
        private readonly ConsumableRewardResource _syncResource;

        // PORTED_RVA: 0x5c36710
        // PORTED_RVA: 0x5c367ac
        public event Action SourceChanged;

        // PORTED_RVA: 0x5c36848
        public double SourceValue => (_syncResource.Ts + _syncResource.Description.Period) * 0.001;

        // PORTED_RVA: 0x5c36928
        public ResourceBindingsConsumableRewardResourceTsToRecoverySource(EntityContext context, ResourceBindingsSyncSourceDescription description)
        {
            _syncResource = (ConsumableRewardResource)context.SyncModels.UserModel.Resources[description.Resource];
        }

        // PORTED_RVA: 0x5c36b70
        public void Attach()
        {
            _syncResource.Updated += OnSyncResourceUpdated;
        }

        // PORTED_RVA: 0x5c36c14
        public void Detach()
        {
            _syncResource.Updated -= OnSyncResourceUpdated;
        }

        // PORTED_RVA: 0x5c36cb8
        private void OnSyncResourceUpdated()
        {
            SourceChanged?.Invoke();
        }
    }
}
