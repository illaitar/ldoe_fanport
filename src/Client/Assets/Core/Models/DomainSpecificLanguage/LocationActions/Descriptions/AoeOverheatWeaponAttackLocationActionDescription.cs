// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AoeOverheatWeaponAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AoeOverheatWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public readonly bool AllCharacter;
        public readonly float Radius;
        public readonly float Angle;

        // PORTED_RVA: 0x45d6224
        public AoeOverheatWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = descrNode.GetFloat("radius");
            Angle = descrNode.GetFloat("angle");
            AllCharacter = descrNode.GetBool("all_character", true);
        }
    }
}
