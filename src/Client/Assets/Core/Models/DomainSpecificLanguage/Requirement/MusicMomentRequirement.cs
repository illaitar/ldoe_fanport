// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MusicMomentRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MusicMomentRequirement : Requirement
    {
        private string _musicId;
        private float _musicOffset;
        private float _threshold;

        // PORTED_RVA: 0x476acec
        public MusicMomentRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _musicId = descrNode.GetString("music_id", "");
            _musicOffset = descrNode.GetFloat("music_offset", 0f);
            _threshold = descrNode.GetFloat("threshold", 0.05f);
        }

        // PORTED_RVA: 0x476ae04
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            AudioCollection musicCollection = GameManager.Instance.SoundManager.MusicCollection;
            if (musicCollection.IsContains(_musicId))
            {
                float time = musicCollection.GetSoundController(_musicId).Time;
                if (Math.Abs(_musicOffset - time) < _threshold)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
