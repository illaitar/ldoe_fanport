// PORTED_CLASS: Client.Game.Scenes.TestContent.Scripts.TestContentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.SunLight;
using UnityEngine;

namespace Client.Game.Scenes.TestContent.Scripts
{
    [ExecuteAlways]
    public class TestContentController : MonoBehaviour
    {
        public float CurrentTime = 12f;
        public float TimeSpeed = 1f;
        public bool IsTimeDynamic;
        public bool IsFixedLight;
        public Transform WeatherParent;
        public Transform CameraTransform;
        public GameObject UIGameObject;
        public TestContentSunlightSystem TestContentSunlightSystem;
        [HideInInspector]
        public List<string> SunlightSystemSOPaths = new List<string>();
        [HideInInspector]
        public List<string> FixedSunlightSystemSOPaths = new List<string>();
        [HideInInspector]
        public List<string> WeatherVfxPaths = new List<string>();
        private GameObject _currentWeatherGameObject;
        private const float DayNightUpdateSpeed = 0.5f;

        // PORTED_RVA: 0x4fed54c
        public void SetSunlightSystem(SunLightSystemData data)
        {
            TestContentSunlightSystem.SetSunLightSystemData(data);
        }

        // PORTED_RVA: 0x4fed564
        public void SetFixedSunlightAsset(FixedSunLightSystemData data)
        {
            TestContentSunlightSystem.SetFixedSunLightSystemData(data);
        }

        // PORTED_RVA: 0x4fed5b0
        public void SpawnWeatherVFX(GameObject newWeatherGameObject)
        {
            DespawnCurrentWeatherVFX();
            _currentWeatherGameObject = newWeatherGameObject;
            _currentWeatherGameObject.transform.SetParent(WeatherParent, false);
        }

        // PORTED_RVA: 0x4fed608
        public void DespawnCurrentWeatherVFX()
        {
            if (_currentWeatherGameObject)
            {
                Destroy(_currentWeatherGameObject);
            }
        }

        // PORTED_RVA: 0x4fed694
        public void UpdateSceneCameraPosition()
        {
            if (Event.current.type != EventType.KeyDown)
            {
                return;
            }

            switch (Event.current.keyCode)
            {
                case KeyCode.W:
                    CameraTransform.position += new Vector3(1f, 0f, 1f) * 30f * Time.deltaTime;
                    break;
                case KeyCode.S:
                    CameraTransform.position += new Vector3(-1f, 0f, -1f) * 30f * Time.deltaTime;
                    break;
                case KeyCode.A:
                    CameraTransform.position += new Vector3(-1f, 0f, 1f) * 30f * Time.deltaTime;
                    break;
                case KeyCode.D:
                    CameraTransform.position += new Vector3(1f, 0f, -1f) * 30f * Time.deltaTime;
                    break;
            }
        }

        // PORTED_RVA: 0x4fed834
        private void Update()
        {
            UpdateLight();
        }

        // PORTED_RVA: 0x4fed928
        private void OnDisable()
        {
            TestContentSunlightSystem.Dispose();
        }

        // PORTED_RVA: 0x4fed838
        private void UpdateLight()
        {
            if (!Application.isPlaying && IsTimeDynamic)
            {
                CurrentTime += Time.deltaTime * DayNightUpdateSpeed * TimeSpeed;
                if (CurrentTime > 24f)
                {
                    CurrentTime -= 24f;
                }
                else if (CurrentTime < 0f)
                {
                    CurrentTime += 24f;
                }
            }

            if (!IsFixedLight)
            {
                TestContentSunlightSystem.SetCurrentTime(CurrentTime);
            }
        }

        // PORTED_RVA: 0x4fed968
        public TestContentController()
        {
        }
    }
}
