// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsSyncSource
using System;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsSyncSource : IResourceBindingsSyncSource
    {
        private readonly Framework.Legacy.Ecs.Resource.IResource _syncResource;

        // PORTED_RVA: 0x5c377f8
        // PORTED_RVA: 0x5c37894
        public event Action SourceChanged;

        // PORTED_RVA: 0x5c37930
        public double SourceValue => _syncResource.Amount;

        // PORTED_RVA: 0x5c379dc
        public ResourceBindingsSyncSource(EntityContext context, ResourceBindingsSyncSourceDescription description)
        {
            _syncResource = context.SyncModels.UserModel.Resources[description.Resource];
        }

        // PORTED_RVA: 0x5c37bac
        public void Attach()
        {
            _syncResource.AmountChanged += OnSyncResourceChanged;
        }

        // PORTED_RVA: 0x5c37c9c
        public void Detach()
        {
            _syncResource.AmountChanged -= OnSyncResourceChanged;
        }

        // PORTED_RVA: 0x5c37d90
        private void OnSyncResourceChanged(Framework.Legacy.Ecs.Resource.IResource resource, long oldamount, long newamount)
        {
            SourceChanged?.Invoke();
        }
    }
}
