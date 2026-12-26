// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.WeaponAnimationEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class WeaponAnimationEffectViewDescription : EffectViewDescription
    {
        // PORTED_RVA: 0x5df9098
        // PORTED_RVA: 0x5df90a0
        public string WeaponAnimationStartTrigger { get; private set; }

        // PORTED_RVA: 0x5df90a8
        // PORTED_RVA: 0x5df90b0
        public string WeaponAnimationEndTrigger { get; private set; }

        // PORTED_RVA: 0x5df90b8
        public WeaponAnimationEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WeaponAnimationStartTrigger = descrNode.GetString("weapon_animation_start_trigger", "");
            WeaponAnimationEndTrigger = descrNode.GetString("weapon_animation_end_trigger", "");
        }
    }
}
