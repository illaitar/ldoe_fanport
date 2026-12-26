// PORTED_CLASS: Assets.Core.Manager.Audio.SoundSource
using System;
using Assets.Core.Models.Audio;
using Client.Models.References;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Core.Manager.Audio
{
    public class SoundSource : MonoBehaviour, ISoundSource
    {
        [SerializeField]
        private AudioSource _audioSource;
        [SerializeField]
        private Transform _soundTransform;
        private Transform _followTarget;
        private int _maxTimeSamples;
        private bool _isOver;
        private bool _isSpatial;

        // PORTED_RVA: 0x58be808
        public bool IsOver => _isOver;

        // PORTED_RVA: 0x58be810
        public bool IsAlive => _audioSource != null;

        // PORTED_RVA: 0x58be870
        public float Time => _audioSource != null ? _audioSource.time : 0f;

        // PORTED_RVA: 0x58be8f8
        public void Prepare(AudioView viewDescription, AudioContext audioContext, Transform followTarget, float volume)
        {
            _isOver = false;
            _maxTimeSamples = 0;
            _followTarget = followTarget;
            UpdatePosition();
            float spatialBlend = _isSpatial ? 1f : 0f;
            AnimationCurve curve = viewDescription.IsLoud ? audioContext.LoudAnimationCurve : audioContext.QuietAnimationCurve;
            float maxDistance = viewDescription.IsLoud ? audioContext.LoudMaxDistance : audioContext.QuietMaxDistance;
            if (!string.IsNullOrEmpty(viewDescription.VolumeCurve))
            {
                curve = References.Instance.CurveReferences.GetByKey(viewDescription.VolumeCurve);
                if (viewDescription.CustomMaxDistance != -1)
                {
                    maxDistance = viewDescription.CustomMaxDistance;
                }
            }
            if (viewDescription.SpacialBlend > -0.01f)
            {
                spatialBlend = viewDescription.SpacialBlend;
            }
            gameObject.name = viewDescription.Id;
            SetEnable(true);
            SetLoop(viewDescription.Loop);
            SetOutputAudioMixerGroup(audioContext.OutputAudioMixerGroup);
            SetRolloffMode(AudioRolloffMode.Custom);
            SetSpatialBlend(spatialBlend);
            SetMaxDistance(maxDistance);
            SetCustomCurve(AudioSourceCurveType.CustomRolloff, curve);
            SetDopplerLevel(0f);
            SetVolume(volume);
        }

        // PORTED_RVA: 0x58bec90
        private void Update()
        {
            UpdatePosition();
            int timeSamples = _audioSource.timeSamples;
            if (timeSamples < _maxTimeSamples)
            {
                _isOver = true;
            }
            else
            {
                _maxTimeSamples = timeSamples;
            }
        }

        // PORTED_RVA: 0x58beae4
        private void UpdatePosition()
        {
            if (_followTarget != null)
            {
                _soundTransform.position = _followTarget.position;
                _isSpatial = true;
            }
        }

        // PORTED_RVA: 0x58bed00
        public void Play()
        {
            _isOver = false;
            _audioSource.Play();
        }

        // PORTED_RVA: 0x58bed20
        public void Stop()
        {
            _audioSource.Stop();
            _maxTimeSamples = 0;
            _isOver = true;
            _audioSource.clip = null;
        }

        // PORTED_RVA: 0x58beb70
        public void SetEnable(bool value)
        {
            if (_audioSource.enabled != value)
            {
                _audioSource.enabled = value;
            }
        }

        // PORTED_RVA: 0x58bed60
        public void SetMute(bool value)
        {
            if (_audioSource.mute != value)
            {
                _audioSource.mute = value;
            }
        }

        // PORTED_RVA: 0x58bec78
        public void SetVolume(float value)
        {
            _audioSource.volume = value;
        }

        // PORTED_RVA: 0x58bedbc
        public void SetPitch(float value)
        {
            if (Math.Abs(_audioSource.pitch - value) > 0.001f)
            {
                _audioSource.pitch = value;
            }
        }

        // PORTED_RVA: 0x58bee64
        public float GetPitch()
        {
            return _audioSource.pitch;
        }

        // PORTED_RVA: 0x58bee7c
        public void SetPlayBackPosition(float rewindValue)
        {
            if (rewindValue < _audioSource.clip.length)
            {
                _audioSource.time = rewindValue;
            }
        }

        // PORTED_RVA: 0x58becd4
        public void SetPosition(Vector3 value)
        {
            _soundTransform.position = value;
            _isSpatial = true;
        }

        // PORTED_RVA: 0x58bebcc
        public void SetLoop(bool value)
        {
            _audioSource.loop = value;
        }

        // PORTED_RVA: 0x58bebe8
        public void SetOutputAudioMixerGroup(AudioMixerGroup value)
        {
            _audioSource.outputAudioMixerGroup = value;
        }

        // PORTED_RVA: 0x58beedc
        public void SetClip(AudioClip value)
        {
            _audioSource.clip = value;
        }

        // PORTED_RVA: 0x58bec30
        public void SetMaxDistance(float value)
        {
            _audioSource.maxDistance = value;
        }

        // PORTED_RVA: 0x58bec48
        public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
        {
            _audioSource.SetCustomCurve(type, curve);
        }

        // PORTED_RVA: 0x58bec60
        public void SetDopplerLevel(float value)
        {
            _audioSource.dopplerLevel = value;
        }

        // PORTED_RVA: 0x58bec00
        public void SetRolloffMode(AudioRolloffMode value)
        {
            _audioSource.rolloffMode = value;
        }

        // PORTED_RVA: 0x58bec18
        public void SetSpatialBlend(float value)
        {
            _audioSource.spatialBlend = value;
        }

        // PORTED_RVA: 0x58beef4
        public void SetToDefault()
        {
            SetPitch(1f);
            _isSpatial = false;
        }

        // PORTED_RVA: 0x58bef10
        public void Dispose()
        {
            Stop();
            SetEnable(false);
            _followTarget = null;
        }

        // PORTED_RVA: 0x58bef3c
        public SoundSource()
        {
        }
    }
}
