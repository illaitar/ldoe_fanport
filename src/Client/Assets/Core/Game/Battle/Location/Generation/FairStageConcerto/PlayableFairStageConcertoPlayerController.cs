// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.PlayableFairStageConcertoPlayerController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager.Audio;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public class PlayableFairStageConcertoPlayerController : global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoPlayerControllerBase
    {
        private const float _defaultFadeIn = 1f;
        private const float _defaultFadeOut = 1f;
        private readonly global::Assets.Core.Manager.SoundManager _soundManager;
        private readonly global::System.Collections.Generic.IList<string> _programList = new global::System.Collections.Generic.List<string>();
        private readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MultiObjectCameraAnimationController _cameraController;
        private global::Assets.Core.Manager.Audio.ISoundUnit _currentSound;
        private global::System.Action _nextAction;
        private global::System.Collections.Generic.List<string> _currentSoundList;
        private string _lastMiniSound;
        private string _lastSound;
        private string _currentSoundId;
        private double _pauseTime;
        private double _concertTime;
        private float _currentPlayBackPosition;

        // PORTED_RVA: 0x4b6d6b8
        private bool ConcertIsOver => _concertTime >= _description.ConcertDuration || _nextAction == null;

        // PORTED_RVA: 0x4b6d5dc
        public PlayableFairStageConcertoPlayerController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer stageContainer, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MultiObjectCameraAnimationController cameraController, global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription description) : base(manager, stageContainer, description)
        {
            _soundManager = _manager.SoundManager;
            _cameraController = cameraController;
        }

        // PORTED_RVA: 0x4b6d6f4
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer container)
        {
            _stageContainer.MusiciansContainer.SetSafeActive(true);
            _concertTime = 0.0;
            _cameraController.Activate();
            if (_description.IsPlayProgram)
            {
                GenerateProgramList();
            }
            MakeMusiciansOffset(container);
            _nextAction = StartPlay;
        }

        // PORTED_RVA: 0x4b6e1ec
        public override void Update(double deltaTime)
        {
            if (ConcertIsOver)
            {
                return;
            }
            _pauseTime -= deltaTime;
            if (_pauseTime <= 0.0)
            {
                _nextAction();
            }
        }

        // PORTED_RVA: 0x4b6e240
        public override void NextTrack()
        {
            StopPlay();
        }

        // PORTED_RVA: 0x4b6e384
        public override void UpdateCamera(float playerDistance, float deltaTime)
        {
            _cameraController.UpdateCamera(playerDistance, deltaTime);
        }

        // PORTED_RVA: 0x4b6e398
        public override void SetPitch(float pitch)
        {
            _currentSound?.SetPitch(pitch);
        }

        // PORTED_RVA: 0x4b6d7d0
        private void GenerateProgramList()
        {
            _programList.Clear();
            List<string> remainingSounds = new List<string>(_description.SoundList);
            List<float> trackDurations = new List<float>();
            bool playMini = false;
            while (remainingSounds.Count > 0)
            {
                string soundId;
                if (playMini && _description.MiniSoundList.Count > 0)
                {
                    soundId = _description.MiniSoundList[Random.Range(0, _description.MiniSoundList.Count)];
                    playMini = false;
                }
                else
                {
                    int index = Random.Range(0, remainingSounds.Count);
                    soundId = remainingSounds[index];
                    remainingSounds.RemoveAt(index);
                    playMini = true;
                }
                _programList.Add(soundId);
                float duration = (float)_manager.References.AudioViews[soundId].Length + _description.PauseTime;
                trackDurations.Add(duration);
            }
            _currentPlayBackPosition = (float)_manager.References.Amounts[_description.TimeSpanAmountId].Amount.Generate(_manager.Player);
            foreach (float trackDuration in trackDurations.Where(trackDuration => _currentPlayBackPosition > trackDuration && _programList.Count > 0))
            {
                _currentPlayBackPosition -= trackDuration;
                _concertTime += trackDuration;
                _programList.RemoveAt(0);
            }
        }

        // PORTED_RVA: 0x4b6dfd8
        private void MakeMusiciansOffset(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer container)
        {
            if (_description.GuitarPLayerOffset != Vector3.zero)
            {
                container.GuitarPlayer.localPosition = new Vector3(_description.GuitarPLayerOffset.x, container.GuitarPlayer.localPosition.y, _description.GuitarPLayerOffset.z);
                container.GuitarPlayer.localRotation = Quaternion.Euler(0f, _description.GuitarPLayerOffset.y, 0f);
            }
            if (_description.BassGuitarPLayerOffset != Vector3.zero)
            {
                container.BassGuitarPlayer.localPosition = new Vector3(_description.BassGuitarPLayerOffset.x, container.BassGuitarPlayer.localPosition.y, _description.BassGuitarPLayerOffset.z);
                container.BassGuitarPlayer.localRotation = Quaternion.Euler(0f, _description.BassGuitarPLayerOffset.y, 0f);
            }
        }

        // PORTED_RVA: 0x4b6e458
        private void StartPlay()
        {
            string previousSoundId = _currentSoundId;
            if (_description.IsPlayProgram)
            {
                SetNextProgramSound();
            }
            else
            {
                SetNextRandomSound();
            }
            if (string.IsNullOrEmpty(_currentSoundId))
            {
                _nextAction = null;
                UnmuteAllNonConcertMusic();
            }
            else
            {
                PlayNext();
                if (string.IsNullOrEmpty(previousSoundId))
                {
                    MuteAllNonConcertMusic();
                }
            }
        }

        // PORTED_RVA: 0x4b6eb1c
        private void MuteAllNonConcertMusic()
        {
            _soundManager.SetOverrideMusicVolume(0f, 0.2f, controller => controller.SoundClipId != _currentSoundId);
        }

        // PORTED_RVA: 0x4b6e784
        private void UnmuteAllNonConcertMusic()
        {
            _soundManager.SetOverrideMusicVolume(1f, 1f, controller => controller.SoundClipId != _currentSoundId);
        }

        // PORTED_RVA: 0x4b6e4ec
        private void SetNextProgramSound()
        {
            if (_programList.Count > 0)
            {
                _currentSoundId = _programList[0];
                _programList.RemoveAt(0);
            }
            else
            {
                _currentSoundId = string.Empty;
            }
        }

        // PORTED_RVA: 0x4b6e6ac
        private void SetNextRandomSound()
        {
            float value = Random.Range(0f, 1f);
            if (_currentSoundList != _description.MiniSoundList && value < 0.5f && _description.MiniSoundList.Count != 0)
            {
                _currentSoundList = _description.MiniSoundList;
                _currentSoundId = GetRandomSoundId(_currentSoundList, _lastMiniSound);
                _lastMiniSound = _currentSoundId;
            }
            else
            {
                _currentSoundList = _description.SoundList;
                _currentSoundId = GetRandomSoundId(_currentSoundList, _lastSound);
                _lastSound = _currentSoundId;
            }
        }

        // PORTED_RVA: 0x4b6e81c
        private void PlayNext()
        {
            _currentSound = _soundManager.PlayMusic(_currentSoundId, _stageContainer.SoundSourcePlace, true, _defaultFadeIn, SoundPriority.Important);
            _currentSound.SetVolumeImmediate(_soundManager.MusicCollection.GetPersistentVolume());
            _currentSound.SetPlayBackPosition(_currentPlayBackPosition);
            _concertTime += _currentSound.Length;
            _pauseTime = _currentSound.Length - _defaultFadeOut - _currentPlayBackPosition;
            _currentPlayBackPosition = 0f;
            _nextAction = StopPlay;
            CallStartPlaying(_currentSound);
        }

        // PORTED_RVA: 0x4b6e244
        private void StopPlay()
        {
            _pauseTime = _description.PauseTime;
            _currentSound.Stop(_defaultFadeOut);
            _nextAction = StartPlay;
            CallStopPlaying();
        }

        // PORTED_RVA: 0x4b6ebb8
        private string GetRandomSoundId(global::System.Collections.Generic.IList<string> soundList, string lastSound)
        {
            string soundId;
            do
            {
                soundId = soundList[Random.Range(0, soundList.Count)];
            }
            while (soundId == lastSound && soundList.Count >= 2);
            return soundId;
        }

        // PORTED_RVA: 0x4b6ee00
        public override void Dispose()
        {
            _cameraController.Deactivate();
            _currentSound?.Stop(_defaultFadeOut);
            UnmuteAllNonConcertMusic();
            _nextAction = null;
        }
    }
}
