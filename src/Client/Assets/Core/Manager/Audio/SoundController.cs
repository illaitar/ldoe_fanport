// PORTED_CLASS: Assets.Core.Manager.Audio.SoundController
using System;
using Assets.Core.Any.Addressable;
using Assets.Core.Models.Audio;
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class SoundController : ISoundController, ISoundUnit
    {
        private readonly AudioView _viewDescription;
        private readonly Transform _followTarget;
        private readonly AudioContext _audioContext;
        private readonly SoundPriority _priority;
        private readonly AudioSourceView _sourceView;
        private readonly ISoundSource _soundSource;
        private bool _isStoped;
        private double _time;
        private float _fadeTime;
        private float _fadeSpeed;
        private float _volume = 1f;
        private readonly AudioLoader _loader;
        private bool _isLoaded;
        private SoundSource _soundSourceCache;

        // PORTED_RVA: 0x58bda10
        public string SoundClipId => _viewDescription.Id;

        // PORTED_RVA: 0x58bda28
        public double Length => _viewDescription.Length;

        // PORTED_RVA: 0x58bda40
        public float Time => _soundSource.Time;

        // PORTED_RVA: 0x58bdae4
        public bool IsLoaded => _isLoaded;

        // PORTED_RVA: 0x58be31c
        public bool IsReadyToStop => _isLoaded && (CheckFadeOut() || CheckLoopTimeEnd() || CheckTimeEnd());

        // PORTED_RVA: 0x58be6d4
        public SoundPriority Priority => _priority;

        // PORTED_RVA: 0x58bab38
        public SoundController(AudioView viewDescription, Transform followTarget, AudioContext audioContext, bool isMute, bool immediate, float fadeTimeSeconds, SoundPriority priority, BundleLoader bundleLoader, float volume)
        {
            _viewDescription = viewDescription;
            _followTarget = followTarget;
            _audioContext = audioContext;
            _priority = priority;
            _sourceView = _audioContext.Pool.Get();
            _soundSourceCache = _sourceView.GetComponent<SoundSource>();
            _soundSource = _sourceView.SoundSource;
            _viewDescription.Play();
            SetMute(isMute);
            Prepare(Mathf.Max(fadeTimeSeconds, _viewDescription.FadeIn), volume);
            _loader = new AudioLoader(_viewDescription, bundleLoader);
            LoadClip(immediate);
        }

        // PORTED_RVA: 0x58bb058
        public SoundController(AudioView viewDescription, Vector3 position, AudioContext audioContext, bool isMute, bool immediate, float fadeTimeSeconds, SoundPriority priority, BundleLoader bundleLoader, float volume)
        {
            _viewDescription = viewDescription;
            _followTarget = null;
            _audioContext = audioContext;
            _priority = priority;
            _sourceView = _audioContext.Pool.Get();
            _soundSourceCache = _sourceView.GetComponent<SoundSource>();
            _soundSource = _sourceView.SoundSource;
            _soundSource.SetPosition(position);
            _viewDescription.Play();
            SetMute(isMute);
            Prepare(Mathf.Max(fadeTimeSeconds, _viewDescription.FadeIn), volume);
            _loader = new AudioLoader(_viewDescription, bundleLoader);
            LoadClip(immediate);
        }

        // PORTED_RVA: 0x58bdb98
        private void Prepare(float fadeTimeSeconds, float volume)
        {
            _isLoaded = false;
            _isStoped = false;
            _time = 0.0;
            _fadeTime = fadeTimeSeconds;
            _volume = 0f;
            if (fadeTimeSeconds > 0f)
            {
                _fadeSpeed = volume / fadeTimeSeconds;
            }
            else
            {
                _fadeSpeed = 0f;
                _volume = volume;
            }
            _soundSource.Prepare(_viewDescription, _audioContext, _followTarget, _volume);
        }

        // PORTED_RVA: 0x58bdc9c
        private void LoadClip(bool immediate)
        {
            _isLoaded = false;
            _loader.Loaded += OnLoaded;
            _loader.LoadClip(immediate);
        }

        // PORTED_RVA: 0x58bdd40
        private void OnLoaded(AudioClip clip, string audioId)
        {
            _loader.Loaded -= OnLoaded;
            if (clip == null)
            {
                _isStoped = true;
                _isLoaded = true;
                return;
            }
            if (_soundSource.IsAlive)
            {
                _soundSource.SetClip(clip);
                _soundSource.SetPlayBackPosition(0f);
                _soundSourceCache.enabled = true;
                _soundSource.Play();
            }
            _isLoaded = true;
        }

        // PORTED_RVA: 0x58bdfe4
        public void Stop()
        {
            Stop(0f);
        }

        // PORTED_RVA: 0x58bdfec
        public void Stop(float fadeTimeSeconds)
        {
            if (_isStoped)
            {
                return;
            }
            _isStoped = true;
            _fadeTime = Mathf.Max(fadeTimeSeconds, _viewDescription.FadeOut);
            if (_volume <= 0f)
            {
                _fadeTime = 0f;
            }
            _fadeSpeed = _fadeTime > 0f ? -_volume / _fadeTime : 0f;
        }

        // PORTED_RVA: 0x58be048
        public void Update(float deltaTime)
        {
            if (_isLoaded)
            {
                _time += deltaTime;
                Fade(deltaTime);
            }
        }

        // PORTED_RVA: 0x58be068
        private void Fade(float deltaTime)
        {
            if (Math.Abs(_fadeSpeed) > 0f && _fadeTime > 0f)
            {
                _volume = Mathf.Clamp01(_volume + _fadeSpeed * deltaTime);
                _soundSource.SetVolume(_volume);
                _fadeTime -= deltaTime;
            }
            if (_isStoped && _volume <= 0f)
            {
                _soundSource?.Stop();
                _soundSourceCache.enabled = false;
            }
        }

        // PORTED_RVA: 0x58be234
        public void SetVolumeImmediate(float volume)
        {
            _volume = volume;
            _soundSource.SetVolume(volume);
        }

        // PORTED_RVA: 0x58be2ec
        public void SetVolumeFading(float volume, float fadeTime)
        {
            if (_isStoped)
            {
                return;
            }
            _fadeTime = fadeTime;
            if (fadeTime > 0f)
            {
                _fadeSpeed = (volume - _volume) / fadeTime;
            }
            else
            {
                SetVolumeImmediate(volume);
            }
        }

        // PORTED_RVA: 0x58be49c
        public float GetVolume()
        {
            return _volume;
        }

        // PORTED_RVA: 0x58be4a4
        public void SetPitch(float pitchValue)
        {
            _soundSource?.SetPitch(pitchValue);
        }

        // PORTED_RVA: 0x58be564
        public float GetPitch()
        {
            return _soundSource?.GetPitch() ?? 1f;
        }

        // PORTED_RVA: 0x58be614
        public void SetPlayBackPosition(float rewindValue)
        {
            _soundSource?.SetPlayBackPosition(rewindValue);
        }

        // PORTED_RVA: 0x58be37c
        private bool CheckFadeOut()
        {
            return _isStoped && _fadeTime <= 0f;
        }

        // PORTED_RVA: 0x58be39c
        private bool CheckLoopTimeEnd()
        {
            if (_viewDescription.Length > 0.001)
            {
                return _time > _viewDescription.Length;
            }
            return false;
        }

        // PORTED_RVA: 0x58be3d8
        private bool CheckTimeEnd()
        {
            if (_viewDescription.Loop)
            {
                return false;
            }
            return _soundSource.IsOver;
        }

        // PORTED_RVA: 0x58bdaec
        public void SetMute(bool value)
        {
            _soundSource.SetMute(value);
        }

        // PORTED_RVA: 0x58be6dc
        public void Dispose()
        {
            _isLoaded = false;
            _soundSource.Dispose();
            _loader.Loaded -= OnLoaded;
            _loader.Dispose();
            _audioContext.Pool.Free(_sourceView);
        }
    }
}
