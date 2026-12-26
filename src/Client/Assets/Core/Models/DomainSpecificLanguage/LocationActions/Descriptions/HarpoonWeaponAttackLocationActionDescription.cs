// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.HarpoonWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class HarpoonWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public string HitAction
        {
            // PORTED_RVA: 0x45dd048
            get;
        }

        public string MissAction
        {
            // PORTED_RVA: 0x45dd050
            get;
        }

        public float ArrowSpeed
        {
            // PORTED_RVA: 0x45dd058
            get;
        }

        // PORTED_RVA: 0x45dd060
        public HarpoonWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArrowSpeed = descrNode.GetFloat("arrow_speed");
            HitAction = descrNode.GetString("hit_action", string.Empty);
            MissAction = descrNode.GetString("miss_action", string.Empty);
        }
    }
}
