using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView
{
    public class ResourceViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IResourceView _resourceView;
        private readonly IResourceViewFormatter _formatter;
        private readonly IResourceProviderController _resource;
        private readonly bool _showTooltip;

        // PORTED_RVA: 0x53e4d70
        public ResourceViewController(
            GameManager manager,
            IResourceView resourceView,
            IResourceViewFormatter formatter,
            IResourceProviderController resource,
            bool showTooltip = false)
        {
            _manager = manager;
            _resourceView = resourceView;
            _formatter = formatter;
            _resource = resource;
            _showTooltip = showTooltip;
        }

        // PORTED_RVA: 0x53e4e20
        protected override void OnActivate()
        {
            _resourceView.InitialDraw(GetText(), _resource.GetIcon(_manager.LoadManager));
            _resource.AmountChanged += OnResourceChanged;
            _resource.Activate();
            if (_showTooltip)
            {
                ResourceViewTooltipInfo? tooltipInfo = _formatter.GetTooltipInfo();
                if (tooltipInfo.HasValue)
                {
                    ResourceViewTooltipInfo info = tooltipInfo.Value;
                    _resourceView.InitTooltip(_manager, info.Caption, info.Description, info.UseLocalization);
                }
            }
        }

        // PORTED_RVA: 0x53e5568
        protected override void OnDeactivate()
        {
            _resource.AmountChanged -= OnResourceChanged;
            _resource.Deactivate();
        }

        // PORTED_RVA: 0x53e53b4
        private string GetText()
        {
            return _formatter.GetAmount(_resource);
        }

        // PORTED_RVA: 0x53e52c8
        protected virtual void OnResourceChanged(IResourceProviderController resource, double oldValue, double newValue)
        {
            _resourceView.Draw(GetText(), oldValue < newValue);
        }
    }
}
