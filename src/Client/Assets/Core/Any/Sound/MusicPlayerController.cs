// PORTED_CLASS: Assets.Core.Any.Sound.MusicPlayerController
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Any.Sound
{
    public class MusicPlayerController : SoundPlayerControllerBase
    {
        // PORTED_RVA: 0x534055c
        protected override ISoundUnit GetPlaySound(string soundId, Transform followTransform, float fadeTime)
        {
            return _soundManager.PlayMusic(soundId, followTransform, false, fadeTime, SoundPriority.Important);
        }

        // PORTED_RVA: 0x5340630
        public MusicPlayerController()
        {
        }
    }
}
