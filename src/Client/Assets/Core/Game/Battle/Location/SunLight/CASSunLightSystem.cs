// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CASSunLightSystem
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class CASSunLightSystem : global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem
    {
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.RangeAttribute(0f, 24f)]
        private float _currentTime;
        [global::UnityEngine.SerializeField]
        private bool _uiMode;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _lightMarker;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData _fixedSunLightSystemData;
        private bool _lightRotationOverride;
        // PORTED_RVA: 0x4b8c2ac
        private static readonly int IsShadowAcneFadeFixID = global::UnityEngine.Shader.PropertyToID("_IsShadowAcneFadeFix");
        private static readonly int SunLightMultiplierID = global::UnityEngine.Shader.PropertyToID("_SunLightMultiplier");

        // PORTED_RVA: 0x4b8b70c
        public void Init()
        {
            _fixedSunLightData = _fixedSunLightSystemData;
            SetDungeonMode(true);
            _qualitySetterVariant = global::Assets.Core.Game.Battle.Location.SunLight.PlatformDependentQualitySettersFactory.CreateBattleQualitySetterVariant(this);
            _qualitySetterVariant.SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Ultra);
            _fogEnabled = true;
            _shaderFogParamZID = global::UnityEngine.Shader.PropertyToID("_FogParamZ");
            _shaderFogParamWID = global::UnityEngine.Shader.PropertyToID("_FogParamW");
            if (SunLightSystemData != null)
            {
                SetupDayTime(_currentTime);
            }
            global::UnityEngine.Shader.SetGlobalFloat(_shaderFogParamZID, -1f / (_fogDistance.y - _fogDistance.x));
            global::UnityEngine.Shader.SetGlobalFloat(_shaderFogParamWID, _fogDistance.y / (_fogDistance.y - _fogDistance.x));
            _initialized = true;
        }

        // PORTED_RVA: 0x4b8bb74
        public void SetCurentTime(float time)
        {
            _currentTime = time;
            _lightRotationOverride = false;
        }

        // PORTED_RVA: 0x4b8bb80
        public void SetSunLightSystemData(global::SunLightSystemData data)
        {
            SunLightSystemData = data;
        }

        // PORTED_RVA: 0x4b8bb88
        public void SetRotationOverride(bool value)
        {
            _lightRotationOverride = value;
        }

        // PORTED_RVA: 0x4b8bb90
        public override void SetFogEnabled(bool enable)
        {
            if (enable)
            {
                global::UnityEngine.Shader.EnableKeyword("FOG");
                global::UnityEngine.Shader.SetGlobalFloat("_FarFogPower", 1f);
            }
            else
            {
                global::UnityEngine.Shader.DisableKeyword("FOG");
                global::UnityEngine.Shader.SetGlobalFloat("_FarFogPower", 0f);
            }
            _fogEnabled = enable;
        }

        // PORTED_RVA: 0x4b8bc24
        public override void Dispose()
        {
            if (MobileAO != null)
            {
                MobileAO.Dispose();
            }
        }

        // PORTED_RVA: 0x4b8bca8
        protected override void SetGameManagerUIMode(bool state)
        {
        }

        // PORTED_RVA: 0x4b8bcac
        protected override void UpdateLightColor(float currentTime)
        {
            float normalizedTime = currentTime / 24f;
            if (!_lightRotationOverride)
            {
                SunLight.transform.rotation = global::UnityEngine.Quaternion.Euler(
                    SunLightSystemData.RotationX.Evaluate(normalizedTime),
                    SunLightSystemData.RotationY.Evaluate(normalizedTime),
                    0f);
                _lightMarker.eulerAngles = new global::UnityEngine.Vector3(0f, SunLightSystemData.RotationY.Evaluate(normalizedTime), 0f);
            }
            if (NeedLightLerp && SunLightSystemDataToLerp != null)
            {
                _fogDistance = global::UnityEngine.Vector2.Lerp(SunLightSystemData.FogDistance, SunLightSystemDataToLerp.FogDistance, LightLerpValue);
            }
            else
            {
                _fogDistance = SunLightSystemData.FogDistance;
            }
            SunLight.shadowStrength = SunLightSystemData.ShadowOpacity.Evaluate(normalizedTime);
            global::UnityEngine.Shader.SetGlobalFloat(IsShadowAcneFadeFixID, SunLightSystemData.IsShadowAcneFaded ? 1f : 0f);
            global::UnityEngine.Shader.SetGlobalFloat(SunLightMultiplierID, SunLightSystemData.SunLightMultiplier);
            SetupDayTime(currentTime);
            SetFogDistanceScale(1f);
        }

        // PORTED_RVA: 0x4b8c0d0
        private void Start()
        {
            Init();
        }

        // PORTED_RVA: 0x4b8c0d4
        private void Update()
        {
            if (!SunLight.enabled)
            {
                SunLight.enabled = true;
            }
            UpdateLightColor(_currentTime);
            UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4b8c1a8
        public CASSunLightSystem()
        {
        }
    }
}
