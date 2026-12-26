// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.SoundDragBoxExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public sealed class SoundDragBoxExtension : global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent
    {
        private enum SoundDragBoxStageEnum
        {
            Empty = 0,
            Silent = 1,
            Noise = 2,
            MusicRequested = 3,
            Music = 4,
        }

        private string _noiseTrackName;
        private global::System.Collections.Generic.List<string> _trackNames;
        private readonly global::System.Collections.Generic.List<string> _history = new global::System.Collections.Generic.List<string>();
        private string _currentTrackName;
        private float _noiseTimeLength;
        private float _musicTimeLength;
        private float _trackStartOffset;
        private global::Assets.Core.Manager.Audio.ISoundUnit _currentSound;
        private global::Assets.Core.Game.Battle.Equipment.SoundDragBoxExtension.SoundDragBoxStageEnum _soundStage;
        private global::Assets.Core.Models.Characters.CharacterModel _playerCharacter;
        private float _zeroVolumeDistance;
        private float _maxVolumeDistance;
        private float _initialMusicVolume;

        // PORTED_RVA: 0x4aa6f00
        protected override void OnInit()
        {
            var contentView = GameManager.References.ContentViews.GetValue<global::Assets.Core.Models.Content.ContentView>("boombox_dragbox_music");
            _noiseTrackName = contentView.ParamsNode.GetString("noise", string.Empty);
            _trackNames = contentView.ParamsNode.GetStringList("music");
            _zeroVolumeDistance = contentView.ParamsNode.GetFloat("zero_volume_distance");
            _maxVolumeDistance = contentView.ParamsNode.GetFloat("max_volume_distance");
            _initialMusicVolume = GameManager.SoundManager.GetMusicVolume();
            _soundStage = SoundDragBoxStageEnum.Silent;
            RecalculateMusic(true, true);
            _playerCharacter = GameManager.Player.Character;
        }

        // PORTED_RVA: 0x4aa7308
        protected override void OnDispose()
        {
            StopMusic();
            GameManager.SoundManager.SetOverrideMusicVolume(_initialMusicVolume < 0.001f ? 1f : _initialMusicVolume);
        }

        // PORTED_RVA: 0x4aa70bc
        private void RecalculateMusic(bool withNoise, bool withRandomStart)
        {
            if (_history.Count == _trackNames.Count)
            {
                _history.Clear();
            }

            _noiseTimeLength = withNoise ? (float)GameManager.References.AudioViews[_noiseTrackName].Length : -1f;
            var availableTracks = _trackNames.Except(_history).ToList();
            _currentTrackName = availableTracks[global::UnityEngine.Random.Range(0, availableTracks.Count)];
            _musicTimeLength = (float)GameManager.References.AudioViews[_currentTrackName].Length;
            _history.Add(_currentTrackName);
            _trackStartOffset = withRandomStart ? global::UnityEngine.Random.Range(0f, _musicTimeLength * 0.5f) : 0f;
        }

        // PORTED_RVA: 0x4aa7400
        private void AdjustMusicVolume()
        {
            float volume = global::Assets.Core.Any.ViewHelpers.CalculateLocationMusicVolumeAdjustment(
                Root.position,
                _playerCharacter.Position,
                _zeroVolumeDistance,
                _maxVolumeDistance);
            GameManager.SoundManager.SetOverrideMusicVolume(volume);
        }

        // PORTED_RVA: 0x4aa749c
        private bool ManageNoiseCompleteness()
        {
            if (_noiseTimeLength >= 0f)
            {
                if (_soundStage == SoundDragBoxStageEnum.Silent)
                {
                    _currentSound = StopStartMusic(_noiseTrackName);
                    _soundStage = SoundDragBoxStageEnum.Noise;
                }

                _noiseTimeLength -= global::UnityEngine.Time.deltaTime;
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x4aa7568
        private bool ManageMusicCompleteness()
        {
            if (_musicTimeLength < 0f)
            {
                return true;
            }

            if (_soundStage == SoundDragBoxStageEnum.Noise)
            {
                _currentSound = StopStartMusic(_currentTrackName);
                _soundStage = SoundDragBoxStageEnum.MusicRequested;
            }

            if (_soundStage == SoundDragBoxStageEnum.MusicRequested)
            {
                if (_currentSound != null && _currentSound.IsLoaded)
                {
                    _currentSound.SetPlayBackPosition(_trackStartOffset);
                    _soundStage = SoundDragBoxStageEnum.Music;
                    _musicTimeLength -= _trackStartOffset;
                    _musicTimeLength -= global::UnityEngine.Time.deltaTime;
                }
            }
            else if (_soundStage == SoundDragBoxStageEnum.Music)
            {
                _musicTimeLength -= global::UnityEngine.Time.deltaTime;
            }

            return false;
        }

        // PORTED_RVA: 0x4aa7710
        private void Update()
        {
            if (!IsInited)
            {
                return;
            }

            AdjustMusicVolume();
            if (ManageNoiseCompleteness() && ManageMusicCompleteness())
            {
                _soundStage = SoundDragBoxStageEnum.Noise;
                RecalculateMusic(false, false);
            }
        }

        // PORTED_RVA: 0x4aa751c
        private global::Assets.Core.Manager.Audio.ISoundUnit StopStartMusic(string trackName)
        {
            StopMusic();
            return GameManager.SoundManager.PlaySound(trackName, Root);
        }

        // PORTED_RVA: 0x4aa7358
        private void StopMusic()
        {
            _currentSound?.Stop();
        }

        // PORTED_RVA: 0x4aa7760
        public SoundDragBoxExtension()
        {
        }
    }
}
