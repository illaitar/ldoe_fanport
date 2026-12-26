// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.GrenadeLauncherAttackPerkLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class GrenadeLauncherAttackPerkLocationActionDescription : RadiusWeaponAttackLocationActionDescription
    {
        public float Damage
        {
            // PORTED_RVA: 0x45dcc6c
            get;
            // PORTED_RVA: 0x45dcc74
            private set;
        }

        public float Delay
        {
            // PORTED_RVA: 0x45dcc7c
            get;
            // PORTED_RVA: 0x45dcc84
            private set;
        }

        public int DurabilityPrice
        {
            // PORTED_RVA: 0x45dcc8c
            get;
            // PORTED_RVA: 0x45dcc94
            private set;
        }

        public double DangerLevel
        {
            // PORTED_RVA: 0x45dcc9c
            get;
            // PORTED_RVA: 0x45dcca4
            private set;
        }

        // PORTED_RVA: 0x45dccac
        public GrenadeLauncherAttackPerkLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Damage = descrNode.GetFloat("damage");
            Delay = descrNode.GetFloat("delay");
            DurabilityPrice = descrNode.GetInt("durability_price");
            DangerLevel = descrNode.GetInt("danger_level");
        }
    }
}
