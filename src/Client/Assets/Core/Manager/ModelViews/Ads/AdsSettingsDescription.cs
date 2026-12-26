// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.AdsSettingsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public class AdsSettingsDescription : Description
    {
        // PORTED_RVA: 0x5858984
        public Descriptions<AdUnitDescription> AdUnits { get; }

        // PORTED_RVA: 0x5858110
        public AdsSettingsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            AdUnits = CreateDescriptions<AdUnitDescription>(descrNode.GetNode("ad_units"));
        }
    }
}
