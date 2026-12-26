// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BombardierWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BombardierWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public List<float> DistanceRange
        {
            // PORTED_RVA: 0x45d706c
            get;
            // PORTED_RVA: 0x45d7074
            private set;
        }

        public int Amount
        {
            // PORTED_RVA: 0x45d707c
            get;
            // PORTED_RVA: 0x45d7084
            private set;
        }

        public float ShellRadius
        {
            // PORTED_RVA: 0x45d708c
            get;
            // PORTED_RVA: 0x45d7094
            private set;
        }

        // PORTED_RVA: 0x45d709c
        public BombardierWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DistanceRange = descrNode.GetFloatList("distance_range");
            Amount = descrNode.GetInt("amount");
            ShellRadius = descrNode.GetFloat("shell_radius");
        }
    }
}
