// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.RunAndAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class RunAndAttackLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x466d080
        public bool ShakeCameraOnInterruption { get; }

        // PORTED_RVA: 0x466d088
        public int ShakePowerOnInterruption { get; }

        // PORTED_RVA: 0x466d090
        public bool ShakeCameraOnAttack { get; }

        // PORTED_RVA: 0x466d098
        public int ShakePowerOnAttack { get; }

        // PORTED_RVA: 0x466d0a0
        public float AttackAnimationSpeed { get; }

        // PORTED_RVA: 0x466d0a8
        public RunAndAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShakeCameraOnInterruption = descrNode.GetBool("shake_camera_on_interruption");
            ShakePowerOnInterruption = descrNode.GetInt("shake_power_on_interruption", 0);
            ShakeCameraOnAttack = descrNode.GetBool("shake_camera_on_attack");
            ShakePowerOnAttack = descrNode.GetInt("shake_power_on_attack", 0);
            AttackAnimationSpeed = descrNode.GetFloat("attack_animation_speed", 1f);
        }
    }
}
