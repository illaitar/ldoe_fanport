using System.Globalization;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public sealed class LimitedResourceViewFormatter : ResourceViewFormatter
    {
        // PORTED_RVA: 0x53e7a8c
        public LimitedResourceViewFormatter(ResourceViewTooltipInfo? info = null)
            : base(info)
        {
        }

        // PORTED_RVA: 0x53e7ac4
        public override string GetAmount(IResourceProviderController resource)
        {
            LimitedResource limitedResource = resource.GetInnerResource<LimitedResource>();
            if (limitedResource == null)
            {
                return string.Empty;
            }
            return limitedResource.GetAmount().ToString(CultureInfo.InvariantCulture)
                + "/"
                + limitedResource.Maximum.ToString(CultureInfo.InvariantCulture);
        }
    }
}
