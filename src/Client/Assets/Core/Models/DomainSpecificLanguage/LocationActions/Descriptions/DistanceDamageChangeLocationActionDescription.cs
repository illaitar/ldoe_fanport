// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DistanceDamageChangeLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DistanceDamageChangeLocationActionDescription : WeaponPerkAttackLocationActionDescription
    {
        public double Multiplier
        {
            // PORTED_RVA: 0x45dbb7c
            get;
            // PORTED_RVA: 0x45dbb84
            private set;
        }

        public double DistanceMultiplier
        {
            // PORTED_RVA: 0x45dbb8c
            get;
            // PORTED_RVA: 0x45dbb94
            private set;
        }

        // PORTED_RVA: 0x45dbb9c
        public DistanceDamageChangeLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Multiplier = descrNode.GetDouble("multiplier");
            DistanceMultiplier = descrNode.GetDouble("distance_multiplier");
        }
    }
}
