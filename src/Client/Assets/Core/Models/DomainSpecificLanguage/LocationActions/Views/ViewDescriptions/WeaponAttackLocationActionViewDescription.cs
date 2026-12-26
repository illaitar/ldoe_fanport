// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.WeaponAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class WeaponAttackLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466f3e0
        public bool Kamikaze { get; }

        // PORTED_RVA: 0x466f3e8
        public bool IsAnimateAfterDelay { get; }

        // PORTED_RVA: 0x466f3f0
        public bool UseAttackSplashSfx { get; }

        // PORTED_RVA: 0x466f3f8
        public string EffectSfx { get; }

        // PORTED_RVA: 0x466f400
        public string StartSfx { get; }

        // PORTED_RVA: 0x466f408
        public Vector3 EffectSfxOffset { get; }

        // PORTED_RVA: 0x466f414
        public Vector3 EffectStartSfxOffset { get; }

        // PORTED_RVA: 0x466f420
        public Vector3 EffectSfxRotation { get; }

        // PORTED_RVA: 0x466f42c
        public Vector3 EffectStartSfxRotation { get; }

        // PORTED_RVA: 0x466f438
        public bool UseStartEffectRotation { get; }

        // PORTED_RVA: 0x466f440
        public bool UseEffectRotation { get; }

        // PORTED_RVA: 0x466f448
        public bool HideTelegraphs { get; }

        // PORTED_RVA: 0x466f450
        public string AreaPrefabId { get; }

        // PORTED_RVA: 0x466f458
        public Color AreaColor { get; }

        // PORTED_RVA: 0x466f464
        public IDictionary<string, object> SfxMap { get; }

        // PORTED_RVA: 0x46694bc
        public WeaponAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Kamikaze = descrNode.GetBool("kamikaze");
            UseAttackSplashSfx = descrNode.GetBool("use_attack_splash_sfx", true);
            StartSfx = descrNode.GetString("start_sfx", string.Empty);
            EffectStartSfxOffset = descrNode.GetVector3("effect_start_sfx_offset");
            EffectStartSfxRotation = descrNode.GetVector3("effect_start_sfx_rotation");
            UseStartEffectRotation = descrNode.GetBool("use_start_effect_rotation");
            EffectSfx = descrNode.GetString("effect_sfx", string.Empty);
            EffectSfxOffset = descrNode.GetVector3("effect_sfx_offset");
            EffectSfxRotation = descrNode.GetVector3("effect_sfx_rotation");
            UseEffectRotation = descrNode.GetBool("use_effect_rotation");
            AreaPrefabId = descrNode.GetString("area_prefab_id", "arrow_direction_skill");
            AreaColor = descrNode.GetColor("area_color");
            IsAnimateAfterDelay = descrNode.GetBool("is_animate_after_delay");
            HideTelegraphs = descrNode.GetBool("hide_telegraphs");
            SfxMap = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("sfx_map"));
        }

        // PORTED_RVA: 0x466f46c
        private void DebugAddressables()
        {
        }
    }
}
