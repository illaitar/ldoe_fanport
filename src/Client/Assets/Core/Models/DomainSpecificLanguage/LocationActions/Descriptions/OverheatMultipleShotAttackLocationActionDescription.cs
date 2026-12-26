// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OverheatMultipleShotAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OverheatMultipleShotAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public int ShotCount
        {
            // PORTED_RVA: 0x45e00c0
            get;
            // PORTED_RVA: 0x45e00c8
            private set;
        }

        public float HeatPerShot
        {
            // PORTED_RVA: 0x45e00d0
            get;
            // PORTED_RVA: 0x45e00d8
            private set;
        }

        // PORTED_RVA: 0x45e00e0
        public OverheatMultipleShotAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShotCount = descrNode.GetInt("shot_count");
            HeatPerShot = descrNode.GetFloat("heat_per_shot");
        }
    }
}
