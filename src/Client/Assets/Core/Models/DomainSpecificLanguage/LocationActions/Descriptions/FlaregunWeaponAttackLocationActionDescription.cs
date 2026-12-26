// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FlaregunWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FlaregunWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float MissDistance
        {
            // PORTED_RVA: 0x45dc650
            get;
        }

        public string FlareActionId
        {
            // PORTED_RVA: 0x45dc658
            get;
        }

        // PORTED_RVA: 0x45dc660
        public FlaregunWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MissDistance = descrNode.GetFloat("miss_distance");
            FlareActionId = descrNode.GetString("flare_action_id", "flare");
        }
    }
}
