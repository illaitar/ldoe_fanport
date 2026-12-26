// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.NpcMultipleThrowItemsLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class NpcMultipleThrowItemsLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466b9d8
        public bool HideTelegraphs { get; }

        // PORTED_RVA: 0x466b9e0
        public string AreaPrefabId { get; }

        // PORTED_RVA: 0x466b9e8
        public string Animation { get; }

        // PORTED_RVA: 0x466b9f0
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x466b9f8
        public string EffectPath { get; }

        // PORTED_RVA: 0x466ba00
        public bool UseAttackSplashSfx { get; }

        // PORTED_RVA: 0x466ba08
        public List<string> AttackStartSounds { get; }

        // PORTED_RVA: 0x466ba10
        public List<string> LandingSounds { get; }

        // PORTED_RVA: 0x466ba18
        public NpcMultipleThrowItemsLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HideTelegraphs = descrNode.GetBool("hide_telegraphs");
            AreaPrefabId = descrNode.GetString("area_prefab_id", string.Empty);
            Animation = descrNode.GetString("animation", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            EffectPath = descrNode.GetString("effect_path", string.Empty);
            UseAttackSplashSfx = descrNode.GetBool("use_attack_splash_sfx");
            AttackStartSounds = descrNode.GetStringList("attack_start_sounds");
            LandingSounds = descrNode.GetStringList("landing_sounds");
        }

        // PORTED_RVA: 0x466bc2c
        public bool TryGetRandomAttackStartSound(out string sound)
        {
            return TryGetRandomSound(AttackStartSounds, out sound);
        }

        // PORTED_RVA: 0x466bdfc
        public bool TryGetRandomLandingSound(out string sound)
        {
            return TryGetRandomSound(LandingSounds, out sound);
        }

        // PORTED_RVA: 0x466bc34
        private static bool TryGetRandomSound(IReadOnlyList<string> sounds, out string sound)
        {
            if (sounds.Count == 0)
            {
                sound = null;
                return false;
            }
            sound = sounds[Random.Range(0, sounds.Count)];
            return !string.IsNullOrEmpty(sound);
        }
    }
}
