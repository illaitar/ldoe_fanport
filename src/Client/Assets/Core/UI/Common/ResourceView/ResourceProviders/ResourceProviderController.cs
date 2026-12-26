using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView.ResourceProviders
{
    public class ResourceProviderController : BaseCoreController, IResourceProviderController
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x53e696c
        // PORTED_RVA: 0x53e6a08
        public event ResourceProviderAmountHandler AmountChanged;

        // PORTED_RVA: 0x53e6aa4
        public string Id => _resource.Id;

        // PORTED_RVA: 0x53e6494
        public ResourceProviderController(IResource resource)
        {
            _resource = resource;
        }

        // PORTED_RVA: 0x53e6b44
        protected override void OnActivate()
        {
            _resource.AmountChanged += OnChanged;
        }

        // PORTED_RVA: 0x53e6c34
        protected override void OnDeactivate()
        {
            _resource.AmountChanged -= OnChanged;
        }

        // PORTED_RVA: 0x53e6d28
        private void OnChanged(IResource resource, double oldvalue, double newvalue)
        {
            AmountChanged?.Invoke(this, oldvalue, newvalue);
        }

        // PORTED_RVA: 0x53e6d4c
        public float GetAmount()
        {
            if (_resource is DynamicResource dynamicResource)
            {
                return (float)dynamicResource.GetAmountForUi();
            }
            return (float)_resource.GetAmount();
        }

        // PORTED_RVA: 0x681d850
        public T GetInnerResource<T>() where T : IResource
        {
            return (T)_resource;
        }

        // PORTED_RVA: 0x53e6e28
        public virtual Sprite GetIcon(LoadManager loadManager)
        {
            return loadManager.GetSprite(References.Instance.ResourceViewDescriptions[_resource.Id].Icon);
        }
    }
}
