// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ImpactAreaLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ImpactAreaLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466adb8
        public string EffectPath { get; }

        // PORTED_RVA: 0x466adc0
        public float AdditionalHeight { get; }

        // PORTED_RVA: 0x466adc8
        public string Animation { get; }

        // PORTED_RVA: 0x466add0
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x466add8
        public string Sound { get; }

        // PORTED_RVA: 0x466ade0
        public ImpactAreaLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectPath = descrNode.GetString("effect_path", string.Empty);
            AdditionalHeight = descrNode.GetFloat("additional_height");
            Animation = descrNode.GetString("animation", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            Sound = descrNode.GetString("sound", string.Empty);
        }
    }
}
