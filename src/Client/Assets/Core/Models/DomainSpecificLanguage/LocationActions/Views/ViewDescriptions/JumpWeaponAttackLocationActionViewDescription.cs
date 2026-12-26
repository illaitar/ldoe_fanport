// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.JumpWeaponAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class JumpWeaponAttackLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x466af58
        public string PrepareAnimation { get; }

        // PORTED_RVA: 0x466af60
        public int PrepareAnimationIndex { get; }

        // PORTED_RVA: 0x466af68
        public int PrepareFxIndex { get; }

        // PORTED_RVA: 0x466af70
        public string PrepareSound { get; }

        // PORTED_RVA: 0x466af78
        public string PrepareToJumpTransitAnimation { get; }

        // PORTED_RVA: 0x466af80
        public int PrepareToJumpTransitAnimationIndex { get; }

        // PORTED_RVA: 0x466af88
        public float PrepareToJumpTransitDelay { get; }

        // PORTED_RVA: 0x466af90
        public float JumpProgressForStartJumpAnimation { get; }

        // PORTED_RVA: 0x466af98
        public string JumpAnimation { get; }

        // PORTED_RVA: 0x466afa0
        public int JumpAnimationIndex { get; }

        // PORTED_RVA: 0x466afa8
        public float JumpProgressForStartFinishAnimation { get; }

        // PORTED_RVA: 0x466afb0
        public string FinishAnimation { get; }

        // PORTED_RVA: 0x466afb8
        public int FinishAnimationIndex { get; }

        // PORTED_RVA: 0x466afc0
        public int FinishFxIndex { get; }

        // PORTED_RVA: 0x466afc8
        public string FinishSound { get; }

        // PORTED_RVA: 0x466afd0
        public bool ShakeCamera { get; }

        // PORTED_RVA: 0x466afd8
        public float ShakePower { get; }

        // PORTED_RVA: 0x466afe0
        public string OverrideTraceId { get; }

        // PORTED_RVA: 0x466afe8
        public int OverrideTraceIntId { get; }

        // PORTED_RVA: 0x466aff0
        public JumpWeaponAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrepareAnimation = descrNode.GetString("prepare_animation", string.Empty);
            PrepareAnimationIndex = descrNode.GetInt("prepare_animation_index", 0);
            PrepareFxIndex = descrNode.GetInt("prepare_fx_index", -1);
            PrepareSound = descrNode.GetString("prepare_sound", string.Empty);
            PrepareToJumpTransitAnimation = descrNode.GetString("prepare_to_jump_transit_animation", string.Empty);
            PrepareToJumpTransitAnimationIndex = descrNode.GetInt("prepare_to_jump_transit_animation_index", 0);
            PrepareToJumpTransitDelay = descrNode.GetFloat("prepare_to_jump_transit_delay");
            JumpProgressForStartJumpAnimation = descrNode.GetFloat("jump_progress_for_start_jump_animation");
            JumpAnimation = descrNode.GetString("jump_animation", string.Empty);
            JumpAnimationIndex = descrNode.GetInt("jump_animation_index", 0);
            JumpProgressForStartFinishAnimation = descrNode.GetFloat("jump_progress_for_start_finish_animation", 1f);
            FinishAnimation = descrNode.GetString("finish_animation", string.Empty);
            FinishAnimationIndex = descrNode.GetInt("finish_animation_index", 0);
            FinishFxIndex = descrNode.GetInt("finish_fx_index", -1);
            FinishSound = descrNode.GetString("finish_sound", string.Empty);
            ShakeCamera = descrNode.GetBool("shake_camera", false);
            ShakePower = descrNode.GetFloat("shake_power", 3f);
            OverrideTraceId = descrNode.GetString("override_trace_id", string.Empty);
            OverrideTraceIntId = HashCode.Combine(OverrideTraceId);
        }
    }
}
