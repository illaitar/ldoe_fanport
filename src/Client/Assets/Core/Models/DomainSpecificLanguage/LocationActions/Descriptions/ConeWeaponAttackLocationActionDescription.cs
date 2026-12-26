// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ConeWeaponAttackLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ConeWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public bool AllCharacter
        {
            // PORTED_RVA: 0x45da868
            get;
        }

        public bool Interruptible
        {
            // PORTED_RVA: 0x45da870
            get;
        }

        public IAmount Radius
        {
            // PORTED_RVA: 0x45da878
            get;
        }

        public IAmount Angle
        {
            // PORTED_RVA: 0x45da880
            get;
        }

        public IAmount ShiftX
        {
            // PORTED_RVA: 0x45da888
            get;
        }

        public IAmount ShiftZ
        {
            // PORTED_RVA: 0x45da890
            get;
        }

        public IAmount RotationShift
        {
            // PORTED_RVA: 0x45da898
            get;
        }

        // PORTED_RVA: 0x45da440
        public ConeWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = BuildTypedDescription<IAmount>(descrNode.GetValue("radius", 0));
            Angle = BuildTypedDescription<IAmount>(descrNode.GetValue("angle", 0));
            AllCharacter = descrNode.GetBool("all_character", true);
            Interruptible = descrNode.GetBool("interruptible");
            ShiftX = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_x", 0));
            ShiftZ = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_z", 0));
            RotationShift = BuildTypedDescription<IAmount>(descrNode.GetValue("rotation_shift", 0));
        }
    }
}
