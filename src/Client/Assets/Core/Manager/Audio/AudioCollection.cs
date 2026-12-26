// PORTED_CLASS: Assets.Core.Manager.Audio.AudioCollection
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Models.Audio;
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class AudioCollection
    {
        private readonly AudioContext _audioContext;
        private readonly HashSet<ISoundController> _controllers = new HashSet<ISoundController>();
        private readonly LinkedList<ISoundController> _audioToRemove = new LinkedList<ISoundController>();
        private readonly Dictionary<string, int> _currentFrameSounds = new Dictionary<string, int>();
        private readonly Dictionary<SoundPriority, int> _priorityLimits;
        private readonly Dictionary<SoundPriority, int> _priorityCount = new Dictionary<SoundPriority, int>
        {
            [SoundPriority.Important] = 0,
            [SoundPriority.Unimportant] = 0,
            [SoundPriority.Least] = 0
        };
        private readonly BundleLoader _audioLoader;
        private readonly AudioVolume _audioVolume;

        // PORTED_RVA: 0x58ba3d8
        public bool IsMute { get; private set; }

        // PORTED_RVA: 0x58ba3e8
        public AudioCollection(AudioContext audioContext, bool isMute, Dictionary<SoundPriority, int> priorityLimits, BundleLoader loader)
        {
            _audioContext = audioContext;
            _priorityLimits = priorityLimits;
            _audioLoader = loader;
            _audioVolume = new AudioVolume();
            SetMute(isMute);
        }

        // PORTED_RVA: 0x58ba820
        public ISoundController PlayAudio(string soundName, Transform followTarget, bool immediate, float fadeTime, SoundPriority priority)
        {
            AudioView audioView = _audioContext.AudioViews[soundName];
            if (!CheckPriorityLimit(priority))
            {
                return null;
            }
            if (!audioView.CheckPlay())
            {
                return null;
            }
            if (!CheckFrameLimit(audioView))
            {
                return null;
            }
            SoundController soundController = new SoundController(audioView, followTarget, _audioContext, IsMute, immediate, fadeTime, priority, _audioLoader, _audioVolume.GetCurrentVolume());
            AddController(soundController);
            AddToFrameSounds(soundName);
            return soundController;
        }

        // PORTED_RVA: 0x58baee0
        public ISoundController PlayAudio(string soundName, Vector3 position, bool immediate, float fadeTime, SoundPriority priority)
        {
            AudioView audioView = _audioContext.AudioViews[soundName];
            if (!CheckPriorityLimit(priority))
            {
                return null;
            }
            if (!audioView.CheckPlay())
            {
                return null;
            }
            if (!CheckFrameLimit(audioView))
            {
                return null;
            }
            SoundController soundController = new SoundController(audioView, position, _audioContext, IsMute, immediate, fadeTime, priority, _audioLoader, _audioVolume.GetCurrentVolume());
            AddController(soundController);
            AddToFrameSounds(soundName);
            return soundController;
        }

        // PORTED_RVA: 0x58bae24
        private void AddToFrameSounds(string soundName)
        {
            if (!_currentFrameSounds.ContainsKey(soundName))
            {
                _currentFrameSounds[soundName] = 1;
            }
            else
            {
                _currentFrameSounds[soundName] = _currentFrameSounds[soundName] + 1;
            }
        }

        // PORTED_RVA: 0x58baa50
        private bool CheckFrameLimit(AudioView viewDescription)
        {
            if (_currentFrameSounds.TryGetValue(viewDescription.Id, out int value))
            {
                return value < viewDescription.FrameLimit;
            }
            return true;
        }

        // PORTED_RVA: 0x58bacf8
        private void AddController(ISoundController controller)
        {
            _priorityCount[controller.Priority] = _priorityCount[controller.Priority] + 1;
            _controllers.Add(controller);
        }

        // PORTED_RVA: 0x58bb2b8
        private void RemoveController(ISoundController controller)
        {
            _priorityCount[controller.Priority] = _priorityCount[controller.Priority] - 1;
            _controllers.Remove(controller);
        }

        // PORTED_RVA: 0x58ba9d0
        private bool CheckPriorityLimit(SoundPriority priority)
        {
            return _priorityCount[priority] < _priorityLimits[priority];
        }

        // PORTED_RVA: 0x58bb3e4
        public void Update()
        {
            _audioToRemove.Clear();
            foreach (ISoundController controller in _controllers)
            {
                if (controller.IsReadyToStop)
                {
                    _audioToRemove.AddLast(controller);
                }
                else
                {
                    controller.Update(Time.deltaTime);
                }
            }
            foreach (ISoundController item in _audioToRemove)
            {
                item.Dispose();
                RemoveController(item);
            }
            _audioToRemove.Clear();
            _currentFrameSounds.Clear();
        }

        // PORTED_RVA: 0x58bb81c
        public void Stop(string audioId, float fadeTimeSeconds = 0f)
        {
            foreach (ISoundController controller in _controllers)
            {
                if (controller.SoundClipId == audioId)
                {
                    controller.Stop(fadeTimeSeconds);
                }
            }
        }

        // PORTED_RVA: 0x58bba54
        public void StopAll(float fadeTimeSeconds = 0f)
        {
            foreach (ISoundController controller in _controllers)
            {
                controller.Stop(fadeTimeSeconds);
            }
        }

        // PORTED_RVA: 0x58ba660
        public void SetMute(bool value)
        {
            IsMute = value;
            foreach (ISoundController controller in _controllers)
            {
                controller.SetMute(IsMute);
            }
        }

        // PORTED_RVA: 0x58bbc04
        public IEnumerator SetMuteFading(bool value, float fadeTime, float targetVolume)
        {
            SetVolume(targetVolume, fadeTime, false);
            if (!value)
            {
                SetMute(false);
                yield break;
            }
            while (fadeTime > 0f)
            {
                fadeTime -= Time.deltaTime;
                yield return null;
            }
            SetMute(true);
        }

        // PORTED_RVA: 0x58bbcc0
        public void SetVolume(float volume, float fadeTime, bool isPersistentChange, Func<ISoundController, bool> predicate = default)
        {
            if (isPersistentChange)
            {
                _audioVolume.SetPersistentVolume(volume);
            }
            else
            {
                _audioVolume.SetOverrideVolume(volume);
            }
            IEnumerable<ISoundController> enumerable = predicate != null ? _controllers.Where(predicate) : _controllers;
            foreach (ISoundController item in enumerable)
            {
                item.SetVolumeFading(_audioVolume.GetCurrentVolume(), fadeTime);
            }
        }

        // PORTED_RVA: 0x58bc134
        public float GetVolume()
        {
            return _audioVolume.GetCurrentVolume();
        }

        // PORTED_RVA: 0x58bc148
        public float GetPersistentVolume()
        {
            return _audioVolume.GetPersistentVolume();
        }

        // PORTED_RVA: 0x58bc160
        public bool IsContains(string soundClip)
        {
            return _controllers.Any(controller => controller.SoundClipId == soundClip);
        }

        // PORTED_RVA: 0x58bc250
        public ISoundController GetSoundController(string soundClip)
        {
            return _controllers.FirstOrDefault(controller => controller.SoundClipId == soundClip);
        }

        // PORTED_RVA: 0x58bc340
        public void Dispose()
        {
            StopAll();
            foreach (ISoundController controller in _controllers)
            {
                controller.Dispose();
            }
            _controllers.Clear();
            _audioToRemove.Clear();
            _currentFrameSounds.Clear();
            foreach (SoundPriority key in _priorityCount.Keys)
            {
                _priorityCount[key] = 0;
            }
        }
    }
}
