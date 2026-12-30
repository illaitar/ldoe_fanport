// PORTED_CLASS: MapFogOfWar
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.ExecuteInEditMode]
public class MapFogOfWar : global::UnityEngine.MonoBehaviour
{
    private const int Downsample = 2;
    public global::UnityEngine.Camera ViewCamera;
    public global::UnityEngine.GameObject DistortQuad;
    [global::UnityEngine.SpaceAttribute]
    public global::UnityEngine.LayerMask FogOfWarLayers;
    private int _fogTextureID;
    private int _fogTempTextureID;
    private int _fogMatrixID;
    private global::UnityEngine.GameObject _fogCameraGO;
    private global::UnityEngine.Camera _fogCamera;
    private global::UnityEngine.RenderTexture _fogTexture;
    private global::UnityEngine.RenderTexture _fogUndistortTexture;
    private global::UnityEngine.Matrix4x4 _fogMatrix;
    private global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest _undistortRequest;
    private global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest _distortRequest;
    private bool _isRendering;
    private bool _hasRenderedFog;
    private global::UnityEngine.Vector3 _lastFogCamPos;
    private global::UnityEngine.Quaternion _lastFogCamRot;
    private float _lastFogCamFov;
    private float _lastFogRenderTime;
    private const float FogPosThresholdSqr = 0.0001f;
    private const float FogRotThresholdDeg = 0.05f;
    private const float FogStationaryRefreshInterval = 0.033f;
    private readonly global::UnityEngine.Matrix4x4 _shadowSpaceMatrix = new global::UnityEngine.Matrix4x4(
        new global::UnityEngine.Vector4(0.5f, 0f, 0f, 0f),
        new global::UnityEngine.Vector4(0f, 0.5f, 0f, 0f),
        new global::UnityEngine.Vector4(0f, 0f, 0.5f, 0f),
        new global::UnityEngine.Vector4(0.5f, 0.5f, 0.5f, 1f));

    // PORTED_RVA: 0x44ba820
    public MapFogOfWar()
    {
    }

    // PORTED_RVA: 0x44b9828
    private void Init()
    {
        _fogTextureID = global::UnityEngine.Shader.PropertyToID("_GlobalMapMask");
        _fogTempTextureID = global::UnityEngine.Shader.PropertyToID("_GlobalMapMaskUndistort");
        _fogMatrixID = global::UnityEngine.Shader.PropertyToID("_GlobalMapFogMatrix");
        _fogMatrix = global::UnityEngine.Matrix4x4.identity;

        if (ViewCamera == null)
        {
            return;
        }

        if (_fogCamera == null)
        {
            _fogCameraGO = new global::UnityEngine.GameObject("_Fog Camera");
            _fogCameraGO.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
            _fogCamera = _fogCameraGO.AddComponent<global::UnityEngine.Camera>();
            _fogCamera.renderingPath = global::UnityEngine.RenderingPath.Forward;
            _fogCamera.clearFlags = global::UnityEngine.CameraClearFlags.SolidColor;
            _fogCamera.backgroundColor = new global::UnityEngine.Color(0f, 0f, 0f, 1f);
            _fogCamera.fieldOfView = ViewCamera.fieldOfView + 5f;
            _fogCamera.nearClipPlane = ViewCamera.nearClipPlane;
            _fogCamera.farClipPlane = ViewCamera.farClipPlane;
            _fogCamera.depthTextureMode = global::UnityEngine.DepthTextureMode.None;
            _fogCamera.useOcclusionCulling = false;
            _fogCamera.cullingMask = FogOfWarLayers;
            _fogCamera.depth = -100f;
            _fogCamera.allowHDR = false;
            _fogCamera.allowMSAA = false;
            _fogCamera.enabled = false;

            var cameraData = _fogCameraGO.AddComponent<global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            cameraData.renderShadows = false;
            cameraData.renderPostProcessing = false;
            cameraData.antialiasing = global::UnityEngine.Rendering.Universal.AntialiasingMode.None;
            cameraData.requiresDepthOption = global::UnityEngine.Rendering.Universal.CameraOverrideOption.Off;
            cameraData.requiresColorOption = global::UnityEngine.Rendering.Universal.CameraOverrideOption.Off;

            AllocateTexture();
            _fogCamera.targetTexture = _fogTexture;
            _hasRenderedFog = false;
        }

        global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    }

