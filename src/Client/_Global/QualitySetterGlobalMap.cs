// PORTED_CLASS: QualitySetterGlobalMap
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.ExecuteInEditMode]
public class QualitySetterGlobalMap : global::QualitySetter
{
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.Light SunLight;
    public global::UnityEngine.Camera ViewCamera;
    [global::UnityEngine.HeaderAttribute("Shadow Distance By Zoom")]
    [global::UnityEngine.MinAttribute(0)]
    [global::UnityEngine.SerializeField]
    private float _minShadowDistance = 35f;
    [global::UnityEngine.MinAttribute(0)]
    [global::UnityEngine.SerializeField]
    private float _maxShadowDistance = 110f;
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.GameObject Clouds;
    public global::UnityEngine.Texture2D _cloudTexture;
    public global::UnityEngine.Vector4 _cloudTileOffset = new global::UnityEngine.Vector4(0.01f, 0.01f, 0.1f, 0.25f);
    public global::System.Collections.Generic.List<global::UnityEngine.GameObject> WallLinesObjects;
    private global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant _qualitySetterVariant;
    private global::UnityEngine.Vector4 _sunLightData = global::UnityEngine.Vector4.zero;
    private static int _sunLightDataID;
    private static int _sunLightColorID;
    private global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset _overriddenShadowDistanceAsset;
    private float _originalShadowDistance;
    private float _zoomPosition = 1f;
    private const float ShadowDistanceUpdateThreshold = 0.01f;
    private const float ReferenceAspect = 1.7777778f;
    private const float FrustumNearDistanceRatio = 0.9f;

    // PORTED_RVA: 0x44bcac8
    public override void Init(global::Assets.Core.Manager.GameManager manager)
    {
        base.Init(manager);
        _qualitySetterVariant = global::Assets.Core.Game.Battle.Location.SunLight.PlatformDependentQualitySettersFactory.CreateGlobalMapQualitySetterVariant(this);
        _qualitySetterVariant.SetQuality(_manager.QualityChanged.Item);
        ApplyShadowDistance();
        InitShadersValue();
    }

