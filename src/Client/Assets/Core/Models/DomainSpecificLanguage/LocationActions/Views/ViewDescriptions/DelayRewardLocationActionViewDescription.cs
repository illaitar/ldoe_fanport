// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.DelayRewardLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class DelayRewardLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466a0d0
        public string Reward { get; }

        // PORTED_RVA: 0x466a0d8
        public DelayRewardLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = descrNode.GetString("reward", string.Empty);
        }
    }
}
