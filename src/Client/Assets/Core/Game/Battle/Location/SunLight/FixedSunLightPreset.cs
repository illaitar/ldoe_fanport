// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.FixedSunLightPreset
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public readonly struct FixedSunLightPreset
    {
        public readonly global::UnityEngine.Color BackgroundColor;
        public readonly bool EnablePointLight;
        public readonly global::UnityEngine.Color SunLightColor;
        public readonly float SunLightIntensity;
        public readonly global::UnityEngine.Vector3 SunLightRotation;
        public readonly global::UnityEngine.Color SkyColor;
        public readonly global::UnityEngine.Color EquatorColor;
        public readonly global::UnityEngine.Color GroundColor;
        public readonly bool FogEnabled;
        public readonly global::UnityEngine.Vector2 FogDistance;
        public readonly bool IsManualFogColor;
        public readonly global::UnityEngine.Color FogColor;
        public readonly float ShadowStrength;
        public readonly bool IsShadowsAcneFaded;

        // PORTED_RVA: 0x4b8dd30
        public FixedSunLightPreset(global::UnityEngine.Light pointLight, global::UnityEngine.Light sunLight, global::UnityEngine.Camera viewCamera, global::UnityEngine.Color fogColor, bool fogEnabled, global::UnityEngine.Vector2 fogDistance, bool isShadowsAcneFaded, bool isManualFogColor)
        {
            BackgroundColor = viewCamera != null ? viewCamera.backgroundColor : default(global::UnityEngine.Color);
            EnablePointLight = pointLight.enabled;
            SunLightColor = sunLight.color;
            SunLightIntensity = sunLight.intensity;
            SunLightRotation = sunLight.transform.rotation.eulerAngles;
            SkyColor = global::UnityEngine.RenderSettings.ambientSkyColor;
            EquatorColor = global::UnityEngine.RenderSettings.ambientEquatorColor;
            GroundColor = global::UnityEngine.RenderSettings.ambientGroundColor;
            FogEnabled = fogEnabled;
            FogDistance = fogDistance;
            FogColor = fogColor;
            IsManualFogColor = isManualFogColor;
            ShadowStrength = sunLight.shadowStrength;
            IsShadowsAcneFaded = isShadowsAcneFaded;
        }

        // PORTED_RVA: 0x4b8df24
        public FixedSunLightPreset(global::Assets.Core.Game.Battle.Location.SunLight.FixedSunLightSystemData data)
        {
            BackgroundColor = data.CameraBackgroundColor;
            EnablePointLight = data.EnablePointLight;
            SunLightColor = data.SunLightColor;
            SunLightIntensity = data.SunLightIntensity;
            SunLightRotation = data.SunLightRotation;
            SkyColor = data.SkyColor;
            EquatorColor = data.EquatorColor;
            GroundColor = data.GroundColor;
            FogEnabled = data.FogEnabled;
            FogDistance = data.FogDistance;
            IsManualFogColor = data.IsManualFogColor;
            FogColor = data.FogColor;
            ShadowStrength = data.ShadowStrength;
            IsShadowsAcneFaded = data.IsShadowAcneFaded;
        }
    }
}
