using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public class PercentResourceViewFormatter : ResourceViewFormatter
    {
        // PORTED_RVA: 0x53e7c50
        public PercentResourceViewFormatter(ResourceViewTooltipInfo? info = null)
            : base(info)
        {
        }

        // PORTED_RVA: 0x53e7c88
        public override string GetAmount(IResourceProviderController resource)
        {
            return string.Format("{0}%", (int)(resource.GetAmount() * 100f));
        }
    }
}
