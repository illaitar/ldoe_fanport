// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.AdUnitDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public class AdUnitDescription : Description
    {
        // PORTED_RVA: 0x585898c
        public string Placement { get; }

        // PORTED_RVA: 0x5858994
        public string ImpressionsCountResource { get; }

        // PORTED_RVA: 0x585899c
        public IRequirement SkipAdsRequirement { get; }

        // PORTED_RVA: 0x58589a4
        public AdUnitDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Placement = descrNode.GetString("placement", "");
            ImpressionsCountResource = descrNode.GetString("impressions_count_resource", "");
            SkipAdsRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("skip_ads_requirement"));
        }
    }
}
