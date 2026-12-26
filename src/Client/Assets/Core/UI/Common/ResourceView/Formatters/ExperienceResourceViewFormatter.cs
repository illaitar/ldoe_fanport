using System.Globalization;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public class ExperienceResourceViewFormatter : ResourceViewFormatter
    {
        // PORTED_RVA: 0x53e77a4
        public ExperienceResourceViewFormatter(ResourceViewTooltipInfo? info = null)
            : base(info)
        {
        }

        // PORTED_RVA: 0x53e77dc
        public override string GetAmount(IResourceProviderController resource)
        {
            IExperienceResource expResource = resource.GetInnerResource<IExperienceResource>();
            if (expResource == null)
            {
                return string.Empty;
            }
            return (expResource.CurrentLevelIndex + 1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
