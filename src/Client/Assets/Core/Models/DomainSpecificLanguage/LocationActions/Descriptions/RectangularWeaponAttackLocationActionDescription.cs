// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RectangularWeaponAttackLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RectangularWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public bool HitPlayer
        {
            // PORTED_RVA: 0x45e19e0
            get;
        }

        public float MaxDistance
        {
            // PORTED_RVA: 0x45e19e8
            get;
        }

        public float Thickness
        {
            // PORTED_RVA: 0x45e19f0
            get;
        }

        public IAmount ShiftX
        {
            // PORTED_RVA: 0x45e19f8
            get;
        }

        public IAmount ShiftZ
        {
            // PORTED_RVA: 0x45e1a00
            get;
        }

        public IAmount RotationShift
        {
            // PORTED_RVA: 0x45e1a08
            get;
        }

        // PORTED_RVA: 0x45e1a10
        public RectangularWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxDistance = descrNode.GetFloat("max_distance");
            Thickness = descrNode.GetFloat("thickness");
            HitPlayer = descrNode.GetBool("hit_player");
            ShiftX = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_x", 0));
            ShiftZ = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_z", 0));
            RotationShift = BuildTypedDescription<IAmount>(descrNode.GetValue("rotation_shift", 0));
        }
    }
}
