// PORTED_CLASS: MobileAO
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.ExecuteInEditMode]
public class MobileAO : global::UnityEngine.MonoBehaviour
{
    private const int TextureSize = 512;
    private static string _aoString = "AOStatic";
    public global::UnityEngine.LayerMask CastShadowLayers;
    [global::UnityEngine.RangeAttribute(0f, 1f)]
    public float AOOpacity = 1f;
    public float BlurSize = 0.6f;
    [global::UnityEngine.SpaceAttribute]
    public bool ShowDebug;
    private readonly global::Assets.Core.Any.Addressable.BundleLoader _loader = new global::Assets.Core.Any.Addressable.BundleLoader("");
    private global::UnityEngine.Material _blurMaterial;
    private int _aoTextureID;
    private int _aoBlurID;
    private int _aoOpacityID;
    private int _sunLigthDataID;
    private int _sunLightColorID;
    private global::UnityEngine.GameObject _AOCameraGO;
    private global::UnityEngine.Camera _AOCamera;
    private global::UnityEngine.RenderTexture _AOTexture;
    private global::UnityEngine.Shader _aoBakerShader;
    private bool _inited;

    // PORTED_RVA: 0x44bc468
    public MobileAO()
    {
    }

    // PORTED_RVA: 0x44bba98
    public void Init()
    {
        if (_inited || global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
        {
            return;
        }

        _inited = true;
        _aoTextureID = global::UnityEngine.Shader.PropertyToID("_AOTexture");
        _aoBlurID = global::UnityEngine.Shader.PropertyToID("_AOBlur");
        _aoOpacityID = global::UnityEngine.Shader.PropertyToID("_AOOpacity");
        _aoBakerShader = _loader.Get<global::UnityEngine.Shader>("shader_AOBaker");

        if (_blurMaterial == null)
        {
            _blurMaterial = new global::UnityEngine.Material(_loader.Get<global::UnityEngine.Shader>("shader_MobileAO"));
            _blurMaterial.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
        }

        if (_AOCameraGO == null)
        {
            _AOCameraGO = new global::UnityEngine.GameObject("_AO Camera");
            _AOCameraGO.transform.position = new global::UnityEngine.Vector3(0f, -1f, 0f);
            _AOCameraGO.transform.rotation = global::UnityEngine.Quaternion.Euler(-90f, 0f, 0f);
            _AOCameraGO.hideFlags = ShowDebug ? global::UnityEngine.HideFlags.DontSave : global::UnityEngine.HideFlags.HideAndDontSave;

            _AOCamera = _AOCameraGO.AddComponent<global::UnityEngine.Camera>();
            _AOCamera.renderingPath = global::UnityEngine.RenderingPath.Forward;
            _AOCamera.clearFlags = global::UnityEngine.CameraClearFlags.SolidColor;
            _AOCamera.backgroundColor = global::UnityEngine.Color.white;
            _AOCamera.depthTextureMode = global::UnityEngine.DepthTextureMode.None;
            _AOCamera.useOcclusionCulling = false;
            _AOCamera.allowMSAA = false;
            _AOCamera.orthographic = true;
            _AOCamera.depth = -100f;
            _AOCamera.aspect = 1f;
            _AOCamera.orthographicSize = global::UnityEngine.Shader.GetGlobalFloat("_WorldSize") * 0.5f;
            _AOCamera.SetReplacementShader(_aoBakerShader, _aoString);
            _AOCamera.enabled = false;
            AllocateTextures();
        }

        UpdateAO();
    }

    // PORTED_RVA: 0x44bbf2c
    private void AllocateTextures()
    {
        _AOTexture = new global::UnityEngine.RenderTexture(TextureSize, TextureSize, 0);
        _AOTexture.name = "MobileAO.AllocateTextures";
        _AOTexture.filterMode = global::UnityEngine.FilterMode.Bilinear;
        _AOTexture.useMipMap = false;
        _AOTexture.autoGenerateMips = false;
    }

    // PORTED_RVA: 0x44bc000
    public void UpdateAO()
    {
        if (!_inited)
        {
            return;
        }

        if (_AOTexture.width != TextureSize)
        {
            AllocateNewTexture();
        }

        _AOCamera.cullingMask = CastShadowLayers;
        global::UnityEngine.Shader.SetGlobalFloat(_aoOpacityID, 1f - AOOpacity);

        global::UnityEngine.RenderTexture temp = global::UnityEngine.RenderTexture.GetTemporary(_AOTexture.width, _AOTexture.height, 16);
        _AOCamera.targetTexture = temp;
        _AOCamera.Render();
        _AOCamera.targetTexture = null;

        _blurMaterial.SetFloat(_aoBlurID, BlurSize);
        _AOTexture.DiscardContents();
        global::UnityEngine.Graphics.Blit(temp, _AOTexture, _blurMaterial, 2);
        global::UnityEngine.RenderTexture.ReleaseTemporary(temp);

        global::UnityEngine.RenderTexture tempBlur = global::UnityEngine.RenderTexture.GetTemporary(_AOTexture.width, _AOTexture.height, 0);
        global::UnityEngine.Graphics.Blit(_AOTexture, tempBlur, _blurMaterial, 0);
        _AOTexture.DiscardContents();
        global::UnityEngine.Graphics.Blit(tempBlur, _AOTexture, _blurMaterial, 1);
        global::UnityEngine.RenderTexture.ReleaseTemporary(tempBlur);

        global::UnityEngine.Shader.SetGlobalTexture(_aoTextureID, _AOTexture);
    }

    // PORTED_RVA: 0x44bc250
    private void AllocateNewTexture()
    {
        _AOCamera.targetTexture = null;
        global::UnityEngine.Object.DestroyImmediate(_AOTexture);
        _AOTexture = new global::UnityEngine.RenderTexture(TextureSize, TextureSize, 0);
        _AOTexture.name = "MobileAO.AllocateNewTexture";
        _AOTexture.filterMode = global::UnityEngine.FilterMode.Bilinear;
        _AOTexture.useMipMap = false;
        _AOTexture.autoGenerateMips = false;
    }

    // PORTED_RVA: 0x44bc36c
    private void OnDisable()
    {
    }

    // PORTED_RVA: 0x44bc370
    public void Dispose()
    {
        if (!_inited)
        {
            return;
        }

        _inited = false;
        if (_AOCamera != null)
        {
            _AOCamera.targetTexture = null;
        }
        global::UnityEngine.Object.DestroyImmediate(_AOCamera);
        global::UnityEngine.Object.DestroyImmediate(_AOCameraGO);
        global::UnityEngine.Object.DestroyImmediate(_blurMaterial);
        global::UnityEngine.Object.DestroyImmediate(_AOTexture);
        _AOTexture = null;
        _loader.ReleaseAll();
    }
}
