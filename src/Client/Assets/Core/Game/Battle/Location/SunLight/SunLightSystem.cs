// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.SunLightSystem
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class SunLightSystem : global::Assets.Core.Game.ControllerBase
    {
        protected readonly struct FogSettings
        {
            public readonly global::UnityEngine.Vector2 Distance;
            public readonly global::UnityEngine.Color Color;

            // PORTED_RVA: 0x4b8f44c
            public FogSettings(global::UnityEngine.Vector2 distance, global::UnityEngine.Color color)
            {
                Distance = distance;
                Color = color;
            }

            // PORTED_RVA: 0x4b8f2f4
            public static global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings Lerp(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings from, global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings to, float t)
            {
                return new global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings(
                    global::UnityEngine.Vector2.Lerp(from.Distance, to.Distance, t),
                    global::UnityEngine.Color.Lerp(from.Color, to.Color, t));
            }
        }

        public global::UnityEngine.Light SunLight;
        public global::UnityEngine.Camera ViewCamera;
        public global::UnityEngine.Light PointLight;
        public float LocationSize;
        public global::SunLightSystemData SunLightSystemData;
        public global::MobileAO MobileAO;
        public float ShadowDistance = 25f;
        [global::UnityEngine.HeaderAttribute("LerpToTarget")]
        public global::SunLightSystemData SunLightSystemDataToLerp;
        public bool NeedLightLerp;
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float LightLerpValue;
        protected global::UnityEngine.Vector2 _fogDistance = new global::UnityEngine.Vector2(25f, 35f);
        protected bool _isShadowAcneFadeFix;
        private static bool _isManualFogColor = false;
        private static global::UnityEngine.Color _fogColor = global::UnityEngine.Color.white;
        protected bool _initialized;
        protected bool _fogEnabled;
        protected static int _shaderFogParamZID;
        protected static int _shaderFogParamWID;
        protected static int _shaderFogColorID;
        protected global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData _fixedSunLightData;
        protected global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant _qualitySetterVariant;
        private global::System.Nullable<global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset> _defaultFixedSunLightInfo;
        private bool _dungeonMode;
        private global::Assets.Core.Manager.GameManager _manager;
        private static int _shaderFogNearID;
        private static int _shaderFogFarID;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private bool _innerDungeonMode;
        private float _cachedIntensity;
        private global::UnityEngine.Quaternion _cachedRotation;
        private bool _prevUiState;
        private static int _sunLightDataID;
        private static int _sunLightColorID;
        private static int _isShadowAcneFadeFixID;
        private static int _sunLightMultiplierID;
        private readonly global::UnityEngine.Vector3[] _frustumCorners = new global::UnityEngine.Vector3[8];
        private global::UnityEngine.Vector4 _sunLightData = global::UnityEngine.Vector4.zero;
        private global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset _urpAsset;
        private float _originalShadowDistance;
        private bool _hasOriginalShadowDistance;
        private float _focusRadius;
        private const float ShadowDistanceUpdateThreshold = 1f;
        private bool _hasCachedFogUniforms;
        private float _cachedFogScale;
        private global::UnityEngine.Vector2 _cachedFogDistance;
        private global::UnityEngine.Color _cachedFogColor;

        // PORTED_RVA: 0x4b8e700
        // PORTED_RVA: 0x4b8e708
        public bool IsCustomShadowDistance { get; set; }

        public bool CurrentState
        {
            // PORTED_RVA: 0x4b8e710
            get => _prevUiState;
        }

        // PORTED_RVA: 0x4b8e718
        private void QualityChangedOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality> self, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality oldItem, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality newItem)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = _qualitySetterVariant.SetQuality(newItem);
            _fogEnabled = callbackData.EnabledShaderKeywords.Contains("FOG");
            global::UnityEngine.Shader.SetGlobalFloat("_FarFogPower", _fogEnabled ? 1f : 0f);
        }

        // PORTED_RVA: 0x4b8b960
        protected void SetDungeonMode(bool enable)
        {
            _dungeonMode = enable;
            bool fogEnabled = !enable;
            if (_fixedSunLightData != null)
            {
                fogEnabled |= _fixedSunLightData.FogEnabled;
            }
            SetFogEnabled(fogEnabled);
            if (!enable)
            {
                return;
            }
            SetFixedSunLightPreset(new global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset(_fixedSunLightData));
            SunLight.enabled = true;
            if (SunLight.shadows == global::UnityEngine.LightShadows.None)
            {
                SunLight.shadows = global::UnityEngine.LightShadows.Soft;
            }
        }

        // PORTED_RVA: 0x4b8ea8c
        public void OverrideFixedSunLightData(string assetName)
        {
            if (!_defaultFixedSunLightInfo.HasValue)
            {
                global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset preset =
                    new global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset(GetFixedSunLightData(assetName));
                _defaultFixedSunLightInfo = new global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset(
                    PointLight,
                    SunLight,
                    ViewCamera,
                    _fogColor,
                    _fogEnabled,
                    _fogDistance,
                    _isShadowAcneFadeFix,
                    _isManualFogColor);
                SetFixedSunLightPreset(preset);
            }
        }

        // PORTED_RVA: 0x4b8ecac
        public void ResetOverridenFixedSunLightData()
        {
            if (_defaultFixedSunLightInfo.HasValue)
            {
                SetFixedSunLightPreset(_defaultFixedSunLightInfo.Value);
                _defaultFixedSunLightInfo = null;
            }
        }

        // PORTED_RVA: 0x4b8ed48
        private void SetFixedSunLight(string assetName)
        {
            _fixedSunLightData = GetFixedSunLightData(assetName);
        }

        // PORTED_RVA: 0x4b8ec3c
        private global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData GetFixedSunLightData(string assetName)
        {
            return _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other)
                .GetLoadedOrGet<global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData>(assetName);
        }

        // PORTED_RVA: 0x4b8e834
        private void SetFixedSunLightPreset(global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset preset)
        {
            if (ViewCamera != null)
            {
                ViewCamera.backgroundColor = preset.BackgroundColor;
            }
            PointLight.enabled = preset.EnablePointLight;
            SunLight.color = preset.SunLightColor;
            SunLight.intensity = preset.SunLightIntensity;
            SunLight.transform.rotation = global::UnityEngine.Quaternion.Euler(preset.SunLightRotation);
            SetEnvironmentColors(preset.SkyColor, preset.EquatorColor, preset.GroundColor);
            SunLight.shadowStrength = preset.ShadowStrength;
            SetFogEnabled(preset.FogEnabled);
            _fogDistance = preset.FogDistance;
            _fogColor = preset.FogColor;
            _isManualFogColor = preset.IsManualFogColor;
            _isShadowAcneFadeFix = preset.IsShadowsAcneFaded;
            UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4b8ede0
        public void UpdateFixedSunLight()
        {
            SetFixedSunLightPreset(new global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset(_fixedSunLightData));
        }

        // PORTED_RVA: 0x4b8ee2c
        public virtual void SetFogEnabled(bool enable)
        {
            if (_dungeonMode && (_fixedSunLightData == null || !_fixedSunLightData.FogEnabled))
            {
                enable = false;
            }
            if (_manager.QualityChanged.Item != global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low &&
                _manager.QualityChanged.Item != global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow &&
                enable)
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

        // PORTED_RVA: 0x4b8bf24
        public void SetFogDistanceScale(float fogDistanceScale)
        {
            global::UnityEngine.Color fogColor = _isManualFogColor ? _fogColor : global::UnityEngine.RenderSettings.ambientSkyColor;
            if (_hasCachedFogUniforms &&
                global::UnityEngine.Mathf.Abs(_cachedFogScale - fogDistanceScale) < 1e-4f &&
                _cachedFogDistance == _fogDistance &&
                _cachedFogColor == fogColor)
            {
                return;
            }
            _hasCachedFogUniforms = true;
            _cachedFogScale = fogDistanceScale;
            _cachedFogDistance = _fogDistance;
            _cachedFogColor = fogColor;

            float near = _fogDistance.x * fogDistanceScale;
            float far = _fogDistance.y * fogDistanceScale;
            int paramZId = _shaderFogParamZID != 0 ? _shaderFogParamZID : global::UnityEngine.Shader.PropertyToID("_FogParamZ");
            int paramWId = _shaderFogParamWID != 0 ? _shaderFogParamWID : global::UnityEngine.Shader.PropertyToID("_FogParamW");
            float range = far - near;
            global::UnityEngine.Shader.SetGlobalFloat(paramZId, -1f / range);
            global::UnityEngine.Shader.SetGlobalFloat(paramWId, far / range);
            global::UnityEngine.Shader.SetGlobalColor(_shaderFogColorID, fogColor);
        }

        // PORTED_RVA: 0x4b8efc4
        protected void SetupFog(global::SunLightSystemDayTime dayTime)
        {
            ApplyFogSettings(GetDayTimeFogSettings(dayTime));
        }

        // PORTED_RVA: 0x4b8f244
        protected void SetupFog(global::SunLightSystemDayTime fromTime, global::SunLightSystemDayTime toTime, float t)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings fromSettings = GetDayTimeFogSettings(fromTime);
            global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings toSettings = GetDayTimeFogSettings(toTime);
            ApplyFogSettings(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings.Lerp(fromSettings, toSettings, t));
        }

        // PORTED_RVA: 0x4b8eff0
        private global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings GetDayTimeFogSettings(global::SunLightSystemDayTime dayTime)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings fogSettings = GetFogSettings(SunLightSystemData, dayTime);
            if (NeedLightLerp && SunLightSystemDataToLerp != null)
            {
                global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings targetFogSettings = GetFogSettings(SunLightSystemDataToLerp, dayTime);
                return global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings.Lerp(fogSettings, targetFogSettings, LightLerpValue);
            }
            return fogSettings;
        }

        // PORTED_RVA: 0x4b8f138
        private void ApplyFogSettings(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings fogSettings)
        {
            _fogDistance = fogSettings.Distance;
            _isManualFogColor = !ReferenceEquals(SunLightSystemData, null) && SunLightSystemData.IsManualFogColor;
            if (!_isManualFogColor)
            {
                global::UnityEngine.RenderSettings.ambientSkyColor = fogSettings.Color;
            }
            _fogColor = _isManualFogColor ? fogSettings.Color : global::UnityEngine.RenderSettings.ambientSkyColor;
        }

        // PORTED_RVA: 0x4b8f348
        private static global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings GetFogSettings(global::SunLightSystemData data, global::SunLightSystemDayTime dayTime)
        {
            global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData dayTimeData = data.GetDayTimeData(dayTime);
            if (dayTimeData == null)
            {
                return new global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings(data.FogDistance, global::UnityEngine.RenderSettings.ambientSkyColor);
            }
            if (data.OverrideFogByDayTime)
            {
                return new global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings(dayTimeData.FogDistance, dayTimeData.FogColor);
            }
            return new global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem.FogSettings(
                data.FogDistance,
                dayTimeData.GetColor(global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SkyColor));
        }

        // PORTED_RVA: 0x4b8f45c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::UnityEngine.Transform mainCameraTransform, global::UnityEngine.GameObject locationObject, float locationSize, bool needAO, string fixedSunLightDataAsset)
        {
            _manager = manager;
            ResolveRenderingReferences(mainCameraTransform);
            _manager.QualityChanged.Selected += QualityChangedOnSelected;
            _qualitySetterVariant = global::Assets.Core.Game.Battle.Location.SunLight.PlatformDependentQualitySettersFactory.CreateBattleQualitySetterVariant(this);
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = _qualitySetterVariant.SetQuality(manager.QualityChanged.Item);
            _shaderFogParamZID = global::UnityEngine.Shader.PropertyToID("_FogParamZ");
            _shaderFogParamWID = global::UnityEngine.Shader.PropertyToID("_FogParamW");
            _shaderFogColorID = global::UnityEngine.Shader.PropertyToID("_FogColor");
            if (!string.IsNullOrEmpty(fixedSunLightDataAsset))
            {
                SetFixedSunLight(fixedSunLightDataAsset);
                SetDungeonMode(true);
            }
            else
            {
                _fogEnabled = callbackData.EnabledShaderKeywords.Contains("FOG");
                if (SunLightSystemData != null)
                {
                    _isShadowAcneFadeFix = SunLightSystemData.IsShadowAcneFaded;
                    SetupDayTime(manager.DayNightTimeManager.CurrentTime);
                }
                else
                {
                    _isShadowAcneFadeFix = false;
                }
            }
            global::UnityEngine.Shader.SetGlobalFloat(_shaderFogParamZID, -1f / (_fogDistance.y - _fogDistance.x));
            global::UnityEngine.Shader.SetGlobalFloat(_shaderFogParamWID, _fogDistance.y / (_fogDistance.y - _fogDistance.x));
            global::UnityEngine.Shader.SetGlobalFloat("_FarFogPower", _fogEnabled ? 1f : 0f);
            _sunLightDataID = global::UnityEngine.Shader.PropertyToID("_SunLightData");
            _sunLightColorID = global::UnityEngine.Shader.PropertyToID("_SunLightColor");
            _isShadowAcneFadeFixID = global::UnityEngine.Shader.PropertyToID("_IsShadowAcneFadeFix");
            _sunLightMultiplierID = global::UnityEngine.Shader.PropertyToID("_SunLightMultiplier");
            UpdateSunLightRendering();
            _initialized = true;
        }

        // PORTED_RVA: 0x4b8facc
        private void OnSetUiLight()
        {
            SetUiLight(true);
        }

        // PORTED_RVA: 0x4b8fda8
        private void OnResetUiLight()
        {
            SetUiLight(false);
        }

        // PORTED_RVA: 0x4b8fdb0
        public void Deinitialize()
        {
            _initialized = false;
        }

        // PORTED_RVA: 0x4b8fdb8
        public void OnDestroy()
        {
            _initialized = false;
            RestoreUrpShadowDistance();
        }

        // PORTED_RVA: 0x4b8fe58
        public override void Dispose()
        {
            _initialized = false;
            RestoreUrpShadowDistance();
            if (MobileAO != null)
            {
                MobileAO.Dispose();
            }
            _manager.QualityChanged.Selected -= QualityChangedOnSelected;
        }

        // PORTED_RVA: 0x4b8ff60
        protected virtual void SetGameManagerUIMode(bool state)
        {
            _manager.DayNightTimeManager.SetUiMode(state);
        }

        // PORTED_RVA: 0x4b8fad4
        public void SetUiLight(bool state)
        {
            if (state)
            {
                _innerDungeonMode = _dungeonMode;
                SetGameManagerUIMode(true);
                if (_dungeonMode)
                {
                    SetDungeonMode(false);
                }
                _cachedRotation = SunLight.transform.rotation;
                _cachedIntensity = SunLight.intensity;
                SunLight.intensity = 1.2f;
                SunLight.transform.rotation = global::UnityEngine.Quaternion.Euler(30.6f, -16.4f, 5.98f);
                SunLight.color = new global::UnityEngine.Color(0.9f, 0.9f, 0.9f, 1f);
                SetEnvironmentColors(
                    global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData.FixedSkyColor,
                    global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData.FixedEquatorColor,
                    global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData.FixedGroundColor);
                PointLight.intensity = 0f;
                PointLight.enabled = false;
                UpdateSunLightRendering();
            }
            else
            {
                SetGameManagerUIMode(false);
                UpdateLightColor(_manager.DayNightTimeManager.CurrentTime);
                if (_innerDungeonMode)
                {
                    SetDungeonMode(true);
                }
                if (_prevUiState)
                {
                    SunLight.transform.rotation = _cachedRotation;
                    SunLight.intensity = _cachedIntensity;
                    UpdateSunLightRendering();
                }
            }
            _prevUiState = state;
        }

        // PORTED_RVA: 0x4b8ff88
        private void Update()
        {
            if (!_initialized)
            {
                return;
            }
            UpdateLightColor(_manager.DayNightTimeManager.CurrentTime);
            UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4b8ffd4
        protected virtual void UpdateLightColor(float currentTime)
        {
            if (_dungeonMode || _manager.DayNightTimeManager.UiMode || SunLight == null || SunLightSystemData == null)
            {
                return;
            }
            float normalizedTime = currentTime / 24f;
            SunLight.transform.rotation = global::UnityEngine.Quaternion.Euler(
                SunLightSystemData.RotationX.Evaluate(normalizedTime),
                SunLightSystemData.RotationY.Evaluate(normalizedTime),
                0f);
            SunLight.shadowStrength = SunLightSystemData.ShadowOpacity.Evaluate(normalizedTime);
            global::UnityEngine.Shader.SetGlobalFloat(_isShadowAcneFadeFixID, SunLightSystemData.IsShadowAcneFaded ? 1f : 0f);
            global::UnityEngine.Shader.SetGlobalFloat(_sunLightMultiplierID, SunLightSystemData.SunLightMultiplier);
            SetupDayTime(currentTime);
        }

        // PORTED_RVA: 0x4b8baec
        protected void SetupDayTime(float time)
        {
            if (time >= 8f)
            {
                if (time < 17f)
                {
                    if (time < 16f)
                    {
                        SetupDay();
                    }
                    else
                    {
                        SetupFromDayToEvening(time);
                    }
                    return;
                }
                if (time < 20f)
                {
                    if (time >= 18f)
                    {
                        SetupFromDarkestNightToNight(time);
                    }
                    else
                    {
                        SetupFromEveningToDarkestNight(time);
                    }
                    return;
                }
            }
            else if (time >= 6f)
            {
                if (time < 7f)
                {
                    SetupFromDarkestNightToMorning(time);
                }
                else
                {
                    SetupFromMorningToDay(time);
                }
                return;
            }
            else if (time >= 4f)
            {
                SetupFromNightToDarkestNight(time);
                return;
            }
            SetupNight(time);
        }

        // PORTED_RVA: 0x4b901f0
        private void SetupNight(float currentTime)
        {
            SetSunColor(global::SunLightSystemDayTime.Night);
            PointLight.enabled = true;
            PointLight.intensity = 2.3f;
            SetupEnvironmentColors(global::SunLightSystemDayTime.Night);
            SetupFog(global::SunLightSystemDayTime.Night);
        }

        // PORTED_RVA: 0x4b906f4
        private void SetupTransitionTime(float time, global::SunLightSystemDayTime dataFrom, global::SunLightSystemDayTime dataTo)
        {
            SetSunColor(dataFrom, dataTo, time);
            SetupEnvironmentColors(dataFrom, dataTo, time);
            SetupFog(dataFrom, dataTo, time);
        }

        // PORTED_RVA: 0x4b90268
        private void SetupFromNightToDarkestNight(float currentTime)
        {
            PointLight.enabled = true;
            float t = (currentTime - 4f) * 0.5f;
            PointLight.intensity = global::UnityEngine.Mathf.Lerp(2.3f, 2.875f, t);
            SetupTransitionTime(t, global::SunLightSystemDayTime.Night, global::SunLightSystemDayTime.DarkestNight);
        }

        // PORTED_RVA: 0x4b902f8
        private void SetupFromDarkestNightToMorning(float currentTime)
        {
            PointLight.enabled = true;
            float t = currentTime - 6f;
            PointLight.intensity = global::UnityEngine.Mathf.Lerp(2.875f, 0f, t);
            SetupTransitionTime(t, global::SunLightSystemDayTime.DarkestNight, global::SunLightSystemDayTime.Morning);
        }

        // PORTED_RVA: 0x4b90374
        private void SetupFromMorningToDay(float currentTime)
        {
            PointLight.enabled = false;
            float t = currentTime - 7f;
            PointLight.intensity = 0f;
            SetupTransitionTime(t, global::SunLightSystemDayTime.Morning, global::SunLightSystemDayTime.Day);
        }

        // PORTED_RVA: 0x4b903d4
        private void SetupDay()
        {
            SetSunColor(global::SunLightSystemDayTime.Day);
            PointLight.enabled = false;
            PointLight.intensity = 0f;
            SetupEnvironmentColors(global::SunLightSystemDayTime.Day);
            SetupFog(global::SunLightSystemDayTime.Day);
        }

        // PORTED_RVA: 0x4b90448
        private void SetupFromDayToEvening(float currentTime)
        {
            PointLight.enabled = false;
            float t = currentTime - 16f;
            PointLight.intensity = 0f;
            SetupTransitionTime(t, global::SunLightSystemDayTime.Day, global::SunLightSystemDayTime.Evening);
        }

        // PORTED_RVA: 0x4b904a8
        private void SetupFromEveningToDarkestNight(float currentTime)
        {
            PointLight.enabled = true;
            float t = currentTime - 17f;
            PointLight.intensity = global::UnityEngine.Mathf.Lerp(0f, 2.875f, t);
            SetupTransitionTime(t, global::SunLightSystemDayTime.Evening, global::SunLightSystemDayTime.DarkestNight);
        }

        // PORTED_RVA: 0x4b90528
        private void SetupFromDarkestNightToNight(float currentTime)
        {
            PointLight.enabled = true;
            float t = (currentTime - 18f) * 0.5f;
            PointLight.intensity = global::UnityEngine.Mathf.Lerp(2.875f, 2.3f, t);
            SetupTransitionTime(t, global::SunLightSystemDayTime.DarkestNight, global::SunLightSystemDayTime.Night);
        }

        // PORTED_RVA: 0x4b90a2c
        private global::UnityEngine.Color GetDayTimeColor(global::SunLightSystemDayTime dayTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType colorType)
        {
            global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData dayTimeData = SunLightSystemData.GetDayTimeData(dayTime);
            if (NeedLightLerp && SunLightSystemDataToLerp != null)
            {
                global::Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData lerpData = SunLightSystemDataToLerp.GetDayTimeData(dayTime);
                return global::UnityEngine.Color.Lerp(dayTimeData.GetColor(colorType), lerpData.GetColor(colorType), LightLerpValue);
            }
            return dayTimeData.GetColor(colorType);
        }

        // PORTED_RVA: 0x4b905b4
        private void SetSunColor(global::SunLightSystemDayTime time)
        {
            SunLight.color = GetDayTimeColor(time, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SunColor);
        }

        // PORTED_RVA: 0x4b90748
        private void SetSunColor(global::SunLightSystemDayTime fromTime, global::SunLightSystemDayTime toTime, float t)
        {
            global::UnityEngine.Color fromColor = GetDayTimeColor(fromTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SunColor);
            global::UnityEngine.Color toColor = GetDayTimeColor(toTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SunColor);
            SunLight.color = global::UnityEngine.Color.Lerp(fromColor, toColor, t);
        }

        // PORTED_RVA: 0x4b905dc
        private void SetupEnvironmentColors(global::SunLightSystemDayTime time)
        {
            SetEnvironmentColors(
                GetDayTimeColor(time, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SkyColor),
                GetDayTimeColor(time, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.EquatorColor),
                GetDayTimeColor(time, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.GroundColor));
        }

        // PORTED_RVA: 0x4b90800
        private void SetupEnvironmentColors(global::SunLightSystemDayTime fromTime, global::SunLightSystemDayTime toTime, float t)
        {
            global::UnityEngine.Color skyFrom = GetDayTimeColor(fromTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SkyColor);
            global::UnityEngine.Color skyTo = GetDayTimeColor(toTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.SkyColor);
            global::UnityEngine.Color equatorFrom = GetDayTimeColor(fromTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.EquatorColor);
            global::UnityEngine.Color equatorTo = GetDayTimeColor(toTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.EquatorColor);
            global::UnityEngine.Color groundFrom = GetDayTimeColor(fromTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.GroundColor);
            global::UnityEngine.Color groundTo = GetDayTimeColor(toTime, global::Client.Game.Battle.Location.SunLight.SunLightSystemColorType.GroundColor);
            SetEnvironmentColors(
                global::UnityEngine.Color.Lerp(skyFrom, skyTo, t),
                global::UnityEngine.Color.Lerp(equatorFrom, equatorTo, t),
                global::UnityEngine.Color.Lerp(groundFrom, groundTo, t));
        }

        // PORTED_RVA: 0x4b8ed68
        public static void SetEnvironmentColors(global::UnityEngine.Color skyColor, global::UnityEngine.Color equatorColor, global::UnityEngine.Color groundColor)
        {
            global::UnityEngine.RenderSettings.ambientSkyColor = skyColor;
            global::UnityEngine.RenderSettings.ambientEquatorColor = equatorColor;
            global::UnityEngine.RenderSettings.ambientGroundColor = groundColor;
        }

        // PORTED_RVA: 0x4b8c128
        public void UpdateSunLightRendering()
        {
            if (SunLight == null)
            {
                return;
            }
            UpdateDirectLightShaderData();
            UpdateUrpShadowDistance();
        }

        // PORTED_RVA: 0x4b8f91c
        private void ResolveRenderingReferences(global::UnityEngine.Transform mainCameraTransform)
        {
            if (SunLight == null)
            {
                global::UnityEngine.Light[] lights = GetComponentsInChildren<global::UnityEngine.Light>(true);
                for (int i = 0; i < lights.Length; i++)
                {
                    if (lights[i].type == global::UnityEngine.LightType.Directional)
                    {
                        SunLight = lights[i];
                        break;
                    }
                }
            }
            if (ViewCamera == null && mainCameraTransform != null)
            {
                ViewCamera = mainCameraTransform.GetComponentInChildren<global::UnityEngine.Camera>(true);
            }
        }

        // PORTED_RVA: 0x4b90b8c
        private void UpdateDirectLightShaderData()
        {
            if (_sunLightDataID == 0)
            {
                _sunLightDataID = global::UnityEngine.Shader.PropertyToID("_SunLightData");
            }
            if (_sunLightColorID == 0)
            {
                _sunLightColorID = global::UnityEngine.Shader.PropertyToID("_SunLightColor");
            }
            if (_isShadowAcneFadeFixID == 0)
            {
                _isShadowAcneFadeFixID = global::UnityEngine.Shader.PropertyToID("_IsShadowAcneFadeFix");
            }
            if (_sunLightMultiplierID == 0)
            {
                _sunLightMultiplierID = global::UnityEngine.Shader.PropertyToID("_SunLightMultiplier");
            }
            global::UnityEngine.Vector3 dir = -SunLight.transform.forward;
            _sunLightData.x = dir.x;
            _sunLightData.y = dir.y;
            _sunLightData.z = dir.z;
            global::UnityEngine.Shader.SetGlobalVector(_sunLightDataID, _sunLightData);
            global::UnityEngine.Shader.SetGlobalColor(_sunLightColorID, SunLight.color * SunLight.intensity);
            global::UnityEngine.Shader.SetGlobalFloat(_isShadowAcneFadeFixID, _isShadowAcneFadeFix ? 1f : 0f);
            global::UnityEngine.Shader.SetGlobalFloat(_sunLightMultiplierID, SunLightSystemData.SunLightMultiplier);
        }

        // PORTED_RVA: 0x4b90e8c
        private void UpdateUrpShadowDistance()
        {
            if (ViewCamera == null || !CheckURPAsset())
            {
                return;
            }
            UpdateFocusRadius();
            float targetShadowDistance = _focusRadius * 4f;
            if (global::UnityEngine.Mathf.Abs(_urpAsset.shadowDistance - targetShadowDistance) > ShadowDistanceUpdateThreshold)
            {
                if (!_hasOriginalShadowDistance)
                {
                    _originalShadowDistance = _urpAsset.shadowDistance;
                    _hasOriginalShadowDistance = true;
                }
                _urpAsset.shadowDistance = targetShadowDistance;
            }
        }

        // PORTED_RVA: 0x4b8fdc0
        private void RestoreUrpShadowDistance()
        {
            if (_urpAsset != null && _hasOriginalShadowDistance)
            {
                _urpAsset.shadowDistance = _originalShadowDistance;
            }
            _hasOriginalShadowDistance = false;
            _urpAsset = null;
        }

        // PORTED_RVA: 0x4b90f58
        private bool CheckURPAsset()
        {
            global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset current =
                global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if (_urpAsset != current)
            {
                RestoreUrpShadowDistance();
                _urpAsset = current;
            }
            return _urpAsset != null;
        }

        // PORTED_RVA: 0x4b91078
        private void UpdateFocusRadius()
        {
            FindFrustumCorners(ShadowDistance * 0.9f, ShadowDistance);
            for (int i = 0; i < _frustumCorners.Length; i++)
            {
                _frustumCorners[i] = ViewCamera.ViewportToWorldPoint(_frustumCorners[i]);
            }
            global::UnityEngine.Vector3 diag = ViewCamera.transform.InverseTransformVector(_frustumCorners[0] - _frustumCorners[6]);
            float aspect = ViewCamera.aspect;
            if (aspect > 0f && aspect < 1.7777778f)
            {
                diag.x *= 1.7777778f / aspect;
            }
            _focusRadius = diag.magnitude * 0.5f;
        }

        // PORTED_RVA: 0x4b9120c
        private void FindFrustumCorners(float nearDistance, float farDistance)
        {
            _frustumCorners[0] = new global::UnityEngine.Vector3(0f, 1f, nearDistance);
            _frustumCorners[1] = new global::UnityEngine.Vector3(1f, 1f, nearDistance);
            _frustumCorners[2] = new global::UnityEngine.Vector3(1f, 0f, nearDistance);
            _frustumCorners[3] = new global::UnityEngine.Vector3(0f, 0f, nearDistance);
            _frustumCorners[4] = new global::UnityEngine.Vector3(0f, 1f, farDistance);
            _frustumCorners[5] = new global::UnityEngine.Vector3(1f, 1f, farDistance);
            _frustumCorners[6] = new global::UnityEngine.Vector3(1f, 0f, farDistance);
            _frustumCorners[7] = new global::UnityEngine.Vector3(0f, 0f, farDistance);
        }

        // PORTED_RVA: 0x4b91310
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _isManualFogColor = false;
            _fogColor = global::UnityEngine.Color.white;
        }

        // PORTED_RVA: 0x4b8c1fc
        public SunLightSystem()
        {
        }
    }
}
