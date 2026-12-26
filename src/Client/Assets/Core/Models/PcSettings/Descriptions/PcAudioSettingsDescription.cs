// PORTED_CLASS: Assets.Core.Models.PcSettings.Descriptions.PcAudioSettingsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PcSettings.Descriptions
{
    public class PcAudioSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cbe550
        public float DefaultSoundVolume { get; }

        // PORTED_RVA: 0x5cbe558
        public float DefaultMusicVolume { get; }

        // PORTED_RVA: 0x5cbe560
        public PcAudioSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DefaultSoundVolume = descrNode.GetFloat("default_sound_volume", 0f);
            DefaultMusicVolume = descrNode.GetFloat("default_music_volume", 0f);
        }
    }
}
