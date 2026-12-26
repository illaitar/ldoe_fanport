// PORTED_CLASS: Assets.Core.Game.Battle.Location.Weather.WeatherSfxIntervalController
namespace Assets.Core.Game.Battle.Location.Weather
{
    public class WeatherSfxIntervalController : global::Assets.Core.Game.Battle.Location.Weather.WeatherSfxController
    {
        [global::UnityEngine.SerializeField]
        private string _soundId;
        [global::UnityEngine.SerializeField]
        private float _effectInterval;
        [global::UnityEngine.SerializeField]
        private float _randomParticleDelay;
        [global::UnityEngine.SerializeField]
        private float _randomSoundDelay;
        private global::Assets.Core.Manager.Audio.ISoundUnit _weatherSound;
        private float _timer;
        private float _particleTime;
        private bool _isInited;
        private bool _particlesPlayed;

        // PORTED_RVA: 0x4abe8d4
        public override void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            _timer = GetTimerLimit();
            _isInited = true;
            _particlesPlayed = false;
        }

        // PORTED_RVA: 0x4abe948
        private void Update()
        {
            if (!_isInited)
            {
                return;
            }
            _timer -= global::UnityEngine.Time.deltaTime;
            if (_timer <= _particleTime && !_particlesPlayed)
            {
                _particles.Stop();
                _particles.Play();
                _particlesPlayed = true;
            }
            if (_timer <= 0f)
            {
                _timer = GetTimerLimit();
                _particlesPlayed = false;
                _weatherSound?.Stop(0.1f);
                if (!string.IsNullOrEmpty(_soundId))
                {
                    _weatherSound = _gameManager.SoundManager.PlaySound(_soundId);
                }
            }
        }

        // PORTED_RVA: 0x4abe900
        private float GetTimerLimit()
        {
            _particleTime = global::UnityEngine.Random.Range(0f, _randomSoundDelay);
            return _effectInterval + global::UnityEngine.Random.Range(0f, _randomParticleDelay) + _particleTime;
        }

        // PORTED_RVA: 0x4abeac0
        protected override void OnDispose()
        {
            _particles.Stop();
            _weatherSound?.Stop();
            _isInited = false;
        }

        // PORTED_RVA: 0x4abeb78
        public WeatherSfxIntervalController()
        {
        }
    }
}
