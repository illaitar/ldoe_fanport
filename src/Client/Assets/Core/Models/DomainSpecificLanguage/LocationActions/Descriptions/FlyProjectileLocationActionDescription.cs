// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FlyProjectileLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FlyProjectileLocationActionDescription : LocationActionDescriptionBase
    {
        public double FlySpeed
        {
            // PORTED_RVA: 0x45dc72c
            get;
            // PORTED_RVA: 0x45dc734
            private set;
        }

        public string Projectile
        {
            // PORTED_RVA: 0x45dc73c
            get;
            // PORTED_RVA: 0x45dc744
            private set;
        }

        public string DamageAction
        {
            // PORTED_RVA: 0x45dc74c
            get;
            // PORTED_RVA: 0x45dc754
            private set;
        }

        // PORTED_RVA: 0x45dc75c
        public FlyProjectileLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FlySpeed = descrNode.GetDouble("fly_speed");
            Projectile = descrNode.GetString("projectile", string.Empty);
            DamageAction = descrNode.GetString("damage_action", string.Empty);
        }
    }
}
