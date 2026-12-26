// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PlayerDamageAreaLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PlayerDamageAreaLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466c864
        public string EffectPath { get; }

        // PORTED_RVA: 0x466c86c
        public float Height { get; }

        // PORTED_RVA: 0x466c874
        public int Animation { get; }

        // PORTED_RVA: 0x466c87c
        public string Sound { get; }

        // PORTED_RVA: 0x466c884
        public Vector3 EffectOffset { get; }

        // PORTED_RVA: 0x466c890
        public PlayerDamageAreaLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectPath = descrNode.GetString("effect_path", string.Empty);
            Height = descrNode.GetFloat("height");
            Animation = descrNode.GetInt("animation", 0);
            Sound = descrNode.GetString("sound", string.Empty);
            EffectOffset = descrNode.GetVector3("effect_offset");
        }

        // PORTED_RVA: 0x466ca0c
        private void DebugAddressables()
        {
        }
    }
}
