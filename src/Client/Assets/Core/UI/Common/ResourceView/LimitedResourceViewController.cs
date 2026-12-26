using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView
{
    public sealed class LimitedResourceViewController : ResourceViewController
    {
        private readonly LimitedResourceView _limitedResourceView;
        private readonly LimitedResource _limitedResource;

        // PORTED_RVA: 0x53e4cc8
        public LimitedResourceViewController(
            GameManager manager,
            LimitedResourceView resourceView,
            IResourceViewFormatter formatter,
            IResourceProviderController resource,
            bool showTooltip = false)
            : base(manager, resourceView, formatter, resource, showTooltip)
        {
            _limitedResourceView = resourceView;
            _limitedResource = resource.GetInnerResource<LimitedResource>();
        }

        // PORTED_RVA: 0x53e4e08
        protected override void OnActivate()
        {
            base.OnActivate();
            UpdateLimitedState();
        }

        // PORTED_RVA: 0x53e52b0
        protected override void OnResourceChanged(IResourceProviderController resource, double oldValue, double newValue)
        {
            base.OnResourceChanged(resource, oldValue, newValue);
            UpdateLimitedState();
        }

        // PORTED_RVA: 0x53e523c
        private void UpdateLimitedState()
        {
            _limitedResourceView.SetLimited(_limitedResource.GetAmount() >= _limitedResource.Maximum);
        }
    }
}
