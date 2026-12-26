// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.AnimationEffectViewDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public class AnimationEffectViewDescription : EffectViewDescription
    {
        // PORTED_RVA: 0x5df88c8
        public string Animation { get; }

        // PORTED_RVA: 0x5df88d0
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x5df88d8
        public ILabel Sound { get; }

        // PORTED_RVA: 0x5df88e0
        public int Fx { get; }

        // PORTED_RVA: 0x5df88e8
        public bool SetActionStopTrigger { get; }

        // PORTED_RVA: 0x5df88f0
        public bool UpdateWeaponView { get; }

        // PORTED_RVA: 0x5df88f8
        public AnimationEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Animation = descrNode.GetString("animation", "");
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            Sound = BuildTypedDescription<ILabel>(descrNode.GetValue("sound", ""));
            Fx = descrNode.GetInt("fx", 0);
            SetActionStopTrigger = descrNode.GetBool("set_action_stop_trigger", false);
            UpdateWeaponView = descrNode.GetBool("update_weapon_view", false);
        }
    }
}
