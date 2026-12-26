using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public abstract class ResourceViewFormatter : IResourceViewFormatter
    {
        private readonly ResourceViewTooltipInfo? _info;

        // PORTED_RVA: 0x53e7654
        protected ResourceViewFormatter(ResourceViewTooltipInfo? info)
        {
            _info = info;
        }

        public abstract string GetAmount(IResourceProviderController resource);

        // PORTED_RVA: 0x53e7d90
        public ResourceViewTooltipInfo? GetTooltipInfo()
        {
            return _info;
        }
    }
}
