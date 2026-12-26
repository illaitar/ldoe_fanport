using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView.ResourceProviders
{
    public class GeneralizedResourceProviderController : BaseCoreController, IResourceProviderController
    {
        private IResourceProviderController _resourceProviderController;

        // PORTED_RVA: 0x53e6044
        // PORTED_RVA: 0x53e60e0
        public event ResourceProviderAmountHandler AmountChanged;

        // PORTED_RVA: 0x53e617c
        public string Id { get; }

        // PORTED_RVA: 0x53e6184
        public bool IsValid => _resourceProviderController != null;

        // PORTED_RVA: 0x53e6194
        public GeneralizedResourceProviderController(GameManager gameManager, string resourceId)
        {
            Id = resourceId;
            if (gameManager.Player.Resources.TryGetValue(resourceId, out IResource resource))
            {
                _resourceProviderController = new ResourceProviderController(resource);
                return;
            }
            if (gameManager.Player.Context.SyncModels.UserModel.Resources.TryGetValue(resourceId, out Framework.Legacy.Ecs.Resource.IResource syncResource))
            {
                _resourceProviderController = new SyncResourceProviderController(syncResource);
            }
        }

        // PORTED_RVA: 0x53e64f4
        protected override void OnActivate()
        {
            if (_resourceProviderController == null)
            {
                return;
            }
            _resourceProviderController.Activate();
            _resourceProviderController.AmountChanged += AmountChanged;
        }

        // PORTED_RVA: 0x53e6620
        public float GetAmount()
        {
            if (_resourceProviderController == null)
            {
                return 0f;
            }
            return _resourceProviderController.GetAmount();
        }

        // PORTED_RVA: 0x66cf91c
        public T GetInnerResource<T>() where T : IResource
        {
            if (_resourceProviderController == null)
            {
                return default;
            }
            return _resourceProviderController.GetInnerResource<T>();
        }

        // PORTED_RVA: 0x53e66d0
        public Sprite GetIcon(LoadManager loadManager)
        {
            if (_resourceProviderController == null)
            {
                return null;
            }
            return _resourceProviderController.GetIcon(loadManager);
        }

        // PORTED_RVA: 0x53e6788
        protected override void OnDeactivate()
        {
            if (_resourceProviderController == null)
            {
                return;
            }
            _resourceProviderController.AmountChanged -= AmountChanged;
            _resourceProviderController.Deactivate();
            _resourceProviderController = null;
        }
    }
}