    // PORTED_RVA: 0x44b9c24
    private void AllocateTexture()
    {
        int w = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelWidth >> Downsample);
        int h = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelHeight >> Downsample);
        _fogTexture = CreateFogRenderTexture(w, h, "MapFogOfWar.AllocateTexture");
        _fogUndistortTexture = CreateFogRenderTexture(w, h, "MapFogOfWar.UndistortTexture");
        _undistortRequest = new global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest
        {
            destination = _fogUndistortTexture
        };
        _distortRequest = new global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest
        {
            destination = _fogTexture
        };
    }

    private static global::UnityEngine.RenderTexture CreateFogRenderTexture(int width, int height, string name)
    {
        var rt = new global::UnityEngine.RenderTexture(width, height, 16);
        rt.name = name;
        rt.antiAliasing = 1;
        rt.filterMode = global::UnityEngine.FilterMode.Bilinear;
        rt.useMipMap = false;
        rt.autoGenerateMips = false;
        return rt;
    }

    // PORTED_RVA: 0x44b9d28
    private void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera cam)
    {
        if (_isRendering || cam != ViewCamera)
        {
            return;
        }

        if (_fogCamera == null)
        {
            Init();
        }

        int targetW = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelWidth >> Downsample);
        int targetH = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelHeight >> Downsample);
        bool sizeChanged = _fogTexture == null || _fogUndistortTexture == null ||
                           _fogTexture.width != targetW || _fogTexture.height != targetH ||
                           _fogUndistortTexture.width != targetW || _fogUndistortTexture.height != targetH;
        if (sizeChanged)
        {
            AllocateNewTexture();
            _hasRenderedFog = false;
        }

        global::UnityEngine.Vector3 camPos = cam.transform.position;
        global::UnityEngine.Quaternion camRot = cam.transform.rotation;
        float camFov = cam.fieldOfView;
        float now = global::UnityEngine.Time.unscaledTime;

        if (_hasRenderedFog &&
            _fogTexture.IsCreated() &&
            _fogUndistortTexture.IsCreated() &&
            (camPos - _lastFogCamPos).sqrMagnitude < FogPosThresholdSqr &&
            global::UnityEngine.Quaternion.Angle(camRot, _lastFogCamRot) < FogRotThresholdDeg &&
            global::UnityEngine.Mathf.Abs(camFov - _lastFogCamFov) < 0.01f &&
            (now - _lastFogRenderTime) < FogStationaryRefreshInterval)
        {
            global::UnityEngine.Shader.SetGlobalMatrix(_fogMatrixID, _fogMatrix);
            global::UnityEngine.Shader.SetGlobalTexture(_fogTempTextureID, _fogUndistortTexture);
            global::UnityEngine.Shader.SetGlobalTexture(_fogTextureID, _fogTexture);
            return;
        }

        _fogCamera.transform.position = camPos;
        _fogCamera.transform.rotation = camRot;
        _fogCamera.nearClipPlane = cam.nearClipPlane;
        _fogCamera.farClipPlane = cam.farClipPlane;
        _fogCamera.fieldOfView = camFov;

        _fogMatrix = _shadowSpaceMatrix * _fogCamera.projectionMatrix * _fogCamera.worldToCameraMatrix;
        global::UnityEngine.Shader.SetGlobalMatrix(_fogMatrixID, _fogMatrix);
        _fogCamera.cullingMask = FogOfWarLayers;

        _fogCamera.targetTexture = _fogUndistortTexture;
        _undistortRequest.destination = _fogUndistortTexture;
        _isRendering = true;

        global::UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(_fogCamera, _undistortRequest);

        global::UnityEngine.Shader.SetGlobalTexture(_fogTempTextureID, _fogUndistortTexture);
        if (DistortQuad != null)
        {
            DistortQuad.SetActive(true);
            _fogCamera.cullingMask = 1 << 17;
            _fogCamera.targetTexture = _fogTexture;
            _distortRequest.destination = _fogTexture;
            global::UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(_fogCamera, _distortRequest);
            DistortQuad.SetActive(false);
        }

        _isRendering = false;
        _hasRenderedFog = true;
        _lastFogCamPos = camPos;
        _lastFogCamRot = camRot;
        _lastFogCamFov = camFov;
        _lastFogRenderTime = now;
        global::UnityEngine.Shader.SetGlobalTexture(_fogTextureID, _fogTexture);
    }

    // PORTED_RVA: 0x44ba2d4
    private static bool IsActiveSceneViewCamera(global::UnityEngine.Camera cam)
    {
        return false;
    }

    // PORTED_RVA: 0x44ba2dc
    private void AllocateNewTexture()
    {
        _fogCamera.targetTexture = null;
        if (_fogTexture != null)
        {
            global::UnityEngine.Object.DestroyImmediate(_fogTexture);
        }
        if (_fogUndistortTexture != null)
        {
            global::UnityEngine.Object.DestroyImmediate(_fogUndistortTexture);
        }
        int w = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelWidth >> Downsample);
        int h = global::UnityEngine.Mathf.Max(1, ViewCamera.pixelHeight >> Downsample);
        _fogTexture = CreateFogRenderTexture(w, h, "MapFogOfWar.AllocateNewTexture");
        _fogUndistortTexture = CreateFogRenderTexture(w, h, "MapFogOfWar.UndistortTexture");
        if (_undistortRequest == null)
        {
            _undistortRequest = new global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest();
        }
        if (_distortRequest == null)
        {
            _distortRequest = new global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest();
        }
        _undistortRequest.destination = _fogUndistortTexture;
        _distortRequest.destination = _fogTexture;
        _fogCamera.targetTexture = _fogTexture;
    }

    // PORTED_RVA: 0x44ba448
    private void OnEnable()
    {
        if (global::UnityEngine.Application.isPlaying)
        {
            global::UnityEngine.Shader.DisableKeyword("DISABLEFOGOFWARDISTORT");
        }
        else
        {
            global::UnityEngine.Shader.EnableKeyword("DISABLEFOGOFWARDISTORT");
        }
        global::UnityEngine.Shader.DisableKeyword("FOGMASKDISABLED");

        if (ViewCamera == null)
        {
            return;
        }

        if (_fogCameraGO != null)
        {
            ReleaseTarget();
        }
        Init();
    }

    // PORTED_RVA: 0x44ba598
    private void OnDisable()
    {
        global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        global::UnityEngine.Shader.EnableKeyword("FOGMASKDISABLED");
        ReleaseTarget();
    }

    // PORTED_RVA: 0x44ba640
    private void ReleaseTarget()
    {
        if (_fogCamera != null)
        {
            _fogCamera.targetTexture = null;
        }

        if (_fogCameraGO != null && _fogCameraGO.TryGetComponent<global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(out var cameraData))
        {
            DestroyObject(cameraData);
        }

        DestroyObject(_fogCameraGO);
        DestroyObject(_fogTexture);
        DestroyObject(_fogUndistortTexture);
        _fogTexture = null;
        _fogUndistortTexture = null;
        _hasRenderedFog = false;
    }

    // PORTED_RVA: 0x44ba748
    private void DestroyObject(object obj)
    {
        global::UnityEngine.Object unityObj = obj as global::UnityEngine.Object;
        if (unityObj == null)
        {
            return;
        }

        if (global::UnityEngine.Application.isPlaying)
        {
            global::UnityEngine.Object.Destroy(unityObj);
        }
        else
        {
            global::UnityEngine.Object.DestroyImmediate(unityObj);
        }
    }
}
