// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AnimationCutsceneResponseDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class AnimationCutsceneResponseDescription : TypedDescription, ICutsceneResponseDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x46699d4
        public string Animation { get; }

        // PORTED_RVA: 0x46699dc
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x46699e4
        public string Sound { get; }

        // PORTED_RVA: 0x46699ec
        public int Fx { get; }

        // PORTED_RVA: 0x46699f4
        public AnimationCutsceneResponseDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Animation = descrNode.GetString("animation", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            Sound = descrNode.GetString("sound", string.Empty);
            Fx = descrNode.GetInt("fx", 0);
        }

        // PORTED_RVA: 0x4669b3c
        public void Do(CharacterModel character)
        {
            character.CallAnimation(Animation, AnimationIndex, Sound, Fx);
        }

        // PORTED_RVA: 0x4669b68
        public void Undo(CharacterModel character)
        {
            character.CallAnimationStop();
        }
    }
}
