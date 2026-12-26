// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.FollowLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class FollowLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466a974
        public int OverrideMoveMode { get; }

        // PORTED_RVA: 0x466a97c
        public FollowLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            OverrideMoveMode = descrNode.GetInt("override_move_mode", -1);
        }
    }
}
