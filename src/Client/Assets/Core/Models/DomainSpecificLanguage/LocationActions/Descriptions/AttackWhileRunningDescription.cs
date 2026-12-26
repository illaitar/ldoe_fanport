// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AttackWhileRunningDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AttackWhileRunningDescription : global::Assets.Core.Models.Description.Description
    {
        public float TimeProgressValueForStart
        {
            // PORTED_RVA: 0x45d6b48
            get;
        }

        public float PrepareAttackTime
        {
            // PORTED_RVA: 0x45d6b50
            get;
        }

        public float Radius
        {
            // PORTED_RVA: 0x45d6b58
            get;
        }

        public int HitState
        {
            // PORTED_RVA: 0x45d6b60
            get;
        }

        public IAmount ShiftX
        {
            // PORTED_RVA: 0x45d6b68
            get;
        }

        public IAmount ShiftZ
        {
            // PORTED_RVA: 0x45d6b70
            get;
        }

        // PORTED_RVA: 0x45d6b78
        public AttackWhileRunningDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            TimeProgressValueForStart = descrNode.GetFloat("time_progress_value_for_start");
            PrepareAttackTime = descrNode.GetFloat("prepare_attack_time");
            Radius = descrNode.GetFloat("radius");
            HitState = descrNode.GetInt("hit_state");
            ShiftX = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_x", 0));
            ShiftZ = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_z", 0));
        }
    }
}
