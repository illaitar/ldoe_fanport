// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PushCharacterLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PushCharacterLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466cc14
        // PORTED_RVA: 0x466cc1c
        public bool RunAnimation { get; private set; }

        // PORTED_RVA: 0x466cc24
        // PORTED_RVA: 0x466cc2c
        public string Animation { get; private set; }

        // PORTED_RVA: 0x466cc34
        // PORTED_RVA: 0x466cc3c
        public int AnimationIndex { get; private set; }

        // PORTED_RVA: 0x466cc44
        // PORTED_RVA: 0x466cc4c
        public string Sound { get; private set; }

        // PORTED_RVA: 0x466cc54
        // PORTED_RVA: 0x466cc5c
        public int Fx { get; private set; }

        // PORTED_RVA: 0x466cc64
        public PushCharacterLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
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
