// PORTED_CLASS: Assets.Core.Any.SfxWeatherInstanceController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game;
using Assets.Core.Game.Battle.Location.Weather;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxWeatherInstanceController : ControllerBase
    {
        [SerializeField]
        private Transform AttachTransform;
        private GameManager _gameManager;
        private readonly Dictionary<string, GameObject> _sfxPrefabs = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, WeatherSfxController> _playingControllers = new Dictionary<string, WeatherSfxController>();

        // PORTED_RVA: 0x532ac84
        public void Init(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        // PORTED_RVA: 0x532ac8c
        public Transform GetAttachTransform()
        {
            return AttachTransform;
        }

        // PORTED_RVA: 0x532ac94
        public void Play(string prefabId)
        {
            if (IsPlaying(prefabId))
            {
                return;
            }

            if (!_sfxPrefabs.TryGetValue(prefabId, out GameObject prefab))
            {
                prefab = _gameManager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(prefabId);
                _sfxPrefabs.Add(prefabId, prefab);
            }

            WeatherSfxController controller = Instantiate(prefab, AttachTransform, false).GetComponent<WeatherSfxController>();
            if (controller != null)
            {
                controller.Init(_gameManager);
                _playingControllers.Add(prefabId, controller);
            }
        }

        // PORTED_RVA: 0x532ae54
        public bool IsPlaying(string weatherId)
        {
            return _playingControllers.ContainsKey(weatherId);
        }

        // PORTED_RVA: 0x532aeac
        public void Stop(string weatherId, float time = 0f)
        {
            if (_playingControllers.Remove(weatherId, out WeatherSfxController controller))
            {
                controller.Dispose();
                Destroy(controller.gameObject, time);
            }
        }

        // PORTED_RVA: 0x532af80
        public void StopAll(float time = 0f)
        {
            string[] keys = _playingControllers.Keys.ToArray();
            for (int i = 0; i < keys.Length; i++)
            {
                Stop(keys[i], time);
            }
        }

        // PORTED_RVA: 0x532b050
        public override void Dispose()
        {
            StopAll();
            _sfxPrefabs?.Clear();
            if (_gameManager == null)
            {
                return;
            }
        }

        // PORTED_RVA: 0x532b0e0
        public SfxWeatherInstanceController()
        {
        }
    }
}
