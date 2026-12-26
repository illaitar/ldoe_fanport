// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ExtractorLocationObjectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class ExtractorLocationObjectDescription : LocationObjectDescription
    {
        // PORTED_RVA: 0x6074eec
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x6074ef4
        public ExtractorLocationObjectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AnalyticsCategory = descrNode.GetString("analytics_category", "swamp_atv");
        }
    }
}
