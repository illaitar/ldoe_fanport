// PORTED_CLASS: Assets.Core.Game.Battle.Location.Weather.WeatherSfxAmbientController
namespace Assets.Core.Game.Battle.Location.Weather
{
    public class WeatherSfxAmbientController : global::Assets.Core.Game.Battle.Location.Weather.WeatherSfxController
    {
        [global::UnityEngine.SerializeField]
        private string _ambientSoundId;
        private global::Assets.Core.Manager.Audio.ISoundUnit _ambientSound;

        // PORTED_RVA: 0x4abe788
        public override void Init(global::Assets.Core.Manager.GameManager gameManager)
        {
            _gameManager = gameManager;
            if (!string.IsNullOrEmpty(_ambientSoundId))
            {
                _ambientSound = _gameManager.SoundManager.PlaySound(_ambientSoundId);
            }
            _particles.Play();
        }

        // PORTED_RVA: 0x4abe7fc
        protected override void OnDispose()
        {
            _particles.Stop();
            _ambientSound?.Stop();
        }

        // PORTED_RVA: 0x4abe8b8
        public WeatherSfxAmbientController()
        {
        }
    }
}
