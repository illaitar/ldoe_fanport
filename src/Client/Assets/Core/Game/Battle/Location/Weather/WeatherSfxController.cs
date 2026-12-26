// PORTED_CLASS: Assets.Core.Game.Battle.Location.Weather.WeatherSfxController
namespace Assets.Core.Game.Battle.Location.Weather
{
    public abstract class WeatherSfxController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        protected global::UnityEngine.ParticleSystem _particles;
        protected global::Assets.Core.Manager.GameManager _gameManager;

        public abstract void Init(global::Assets.Core.Manager.GameManager gameManager);
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4abe8c8
        public override void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x4abe8c0
        protected WeatherSfxController()
        {
        }
    }
}
