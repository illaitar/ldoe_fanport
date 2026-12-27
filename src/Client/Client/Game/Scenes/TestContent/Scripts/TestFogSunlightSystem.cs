// PORTED_CLASS: Client.Game.Scenes.TestContent.Scripts.TestFogSunlightSystem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.Location.SunLight;
using UnityEngine;

namespace Client.Game.Scenes.TestContent.Scripts
{
    public class TestFogSunlightSystem : SunLightSystem
    {
        [SerializeField]
        private FixedSunLightSystemData _fixedSunLightSystemData;

        // PORTED_RVA: 0x4fee0c8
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

        // PORTED_RVA: 0x4fee15c
        public override void Dispose()
        {
            if (MobileAO != null)
            {
                MobileAO.Dispose();
            }
        }

        // PORTED_RVA: 0x4fee1e0
        protected override void SetGameManagerUIMode(bool state)
        {
        }

        // PORTED_RVA: 0x4fee1e4
        protected override void UpdateLightColor(float currentTime)
        {
            SetupDayTime(currentTime);
            SetFogDistanceScale(1f);
        }

        private void Update() { }

        // PORTED_RVA: 0x4fee38c
        public TestFogSunlightSystem()
        {
        }
    }
}
