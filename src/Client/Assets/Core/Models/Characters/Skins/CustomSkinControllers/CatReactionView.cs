// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.CatReactionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class CatReactionView
    {
        private readonly int _animationTrigger;
        private readonly List<string> _sounds;
        private ISoundUnit _soundUnit;

        // PORTED_RVA: 0x5e58618
        public string Id { get; }

        // PORTED_RVA: 0x5e57f8c
        public CatReactionView(string reactionId, string animationTrigger, List<string> sounds)
        {
            Id = reactionId;
            _animationTrigger = Animator.StringToHash(animationTrigger);
            _sounds = sounds;
        }

        // PORTED_RVA: 0x5e581d0
        public void Play(SoundManager soundManager, Animator animator, Transform transform)
        {
            animator.SetTrigger(_animationTrigger);
            if (_sounds.Count > 0)
            {
                string sound = _sounds[Random.Range(0, _sounds.Count)];
                _soundUnit = soundManager.PlaySound(sound, transform);
            }
        }

        // PORTED_RVA: 0x5e5811c
        public void Stop()
        {
            _soundUnit?.Stop(0.2f);
        }
    }
}
