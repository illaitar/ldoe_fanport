// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsSingleSource
using System;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsSingleSource : IResourceBindingsSyncSource
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x5c37284
        // PORTED_RVA: 0x5c37320
        public event Action SourceChanged;

        // PORTED_RVA: 0x5c373bc
        public double SourceValue => _resource.GetAmount();

        // PORTED_RVA: 0x5c37460
        public ResourceBindingsSingleSource(EntityContext context, ResourceBindingsSingleSourceDescription description)
        {
            _resource = context.Player.Resources[description.Resource];
        }

        // PORTED_RVA: 0x5c3754c
        public void Attach()
        {
            _resource.AmountChanged += OnResourceChanged;
        }

        // PORTED_RVA: 0x5c3763c
        public void Detach()
        {
            _resource.AmountChanged -= OnResourceChanged;
        }

        // PORTED_RVA: 0x5c37730
        private void OnResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            SourceChanged?.Invoke();
        }
    }
}
