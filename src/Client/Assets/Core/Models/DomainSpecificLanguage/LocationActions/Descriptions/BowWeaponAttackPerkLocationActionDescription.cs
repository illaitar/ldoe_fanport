// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BowWeaponAttackPerkLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BowWeaponAttackPerkLocationActionDescription : BowWeaponAttackLocationActionDescription
    {
        public double Multiplier
        {
            // PORTED_RVA: 0x45d7590
            get;
            // PORTED_RVA: 0x45d7598
            private set;
        }

        public double DistanceMultiplier
        {
            // PORTED_RVA: 0x45d75a0
            get;
            // PORTED_RVA: 0x45d75a8
            private set;
        }

        public int DurabilityPrice
        {
            // PORTED_RVA: 0x45d75b0
            get;
            // PORTED_RVA: 0x45d75b8
            private set;
        }

        // PORTED_RVA: 0x45d75c0
        public BowWeaponAttackPerkLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Multiplier = descrNode.GetDouble("multiplier");
            DistanceMultiplier = descrNode.GetDouble("distance_multiplier");
            DurabilityPrice = descrNode.GetInt("durability_price");
        }
    }
}
