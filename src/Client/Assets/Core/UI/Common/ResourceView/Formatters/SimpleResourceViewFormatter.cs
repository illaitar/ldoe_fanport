using System.Globalization;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public class SimpleResourceViewFormatter : ResourceViewFormatter
    {
        // PORTED_RVA: 0x53e7dd8
        public SimpleResourceViewFormatter(ResourceViewTooltipInfo? info = null)
            : base(info)
        {
        }

        // PORTED_RVA: 0x53e7e10
        public override string GetAmount(IResourceProviderController resource)
        {
            return resource.GetAmount().ToString(CultureInfo.InvariantCulture);
        }
    }
}