    // PORTED_RVA: 0x44bce40
    public override void QualityChangedOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality> self, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality oldItem, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality newItem)
    {
        _qualitySetterVariant.SetQuality(newItem);
        ApplyShadowDistance();
    }

    // PORTED_RVA: 0x44bcd28
    private void InitShadersValue()
    {
        _shaderFogColorID = global::UnityEngine.Shader.PropertyToID("_FogColor");
        _shaderFogParamZID = global::UnityEngine.Shader.PropertyToID("_FogParamZ");
        _shaderFogParamWID = global::UnityEngine.Shader.PropertyToID("_FogParamW");
        SetGlobalMapFog(FogColor, FogDistance.x, FogDistance.y);
        global::UnityEngine.Shader.SetGlobalTexture("_CloudShadowTex", _cloudTexture);
        global::UnityEngine.Shader.SetGlobalVector("_CloudShadowTex_ST", _cloudTileOffset);
        UpdateSunLightRendering();
    }

    // PORTED_RVA: 0x44bd0a8
    public void SetFogDistanceScale(float scale)
    {
        SetGlobalMapFog(FogColor, FogDistance.x, FogDistance.y, scale);
    }

    // PORTED_RVA: 0x44bd0bc
    public void SetShadowDistanceByZoom(float zoomPosition)
    {
        _zoomPosition = global::UnityEngine.Mathf.Clamp01(zoomPosition);
        UpdateShadowDistance();
    }

    // PORTED_RVA: 0x44bcef0
    private void SetGlobalMapFog(global::UnityEngine.Color color, float near, float far, float scale = 1f)
    {
        FogColor = color;
        FogDistance = new global::UnityEngine.Vector2(near, far);
        int fogColorID = _shaderFogColorID != 0 ? _shaderFogColorID : global::UnityEngine.Shader.PropertyToID("_FogColor");
        int fogParamZID = _shaderFogParamZID != 0 ? _shaderFogParamZID : global::UnityEngine.Shader.PropertyToID("_FogParamZ");
        int fogParamWID = _shaderFogParamWID != 0 ? _shaderFogParamWID : global::UnityEngine.Shader.PropertyToID("_FogParamW");
        global::UnityEngine.Shader.SetGlobalColor(fogColorID, FogColor);
        float scaledNear = FogDistance.x * scale;
        float scaledFar = FogDistance.y * scale;
        float diff = scaledFar - scaledNear;
        global::UnityEngine.Shader.SetGlobalFloat(fogParamZID, -1f / diff);
        global::UnityEngine.Shader.SetGlobalFloat(fogParamWID, scaledFar / diff);
    }

    // PORTED_RVA: 0x44bd1bc
    private void OnValidate()
    {
        SetGlobalMapFog(FogColor, FogDistance.x, FogDistance.y);
        global::UnityEngine.Shader.SetGlobalTexture("_CloudShadowTex", _cloudTexture);
        global::UnityEngine.Shader.SetGlobalVector("_CloudShadowTex_ST", _cloudTileOffset);
        UpdateSunLightRendering();
    }

    // PORTED_RVA: 0x44bd258
    public void SetEnableFog(bool enable)
    {
        if (enable && _manager.QualityChanged.Item != global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low && _manager.QualityChanged.Item != global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow)
        {
            global::UnityEngine.Shader.EnableKeyword("FOG");
            global::UnityEngine.Shader.SetGlobalFloat(global::UnityEngine.Shader.PropertyToID("_FarFogPower"), 1f);
        }
        else
        {
            global::UnityEngine.Shader.DisableKeyword("FOG");
            global::UnityEngine.Shader.SetGlobalFloat(global::UnityEngine.Shader.PropertyToID("_FarFogPower"), 0f);
        }
    }

    // PORTED_RVA: 0x44bd38c
    protected override void OnDispose()
    {
        RestoreShadowDistance();
    }

    // PORTED_RVA: 0x44bd42c
    private void OnDestroy()
    {
        RestoreShadowDistance();
    }

    // PORTED_RVA: 0x44bcbd0
    private void ApplyShadowDistance()
    {
        RestoreShadowDistance();
        _overriddenShadowDistanceAsset = global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (_overriddenShadowDistanceAsset != null)
        {
            _originalShadowDistance = _overriddenShadowDistanceAsset.shadowDistance;
            UpdateShadowDistance();
        }
    }

    // PORTED_RVA: 0x44bd0dc
    private void UpdateShadowDistance()
    {
        if (_overriddenShadowDistanceAsset != null)
        {
            float aspectScale = CalculateAspectScale();
            float min = _minShadowDistance * aspectScale;
            float max = global::UnityEngine.Mathf.Max(min, _maxShadowDistance * aspectScale);
            float target = global::UnityEngine.Mathf.Lerp(min, max, _zoomPosition);
            if (global::UnityEngine.Mathf.Abs(_overriddenShadowDistanceAsset.shadowDistance - target) > ShadowDistanceUpdateThreshold)
            {
                _overriddenShadowDistanceAsset.shadowDistance = global::UnityEngine.Mathf.Max(0f, target);
            }
        }
    }

    // PORTED_RVA: 0x44bd430
    private float CalculateAspectScale()
    {
        if (ViewCamera == null || ViewCamera.aspect <= 0f || ViewCamera.orthographic)
        {
            return 1f;
        }
        float aspect = global::UnityEngine.Mathf.Max(ViewCamera.aspect, ReferenceAspect);
        float tanHalfFov = global::UnityEngine.Mathf.Tan(ViewCamera.fieldOfView * global::UnityEngine.Mathf.Deg2Rad * 0.5f) * (1f + FrustumNearDistanceRatio);
        float tanSq = tanHalfFov * tanHalfFov;
        float nearTerm = (1f - FrustumNearDistanceRatio) * (1f - FrustumNearDistanceRatio);
        float currentDiag = global::UnityEngine.Mathf.Sqrt((aspect * aspect + 1f) * tanSq + nearTerm);
        float refDiag = global::UnityEngine.Mathf.Sqrt((ReferenceAspect * ReferenceAspect + 1f) * tanSq + nearTerm);
        return currentDiag / refDiag;
    }

    // PORTED_RVA: 0x44bd390
    private void RestoreShadowDistance()
    {
        if (_overriddenShadowDistanceAsset != null)
        {
            _overriddenShadowDistanceAsset.shadowDistance = _originalShadowDistance;
            _overriddenShadowDistanceAsset = null;
        }
    }

    // PORTED_RVA: 0x44bd030
    private void UpdateSunLightRendering()
    {
        if (SunLight != null)
        {
            UpdateDirectLightShaderData();
        }
    }

    // PORTED_RVA: 0x44bd570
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
        global::UnityEngine.Vector3 forward = SunLight.transform.forward;
        _sunLightData.x = -forward.x;
        _sunLightData.y = -forward.y;
        _sunLightData.z = -forward.z;
        global::UnityEngine.Shader.SetGlobalVector(_sunLightDataID, _sunLightData);
        global::UnityEngine.Shader.SetGlobalColor(_sunLightColorID, SunLight.color * SunLight.intensity);
    }

    // PORTED_RVA: 0x44bd6d4
    public QualitySetterGlobalMap()
    {
    }
}
