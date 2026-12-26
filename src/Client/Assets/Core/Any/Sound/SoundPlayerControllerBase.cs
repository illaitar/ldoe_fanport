// PORTED_CLASS: Assets.Core.Any.Sound.SoundPlayerControllerBase
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Any.Sound
{
    public abstract class SoundPlayerControllerBase : MonoBehaviour
    {
        [SerializeField]
        private string _soundId;
        [SerializeField]
        private Transform _followTransform;
        [SerializeField]
        private float _fadeTime;
        [SerializeField]
        private List<SoundPlayerTriggerController> _mutteSoundTriggers;
        private ISoundPlayerModificator _soundMuteModificator;
        private bool _inited;
        private ISoundUnit _sound;
        protected ISoundManager _soundManager;

        // PORTED_RVA: 0x534071c
        private void OnEnable()
        {
            ReStartSound();
        }

        // PORTED_RVA: 0x534074c
        public void Init(ISoundManager soundManager)
        {
            _soundManager = soundManager;
            _inited = true;
        }

        // PORTED_RVA: 0x5340734
        private void ReStartSound()
        {
            StopSound();
            StartSound();
        }

        // PORTED_RVA: 0x5340824
        public void StartSound()
        {
            if (!_inited)
            {
                return;
            }

            _sound = GetPlaySound(_soundId, _followTransform, _fadeTime);
            _soundMuteModificator = new SoundPlayerMuteModificator(_sound, _fadeTime);
            Attach(_soundMuteModificator);
        }

        protected abstract ISoundUnit GetPlaySound(string soundId, Transform followTransform, float fadeTime);

        // PORTED_RVA: 0x534075c
        public void StopSound()
        {
            if (_sound == null)
            {
                return;
            }

            _sound.Stop(_fadeTime);
            Detach();
        }

        // PORTED_RVA: 0x5340bb4
        private void OnDisable()
        {
            StopSound();
        }

        // PORTED_RVA: 0x5340940
        private void Attach(ISoundPlayerModificator modificator)
        {
            foreach (SoundPlayerTriggerController trigger in _mutteSoundTriggers)
            {
                trigger.Attach(modificator);
            }
        }

        // PORTED_RVA: 0x5340a80
        private void Detach()
        {
            foreach (SoundPlayerTriggerController trigger in _mutteSoundTriggers)
            {
                trigger.Detach();
            }
        }

        // PORTED_RVA: 0x5340bc4
        public void Dispose()
        {
            StopSound();
            Detach();
        }

        // PORTED_RVA: 0x5340638
        protected SoundPlayerControllerBase()
        {
        }
    }
}
