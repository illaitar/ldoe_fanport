// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CharacterAnimationLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class CharacterAnimationLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668c5c
        public bool RunAnimation { get; }

        // PORTED_RVA: 0x4668c64
        public string Animation { get; }

        // PORTED_RVA: 0x4668c6c
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x4668c74
        public string Sound { get; }

        // PORTED_RVA: 0x4668c7c
        public int Fx { get; }

        // PORTED_RVA: 0x4668c84
        public bool ForceStopActionStance { get; }

        // PORTED_RVA: 0x4668c8c
        public CharacterAnimationLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RunAnimation = descrNode.GetBool("run_animation");
            if (RunAnimation)
            {
                Animation = descrNode.GetString("animation", string.Empty);
                AnimationIndex = descrNode.GetInt("animation_index", 0);
                Sound = descrNode.GetString("sound", string.Empty);
                Fx = descrNode.GetInt("fx", -1);
                ForceStopActionStance = descrNode.GetBool("force_stop_action_stance");
            }
        }
    }
}
