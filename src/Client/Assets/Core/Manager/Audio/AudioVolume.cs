// PORTED_CLASS: Assets.Core.Manager.Audio.AudioVolume
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class AudioVolume
    {
        private float _persistentVolume = 1f;
        private float? _overrideVolume;

        // PORTED_RVA: 0x58baadc
        public float GetCurrentVolume()
        {
            return _overrideVolume ?? _persistentVolume;
        }

        // PORTED_RVA: 0x58bd934
        public float GetPersistentVolume()
        {
            return _persistentVolume;
        }

        // PORTED_RVA: 0x58bc08c
        public void SetPersistentVolume(float value)
        {
            float previousPersistentVolume = _persistentVolume;
            _persistentVolume = Mathf.Clamp01(value);
            AdjustOverrideVolume(previousPersistentVolume, value, _overrideVolume);
        }

        // PORTED_RVA: 0x58bc0b8
        public void SetOverrideVolume(float value)
        {
            _overrideVolume = Mathf.Clamp(value, 0f, _persistentVolume);
        }

        // PORTED_RVA: 0x58bd93c
        private void AdjustOverrideVolume(float previousPersistentVolume, float newPersistentVolume, float? overrideVolume)
        {
            if (overrideVolume.HasValue)
            {
                float num = (newPersistentVolume - previousPersistentVolume) / (previousPersistentVolume > 0f ? previousPersistentVolume : 1f);
                if (overrideVolume > 0f)
                {
                    num *= overrideVolume.Value;
                }
                SetOverrideVolume(overrideVolume.Value + num);
            }
        }

        // PORTED_RVA: 0x58ba650
        public AudioVolume()
        {
        }
    }
}
