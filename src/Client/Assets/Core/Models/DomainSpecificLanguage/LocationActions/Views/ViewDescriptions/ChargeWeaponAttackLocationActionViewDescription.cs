// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ChargeWeaponAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ChargeWeaponAttackLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x4669474
        public int StopAnimationIndex { get; }

        // PORTED_RVA: 0x466947c
        public string StopAnimation { get; }

        // PORTED_RVA: 0x4669484
        public string AttackSound { get; }

        // PORTED_RVA: 0x466948c
        public string CastSound { get; }

        // PORTED_RVA: 0x4669494
        public bool ShakeCamera { get; }

        // PORTED_RVA: 0x466949c
        public float ShakePower { get; }

        // PORTED_RVA: 0x46694a4
        public float TelegraphLenght { get; }

        // PORTED_RVA: 0x46694ac
        public string OverrideTraceId { get; }

        // PORTED_RVA: 0x46694b4
        public int OverrideTraceIntId { get; }

        // PORTED_RVA: 0x4669218
        public ChargeWeaponAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StopAnimation = descrNode.GetString("stop_animation", string.Empty);
            StopAnimationIndex = descrNode.GetInt("stop_animation_index", 0);
            AttackSound = descrNode.GetString("attack_sound", string.Empty);
            CastSound = descrNode.GetString("cast_sound", string.Empty);
            ShakeCamera = descrNode.GetBool("shake_camera", true);
            ShakePower = descrNode.GetFloat("shake_power", 3f);
            TelegraphLenght = descrNode.GetFloat("telegraph_lenght");
            OverrideTraceId = descrNode.GetString("override_trace_id", string.Empty);
            OverrideTraceIntId = HashCode.Combine(OverrideTraceId);
        }
    }
}
