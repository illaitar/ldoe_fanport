using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public class FloatResourceViewFormatter : ResourceViewFormatter
    {
        // PORTED_RVA: 0x53e7970
        public FloatResourceViewFormatter(ResourceViewTooltipInfo? info = null)
            : base(info)
        {
        }

        // PORTED_RVA: 0x53e79a8
        public override string GetAmount(IResourceProviderController resource)
        {
            return string.Format("{0:F1}", resource.GetAmount());
        }
    }
}
