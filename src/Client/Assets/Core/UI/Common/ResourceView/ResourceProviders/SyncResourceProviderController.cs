using Assets.Core.Any;
using Assets.Core.Manager;
using Framework.Legacy.Ecs.Resource;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView.ResourceProviders
{
    public sealed class SyncResourceProviderController : BaseCoreController, IResourceProviderController
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x53e702c
        // PORTED_RVA: 0x53e70c8
        public event ResourceProviderAmountHandler AmountChanged;

        // PORTED_RVA: 0x53e7164
        public string Id => _resource.Id;

        // PORTED_RVA: 0x53e64c4
        public SyncResourceProviderController(IResource resource)
        {
            _resource = resource;
        }

        // PORTED_RVA: 0x53e7204
        protected override void OnActivate()
        {
            _resource.AmountChanged += OnChanged;
        }

        // PORTED_RVA: 0x53e72f4
        protected override void OnDeactivate()
        {
            _resource.AmountChanged -= OnChanged;
        }

        // PORTED_RVA: 0x53e73e8
        private void OnChanged(IResource resource, long oldAmount, long newAmount)
        {
            AmountChanged?.Invoke(this, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x53e7410
        public float GetAmount()
        {
            return _resource.Amount;
        }

        // PORTED_RVA: 0x6873ac8
        public T GetInnerResource<T>() where T : global::Assets.Core.Models.Resources.IResource
        {
            return default;
        }

        // PORTED_RVA: 0x53e74bc
        public Sprite GetIcon(LoadManager loadManager)
        {
            return loadManager.GetSprite(GameManager.Instance.References.ServerResourceViewDescriptions[_resource.Id].Icon);
        }
    }
}
