using System;
using System.Collections.Generic;
using Assets.Core.Manager.Audio;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using Utils;

namespace Assets.Core.Manager
{
    public class SoundManager : MonoManagerBase, ISoundManager
    {
        [SerializeField]
        private AudioListener _audioListener;

        [SerializeField]
        private AudioContext _audioContext;

        private GameManager _gameManager;
        private AudioListener _currentAudioListener;
        private readonly List<AudioCollection> _audioCollections = new List<AudioCollection>();
        private Coroutine _fadeMuteRoutine;
        private Coroutine _fadeSoundMuteRoutine;

        public bool IsInited { get; private set; }
        public AudioCollection MusicCollection { get; private set; }
        public AudioCollection SoundCollection { get; private set; }

        public bool IsMute => SoundCollection.IsMute;
        public bool IsMuteBattle => MusicCollection.IsMute;

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            _gameManager = manager;
            IsInited = true;
            _currentAudioListener = _audioListener;

            AudioConfiguration config = AudioSettings.GetConfiguration();
            config.dspBufferSize = 1024;
            AudioSettings.Reset(config);

            _audioContext.Init(_gameManager);

            IDictionary<string, object> soundParams = _gameManager.References.ContentViews["sound_manager"].ParamsNode;

            Dictionary<SoundPriority, int> musicLimits = new Dictionary<SoundPriority, int>
            {
                { SoundPriority.Important, soundParams.GetInt("music_important") },
                { SoundPriority.Unimportant, 0 },
                { SoundPriority.Least, 0 }
            };
            MusicCollection = new AudioCollection(
                _audioContext,
                LdoePlayerPrefs.GetInt("music_mute") > 0,
                musicLimits,
                _audioContext.LoadManager.GetLoader(LoaderType.Music));
            _audioCollections.Add(MusicCollection);

            Dictionary<SoundPriority, int> soundLimits = new Dictionary<SoundPriority, int>
            {
                { SoundPriority.Important, soundParams.GetInt("sound_important") },
                { SoundPriority.Unimportant, soundParams.GetInt("sound_unimportant") },
                { SoundPriority.Least, soundParams.GetInt("sound_least") }
            };
            SoundCollection = new AudioCollection(
                _audioContext,
                LdoePlayerPrefs.GetInt("mute") > 0,
                soundLimits,
                _audioContext.LoadManager.GetLoader(LoaderType.Audio));
            _audioCollections.Add(SoundCollection);

            _gameManager.ModelView.SoundModelView.SoundStartedAtPoint += OnSoundStart;
            _gameManager.ModelView.SoundModelView.SoundStarted += OnSoundStart;
            _gameManager.ModelView.SoundModelView.SoundStopped += OnSoundStop;
            _gameManager.ModelView.SoundModelView.MusicStopped += OnMusicStop;

            return CompletedAwaiter.Default<Unit>();
        }

        private void OnSoundStart(string soundName)
        {
            PlaySound(soundName);
        }

        private void OnSoundStart(string soundName, Vector3 position)
        {
            PlaySound(soundName, position, false, 0f);
        }

        public void SetListener(AudioListener listener)
        {
            if (listener == null)
            {
                listener = _audioListener;
            }
            _currentAudioListener.enabled = false;
            _currentAudioListener = listener;
            _currentAudioListener.enabled = true;
        }

        public ISoundUnit Play(AudioCollectionType type, string soundName, Transform followTarget = null, bool immediateLoad = false, float fadeTime = 0f, SoundPriority priority = SoundPriority.Important)
        {
            if (type == AudioCollectionType.Music)
            {
                return PlayAudio(soundName, MusicCollection, immediateLoad, fadeTime, followTarget, priority);
            }
            if (type == AudioCollectionType.Sound)
            {
                return PlayAudio(soundName, SoundCollection, immediateLoad, fadeTime, followTarget, priority);
            }
            return null;
        }

