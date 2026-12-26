// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcViewAudioSettingsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PcViewAudioSettingsDescription : Description
    {
        public float SoundFadeTime { get; }
        public float MusicFadeTime { get; }

        // PORTED_RVA: 0x4f02ff4
        public PcViewAudioSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SoundFadeTime = descrNode.GetFloat("on_change_sound_fade_time", 0f);
            MusicFadeTime = descrNode.GetFloat("on_change_music_fade_time", 0f);
        }
    }
}
