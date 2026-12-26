// PORTED_CLASS: Assets.Core.Manager.ModelViews.SoundModelView
using System;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class SoundModelView
    {
        // PORTED_RVA: 0x584d244
        // PORTED_RVA: 0x584d2f4
        public event Action<string, Vector3> SoundStartedAtPoint;

        // PORTED_RVA: 0x584d3a4
        // PORTED_RVA: 0x584d454
        public event Action<string> SoundStarted;

        // PORTED_RVA: 0x584d504
        // PORTED_RVA: 0x584d5b4
        public event Action<string, float> SoundStopped;

        // PORTED_RVA: 0x584d664
        // PORTED_RVA: 0x584d714
        public event Action<string, float> MusicStopped;

        // PORTED_RVA: 0x584d7c4
        public void StopSound(string soundId, float fadeTimeSeconds)
        {
            SoundStopped?.Invoke(soundId, fadeTimeSeconds);
        }

        // PORTED_RVA: 0x584d7e0
        public void StopMusic(string musicId, float fadeTimeSeconds)
        {
            MusicStopped?.Invoke(musicId, fadeTimeSeconds);
        }

        // PORTED_RVA: 0x584d7fc
        public void StartSound(string soundId)
        {
            SoundStarted?.Invoke(soundId);
        }

        // PORTED_RVA: 0x584d818
        public void StartSoundAtPoint(string soundId, Vector3 position)
        {
            SoundStartedAtPoint?.Invoke(soundId, position);
        }

        // PORTED_RVA: 0x584d834
        public SoundModelView()
        {
        }
    }
}
