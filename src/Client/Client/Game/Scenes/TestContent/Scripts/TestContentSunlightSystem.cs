// PORTED_CLASS: Client.Game.Scenes.TestContent.Scripts.TestContentSunlightSystem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.Location.SunLight;
using UnityEngine;

namespace Client.Game.Scenes.TestContent.Scripts
{
    [ExecuteAlways]
    public class TestContentSunlightSystem : SunLightSystem
    {
        private float _currentTime = 12f;
        private bool _lightRotationOverride;
        // PORTED_RVA: 0x4fee028
        private static readonly int IsShadowAcneFadeFixID = Shader.PropertyToID("_IsShadowAcneFadeFix");
        private static readonly int SunLightMultiplierID = Shader.PropertyToID("_SunLightMultiplier");

        // PORTED_RVA: 0x4fed944
        public void SetCurrentTime(float time)
        {
            _currentTime = time;
            UpdateLightColor(_currentTime);
            _lightRotationOverride = false;
        }

        // PORTED_RVA: 0x4feda44
        public void SetSunLightSystemData(SunLightSystemData data)
        {
            SunLightSystemData = data;
        }

        // PORTED_RVA: 0x4fed590
        public void SetFixedSunLightSystemData(FixedSunLightSystemData data)
        {
            _fixedSunLightData = data;
            UpdateFixedSunLight();
        }

        // PORTED_RVA: 0x4feda4c
        public void SetRotationOverride(bool value)
        {
            _lightRotationOverride = value;
        }

        // PORTED_RVA: 0x4feda54
        public override void SetFogEnabled(bool enable)
        {
            if (enable)
            {
                Shader.EnableKeyword("FOG");
                Shader.SetGlobalFloat("_FarFogPower", 1f);
            }
            else
            {
                Shader.DisableKeyword("FOG");
                Shader.SetGlobalFloat("_FarFogPower", 0f);
            }
            _fogEnabled = enable;
        }

        // PORTED_RVA: 0x4fedae8
        public override void Dispose()
        {
            if (MobileAO != null)
            {
                MobileAO.Dispose();
            }
        }

        // PORTED_RVA: 0x4fedb6c
        protected override void SetGameManagerUIMode(bool state)
        {
        }

        // PORTED_RVA: 0x4fedb70
        protected override void UpdateLightColor(float currentTime)
        {
            float t = currentTime / 24f;
            if (!_lightRotationOverride)
            {
                SunLight.transform.rotation = Quaternion.Euler(
                    SunLightSystemData.RotationX.Evaluate(t),
                    SunLightSystemData.RotationY.Evaluate(t),
                    0f);
            }
            SunLight.shadowStrength = SunLightSystemData.ShadowOpacity.Evaluate(t);
            Shader.SetGlobalFloat(IsShadowAcneFadeFixID, SunLightSystemData.IsShadowAcneFaded ? 1f : 0f);
            Shader.SetGlobalFloat(SunLightMultiplierID, SunLightSystemData.SunLightMultiplier);
            SetupDayTime(currentTime);
            SetFogDistanceScale(1f);
        }

        private void Start() { }
        private void Update() { }

        // PORTED_RVA: 0x4fedfc8
        public TestContentSunlightSystem()
        {
        }
    }
}
