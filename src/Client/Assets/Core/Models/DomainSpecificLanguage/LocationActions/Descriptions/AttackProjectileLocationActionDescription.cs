// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AttackProjectileLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AttackProjectileLocationActionDescription : LocationActionDescriptionBase
    {
        public double FlySpeed
        {
            // PORTED_RVA: 0x45d6a70
            get;
        }

        public string DamageAction
        {
            // PORTED_RVA: 0x45d6a78
            get;
        }

        // PORTED_RVA: 0x45d6a80
        public AttackProjectileLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FlySpeed = descrNode.GetDouble("fly_speed");
            DamageAction = descrNode.GetString("damage_action", string.Empty);
        }
    }
}
