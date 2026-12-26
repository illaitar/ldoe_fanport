// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BowWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BowWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float ArrowSpeed
        {
            // PORTED_RVA: 0x45d73c0
            get;
            // PORTED_RVA: 0x45d73c8
            private set;
        }

        public float MissShotDistance
        {
            // PORTED_RVA: 0x45d73d0
            get;
            // PORTED_RVA: 0x45d73d8
            private set;
        }

        public double MissOverchargeTime
        {
            // PORTED_RVA: 0x45d73e0
            get;
            // PORTED_RVA: 0x45d73e8
            private set;
        }

        public float MinChargeTime
        {
            // PORTED_RVA: 0x45d73f0
            get;
            // PORTED_RVA: 0x45d73f8
            private set;
        }

        public float MaxChargeDamageMultiplier
        {
            // PORTED_RVA: 0x45d7400
            get;
            // PORTED_RVA: 0x45d7408
            private set;
        }

        public float HeadshotProbability
        {
            // PORTED_RVA: 0x45d7410
            get;
            // PORTED_RVA: 0x45d7418
            private set;
        }

        // PORTED_RVA: 0x45d7420
        public BowWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArrowSpeed = descrNode.GetFloat("arrow_speed");
            MissShotDistance = descrNode.GetFloat("miss_shot_distance");
            MissOverchargeTime = descrNode.GetDouble("miss_overcharge_time");
            MinChargeTime = descrNode.GetFloat("min_charge_time");
            MaxChargeDamageMultiplier = descrNode.GetFloat("max_charge_damage_multiplier");
            HeadshotProbability = descrNode.GetFloat("headshot_probability");
        }
    }
}
