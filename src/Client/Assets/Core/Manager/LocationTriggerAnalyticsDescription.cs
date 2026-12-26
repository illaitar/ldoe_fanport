// PORTED_CLASS: Assets.Core.Manager.LocationTriggerAnalyticsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Manager
{
    public class LocationTriggerAnalyticsDescription : Description
    {
        // PORTED_RVA: 0x57b1fcc
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x57b1fd4
        public HashSet<string> Triggers { get; }

        // PORTED_RVA: 0x57b1fdc
        public IAmount HardModeAmount { get; }

        // PORTED_RVA: 0x57b1fe4
        public LocationTriggerAnalyticsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Triggers = new HashSet<string>(descrNode.GetStringList("triggers"));
            AnalyticsCategory = descrNode.GetString("analytics_category", "");
            HardModeAmount = BuildTypedDescription<IAmount>(new object[]
            {
                descrNode.GetValue("hard_mode_amount", 0)
            });
        }
    }
}
