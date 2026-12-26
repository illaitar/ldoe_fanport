// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SpawnAttackViewObjectLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SpawnAttackViewObjectLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        public readonly float ImpactTime;
        public readonly float Lifetime;
        public readonly string AttackViewObjectKey;
        public readonly Vector3 AttackViewObjectOffset;

        // PORTED_RVA: 0x466dc84
        public SpawnAttackViewObjectLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ImpactTime = descrNode.GetFloat("impact_time");
            Lifetime = descrNode.GetFloat("lifetime");
            AttackViewObjectKey = descrNode.GetString("attack_view_object_key", string.Empty);
            AttackViewObjectOffset = descrNode.GetVector3("attack_view_object_offset");
        }
    }
}
