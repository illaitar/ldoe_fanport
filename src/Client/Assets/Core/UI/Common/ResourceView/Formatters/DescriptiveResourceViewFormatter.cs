using Assets.Core.UI.Common.ResourceView.ResourceProviders;
using I2.Loc;

namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public class DescriptiveResourceViewFormatter : ResourceViewFormatter
    {
        private readonly string _descriptionTerm;
        private readonly IResourceViewFormatter _formatter;

        // PORTED_RVA: 0x53e75ec
        public DescriptiveResourceViewFormatter(string descriptionTerm, IResourceViewFormatter formatter, ResourceViewTooltipInfo? info = null)
            : base(info)
        {
            _descriptionTerm = descriptionTerm;
            _formatter = formatter;
        }

        // PORTED_RVA: 0x53e7688
        public override string GetAmount(IResourceProviderController resource)
        {
            return string.Format(LocalizationManager.GetTermTranslation(_descriptionTerm), _formatter.GetAmount(resource));
        }
    }
}
