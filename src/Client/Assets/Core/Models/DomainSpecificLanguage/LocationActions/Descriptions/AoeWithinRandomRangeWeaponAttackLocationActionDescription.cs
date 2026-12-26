// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AoeWithinRandomRangeWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AoeWithinRandomRangeWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public List<float> DistanceRange
        {
            // PORTED_RVA: 0x45d6304
            get;
        }

        public float ShellRadius
        {
            // PORTED_RVA: 0x45d630c
            get;
        }

        public string TraceActionId
        {
            // PORTED_RVA: 0x45d6314
            get;
        }

        // PORTED_RVA: 0x45d631c
        public AoeWithinRandomRangeWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DistanceRange = descrNode.GetFloatList("distance_range");
            ShellRadius = descrNode.GetFloat("shell_radius");
            TraceActionId = descrNode.GetString("trace_action_id", string.Empty);
        }
    }
}
