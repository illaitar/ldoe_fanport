// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.StunCharacterLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class StunCharacterLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466e86c
        public bool RunAnimation { get; }

        // PORTED_RVA: 0x466e874
        public string Animation { get; }

        // PORTED_RVA: 0x466e87c
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x466e884
        public string Sound { get; }

        // PORTED_RVA: 0x466e88c
        public int Fx { get; }

        // PORTED_RVA: 0x466e894
        public StunCharacterLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RunAnimation = descrNode.GetBool("run_animation");
            if (RunAnimation)
            {
                Animation = descrNode.GetString("animation", string.Empty);
                AnimationIndex = descrNode.GetInt("animation_index", 0);
                Sound = descrNode.GetString("sound", string.Empty);
                Fx = descrNode.GetInt("fx", 0);
            }
        }
    }
}
