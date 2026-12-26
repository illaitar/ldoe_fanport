// PORTED_CLASS: Assets.Core.Any.Sound.SoundPlayerController
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Any.Sound
{
    public class SoundPlayerController : SoundPlayerControllerBase
    {
        // PORTED_RVA: 0x5340640
        protected override ISoundUnit GetPlaySound(string soundId, Transform followTransform, float fadeTime)
        {
            return _soundManager.PlaySound(soundId, followTransform, false, fadeTime, SoundPriority.Important);
        }

        // PORTED_RVA: 0x5340714
        public SoundPlayerController()
        {
        }
    }
}
