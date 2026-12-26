// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds
{
    public class LocationSoundsController : global::System.IDisposable
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Users.LocationModel _location;
        private global::Assets.Core.Manager.SoundManager _soundManager;
        private global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundDescription _locationSoundDescription;
        private string _defaultMusic;
        private string _currentMusic;
        private global::UnityEngine.Coroutine _shotMusicPlayingIe;

        // PORTED_RVA: 0x4ac4770
        private bool ShotMusicPlaying => _shotMusicPlayingIe != null;

        // PORTED_RVA: 0x4ac4780
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Users.LocationModel locationModel)
        {
            _manager = manager;
            _location = locationModel;
            _soundManager = _manager.SoundManager;
            _location.TriggerChanged += LocationOnTriggerChanged;
            if (!_manager.References.LocationSoundDescriptions.TryGetValue(locationModel.Id, out _locationSoundDescription))
            {
                _locationSoundDescription = _manager.References.LocationSoundDescriptions["default"];
            }
        }

        // PORTED_RVA: 0x4ac4918
        private void LocationOnTriggerChanged(string triggerid, bool value)
        {
            if (!_locationSoundDescription.Triggers.ContainsKey(triggerid))
            {
                return;
            }
            global::Assets.Core.Game.Battle.Location.Sounds.SoundTriggerViewDescription trigger = _locationSoundDescription.Triggers[triggerid];
            if (value)
            {
                trigger.OnAction.Use(this);
            }
            else
            {
                trigger.OffAction.Use(this);
            }
        }

        // PORTED_RVA: 0x4ac4a90
        public void SetDefaultMusic(string musicName)
        {
            _defaultMusic = musicName;
            _currentMusic = _defaultMusic;
            if (string.IsNullOrEmpty(musicName))
            {
                _soundManager.StopAllMusic(2f);
                return;
            }
            StartCurrentMusic();
        }

        // PORTED_RVA: 0x4ac4b48
        public void StartMusic(string musicName)
        {
            if (_currentMusic != musicName)
            {
                _currentMusic = musicName;
                if (!ShotMusicPlaying)
                {
                    StartCurrentMusic();
                }
            }
        }

        // PORTED_RVA: 0x4ac4ba0
        public void StartMusicShot(string musicName, float duration)
        {
            if (!ShotMusicPlaying)
            {
                _shotMusicPlayingIe = _soundManager.StartCoroutine(ShotMusicPlayingIE(musicName, duration));
            }
        }

        // PORTED_RVA: 0x4ac4c90
        public void StopMusicShot()
        {
            if (ShotMusicPlaying)
            {
                StopShotMusicCoroutine();
                StartCurrentMusic();
            }
        }

        // PORTED_RVA: 0x4ac4cf4
        public void ResetMusic()
        {
            if (_currentMusic != _defaultMusic)
            {
                _currentMusic = _defaultMusic;
                if (!ShotMusicPlaying)
                {
                    StartCurrentMusic();
                }
            }
        }

        // PORTED_RVA: 0x4ac4b00
        private void StartCurrentMusic()
        {
            _soundManager.StopAllMusic(2f);
            _soundManager.PlayMusic(_currentMusic, null, false, 2f);
        }

        // PORTED_RVA: 0x4ac4bf8
        private global::System.Collections.IEnumerator ShotMusicPlayingIE(string musicName, float duration)
        {
            _soundManager.StopAllMusic(2f);
            _soundManager.PlayMusic(musicName, null, false, 2f);
            yield return new global::UnityEngine.WaitForSeconds(duration);
            StartCurrentMusic();
            _shotMusicPlayingIe = null;
        }

        // PORTED_RVA: 0x4ac4cb4
        private void StopShotMusicCoroutine()
        {
            if (ShotMusicPlaying)
            {
                _soundManager.StopCoroutine(_shotMusicPlayingIe);
                _shotMusicPlayingIe = null;
            }
        }

        // PORTED_RVA: 0x4ac4da8
        public void Dispose()
        {
            _location.TriggerChanged -= LocationOnTriggerChanged;
            StopShotMusicCoroutine();
        }

        // PORTED_RVA: 0x4ac4e40
        public LocationSoundsController()
        {
        }
    }
}
