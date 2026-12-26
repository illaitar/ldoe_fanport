// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SiegeC4LocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class SiegeC4LocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466d8a0
        public string C4PoolId { get; }

        // PORTED_RVA: 0x466d8a8
        public bool ShowTelegraph { get; }

        // PORTED_RVA: 0x466d8b0
        public SiegeC4LocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            C4PoolId = descrNode.GetString("c4_pool_id", "c4_planted");
            ShowTelegraph = descrNode.GetBool("show_telegraph");
        }
    }
}