        public ISoundUnit PlayMusic(string soundName, Transform followTarget = null, bool immediateLoad = false, float fadeTime = 0f, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, MusicCollection, immediateLoad, fadeTime, followTarget, priority);
        }

        public ISoundUnit PlaySound(string soundName, Transform followTarget, bool immediateLoad, float fadeTime, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, immediateLoad, fadeTime, followTarget, priority);
        }

        public ISoundUnit PlaySound(string soundName, Vector3 position, bool immediateLoad, float fadeTime, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, immediateLoad, fadeTime, position, priority);
        }

        public ISoundUnit PlaySound(string soundName, bool immediateLoad = false, float fadeTime = 0f, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, immediateLoad, fadeTime, null, priority);
        }

        public ISoundUnit PlaySound(string soundName, Transform followTarget, float fadeTime = 0f, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, false, fadeTime, followTarget, priority);
        }

        public ISoundUnit PlaySound(string soundName)
        {
            return PlayAudio(soundName, SoundCollection, false, 0f, null, SoundPriority.Important);
        }

        public ISoundUnit PlaySound(string soundName, Transform followTarget, bool is3D, bool immediate = false, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, immediate, 0f, followTarget, priority);
        }

        public ISoundUnit PlayLoopSound(string soundName, Transform followTarget, float fadeTime = 0f, SoundPriority priority = SoundPriority.Important)
        {
            return PlayAudio(soundName, SoundCollection, true, fadeTime, followTarget, priority);
        }

        private ISoundController PlayAudio(string soundName, AudioCollection audioCollection, bool immediate, float fadeTime, Transform followTarget, SoundPriority priority = SoundPriority.Important)
        {
            if (!IsInited || string.IsNullOrEmpty(soundName))
            {
                return null;
            }
            return audioCollection.PlayAudio(soundName, followTarget, immediate, fadeTime, priority);
        }

        private ISoundController PlayAudio(string soundName, AudioCollection audioCollection, bool immediate, float fadeTime, Vector3 position, SoundPriority priority = SoundPriority.Important)
        {
            if (!IsInited || string.IsNullOrEmpty(soundName))
            {
                return null;
            }
            return audioCollection.PlayAudio(soundName, position, immediate, fadeTime, priority);
        }

        private void Update()
        {
            foreach (AudioCollection collection in _audioCollections)
            {
                collection.Update();
            }
        }

        public void StopAllMusic(float fadeTimeSeconds = 0f)
        {
            MusicCollection.StopAll(fadeTimeSeconds);
        }

        public void StopAllSound(float fadeTimeSeconds = 0f)
        {
            SoundCollection.StopAll(fadeTimeSeconds);
        }

        public void SetMusicMute(bool value)
        {
            MusicCollection.SetMute(value);
        }

        public void SetSoundMute(bool value)
        {
            SoundCollection.SetMute(value);
        }

        public void SetMusicMuteFading(bool value, float fadeTime, float targetVolume)
        {
            if (MusicCollection.IsMute == value)
            {
                return;
            }
            if (_fadeMuteRoutine != null)
            {
                StopCoroutine(_fadeMuteRoutine);
            }
            _fadeMuteRoutine = StartCoroutine(MusicCollection.SetMuteFading(value, fadeTime, targetVolume));
        }

        public void SetSoundMuteFading(bool value, float fadeTime, float targetVolume)
        {
            if (SoundCollection.IsMute == value)
            {
                return;
            }
            if (_fadeSoundMuteRoutine != null)
            {
                StopCoroutine(_fadeSoundMuteRoutine);
            }
            _fadeSoundMuteRoutine = StartCoroutine(SoundCollection.SetMuteFading(value, fadeTime, targetVolume));
        }

        public void SetOverrideMusicVolume(float volume, float fadeTime = 0.2f, Func<ISoundController, bool> predicate = null)
        {
            MusicCollection.SetVolume(volume, fadeTime, false, predicate);
        }

        public void SetPersistentMusicVolume(float volume, float fadeTime = 0.2f, Func<ISoundController, bool> predicate = null)
        {
            MusicCollection.SetVolume(volume, fadeTime, true, predicate);
        }

        public void SetOverrideSoundVolume(float volume, float fadeTime = 0.2f, Func<ISoundController, bool> predicate = null)
        {
            SoundCollection.SetVolume(volume, fadeTime, false, predicate);
        }

        public void SetPersistentSoundVolume(float volume, float fadeTime = 0.2f, Func<ISoundController, bool> predicate = null)
        {
            SoundCollection.SetVolume(volume, fadeTime, true, predicate);
        }

        public float GetMusicVolume()
        {
            return MusicCollection.GetVolume();
        }

        public float GetSoundVolume()
        {
            return SoundCollection.GetVolume();
        }

        private void OnMusicStop(string musicId, float fadeTimeSeconds = 0f)
        {
            MusicCollection.Stop(musicId, fadeTimeSeconds);
        }

        private void OnSoundStop(string soundId, float fadeTimeSeconds = 0f)
        {
            SoundCollection.Stop(soundId, fadeTimeSeconds);
        }

        public override void Dispose()
        {
            _gameManager.ModelView.SoundModelView.SoundStartedAtPoint -= OnSoundStart;
            _gameManager.ModelView.SoundModelView.SoundStarted -= OnSoundStart;
            _gameManager.ModelView.SoundModelView.SoundStopped -= OnSoundStop;
            _gameManager.ModelView.SoundModelView.MusicStopped -= OnMusicStop;
            StopAllCoroutines();
            foreach (AudioCollection collection in _audioCollections)
            {
                collection.Dispose();
            }
            _audioCollections.Clear();
            _audioContext.Dispose();
        }
    }
}
