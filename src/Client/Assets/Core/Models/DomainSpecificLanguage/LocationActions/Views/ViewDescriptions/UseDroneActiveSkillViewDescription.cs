// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.UseDroneActiveSkillViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class UseDroneActiveSkillViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ed80
        public string AOEMarkerPrefab { get; }

        // PORTED_RVA: 0x466ed88
        public UseDroneActiveSkillViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AOEMarkerPrefab = descrNode.GetString("aoe_marker_prefab", string.Empty);
        }
    }
}
