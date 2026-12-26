// PORTED_CLASS: CommandBufferPixelate
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class CommandBufferPixelate : MonoBehaviour
{
    private struct CameraRegistration
    {
        public CommandBufferPixelate Pixelate;
        public bool Reflection;
    }

    private static readonly Dictionary<Camera, CameraRegistration> CameraRegistrations;
    private static readonly int PixelateTextureID;

    public Transform GenTransform;
    private int _pixelateTextureID;
    private RenderTexture _pixelateTexture;
    private RenderTexture _pixelateReflectionTexture;
    public Material Material;
    private int _pixelSize;
    private bool _reflection = true;
    private int _pixelsInHeight = 64;
    private GameManager _manager;
    private BattleController _battleController;
    private Camera _gameCamera;
    private Camera _reflectionCamera;
    private string _layerWetTexPath;

    // PORTED_RVA: 0x44aa328
    public int PixelateTexturePropertyID => _pixelateTextureID;

    // PORTED_RVA: 0x44aaee8
    static CommandBufferPixelate()
    {
        CameraRegistrations = new Dictionary<Camera, CameraRegistration>();
        PixelateTextureID = Shader.PropertyToID("_PixelateTexture");
    }

    // PORTED_RVA: 0x44aaed0
    public CommandBufferPixelate()
    {
    }

    // PORTED_RVA: 0x44a94c4
    private void Awake()
    {
        _pixelateTextureID = PixelateTextureID;
        enabled = false;
    }

    // PORTED_RVA: 0x44a9530
    private void Cleanup()
    {
        UnregisterCamera(_gameCamera);
        UnregisterCamera(_reflectionCamera);
        ReleaseTexture(ref _pixelateTexture);
        ReleaseTexture(ref _pixelateReflectionTexture);
    }

    // PORTED_RVA: 0x44a95a0
    private static void UnregisterCamera(Camera camera)
    {
        if (camera != null)
        {
            CameraRegistrations.Remove(camera);
        }
    }

    // PORTED_RVA: 0x44a9664
    private void ReleaseTexture(ref RenderTexture texture)
    {
        if (texture != null)
        {
            DestroyImmediate(texture);
        }
        texture = null;
    }

    // PORTED_RVA: 0x44a96f8
    public void Dispose()
    {
        Cleanup();
        if (_manager != null)
        {
            _manager.QualityChanged.Selected -= QualityChangedOnSelected;
        }
    }

    // PORTED_RVA: 0x44a97f8
    private void QualityChangedOnSelected(Selection<GraphicsQuality> self, GraphicsQuality olditem, GraphicsQuality newitem)
    {
        UpdateCameras();
        QualitySet(newitem);
    }

    // PORTED_RVA: 0x44a98b8
    private void QualitySet(GraphicsQuality newItem)
    {
        if (GetQualityLevelInternal(newItem) < 2)
        {
            _reflection = false;
        }
        else
        {
            _reflection = !string.IsNullOrEmpty(_layerWetTexPath) && _reflectionCamera != null;
        }

        Cleanup();
        InitBuffers();
    }

    // PORTED_RVA: 0x44a9c48
    public void Init(GameManager manager, BattleController battleController)
    {
        _manager = manager;
        _battleController = battleController;
        _layerWetTexPath = _battleController.LocationController.LocationModel.GetActiveGroundSettings().MaterialSettings.LayerWetTexPathAddressable;
        _manager.QualityChanged.Selected += QualityChangedOnSelected;
        UpdateCameras();
        QualitySet(_manager.QualityChanged.Item);
    }

    // PORTED_RVA: 0x44a9da0
    public void Init(Camera gameCamera)
    {
        Cleanup();
        if (_manager != null)
        {
            _manager.QualityChanged.Selected -= QualityChangedOnSelected;
        }

        _pixelateTextureID = PixelateTextureID;
        _manager = null;
        _battleController = null;
        _layerWetTexPath = null;
        _reflection = false;
        _gameCamera = gameCamera;
        _reflectionCamera = null;
        InitBuffers();
    }

    // PORTED_RVA: 0x44a9820
    private void UpdateCameras()
    {
        _gameCamera = _battleController.CameraSystemController.LocationCamera;
        _reflectionCamera = _battleController.CameraSystemController.LocationCamera.GetComponent<ReflectionController>().ReflectionCamera;
    }

    // PORTED_RVA: 0x44a9adc
    private void InitBuffers()
    {
        _pixelSize = (int)_gameCamera.pixelRect.height / _pixelsInHeight;
        int width = (int)_gameCamera.pixelRect.width / _pixelSize;
        int height = (int)_gameCamera.pixelRect.height / _pixelSize;

        ReleaseTexture(ref _pixelateTexture);
        _pixelateTexture = AllocateTexture(width, height);
        RegisterCamera(_gameCamera, false);

        if (_reflection)
        {
            ReleaseTexture(ref _pixelateReflectionTexture);
            _pixelateReflectionTexture = AllocateTexture(width, height);
            RegisterCamera(_reflectionCamera, true);
        }
    }

    // PORTED_RVA: 0x44a9f34
    private RenderTexture AllocateTexture(int width, int height)
    {
        RenderTexture texture = new RenderTexture(width, height, 0);
        texture.name = "CommandBufferPixelate.AllocateTexture";
        texture.filterMode = FilterMode.Point;
        texture.useMipMap = false;
        texture.autoGenerateMips = false;
        return texture;
    }

    // PORTED_RVA: 0x44aa000
    private void RegisterCamera(Camera camera, bool reflection)
    {
        if (camera == null)
        {
            return;
        }

        CameraRegistrations[camera] = new CameraRegistration
        {
            Pixelate = this,
            Reflection = reflection
        };
    }

    // PORTED_RVA: 0x44a9964
    private int GetQualityLevelInternal(GraphicsQuality graphicsQuality)
    {
        bool isUltraLow = graphicsQuality == GraphicsQuality.UltraLow;
        bool isLow = graphicsQuality == GraphicsQuality.Low;
        bool isHigh = graphicsQuality == GraphicsQuality.High;
        bool isUltra = graphicsQuality == GraphicsQuality.Ultra;
        _ = isUltra;

        switch (Platform.CurrentLdoePlatform)
        {
            case LdoePlatform.Pc:
                if (isUltraLow || isLow)
                {
                    return 0;
                }
                return isHigh ? 1 : 2;
            case LdoePlatform.Mobile:
            case LdoePlatform.Support:
            case LdoePlatform.UITest:
                if (isUltraLow)
                {
                    return 0;
                }
                if (isLow || isHigh)
                {
                    return 1;
                }
                return 2;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    // PORTED_RVA: 0x44aa0f8
    public static bool TryGet(Camera camera, out CommandBufferPixelate pixelate, out bool reflection)
    {
        pixelate = null;
        reflection = false;

        if (camera == null)
        {
            return false;
        }

        if (!CameraRegistrations.TryGetValue(camera, out CameraRegistration registration))
        {
            return false;
        }

        pixelate = registration.Pixelate;
        reflection = registration.Reflection;

        if (pixelate == null || !pixelate.enabled || !pixelate.gameObject.activeInHierarchy || pixelate.Material == null || pixelate.GenTransform == null)
        {
            return false;
        }

        RenderTexture texture = reflection ? pixelate._pixelateReflectionTexture : pixelate._pixelateTexture;
        return texture != null;
    }

    // PORTED_RVA: 0x44aa310
    public RenderTexture GetTexture(bool reflection)
    {
        return reflection ? _pixelateReflectionTexture : _pixelateTexture;
    }

    // PORTED_RVA: 0x44aa330
    public bool TryGetQuad(Camera camera, out Vector4 clipRect)
    {
        clipRect = Vector4.zero;

        if (camera == null || GenTransform == null)
        {
            return false;
        }

        Vector3 screenPoint = camera.WorldToScreenPoint(GenTransform.position);
        if (screenPoint.z < 0f)
        {
            return false;
        }

        PixelSnap(camera, screenPoint, out int x0, out int y0, out int x1, out int y1);
        float width = camera.pixelRect.width;
        float height = camera.pixelRect.height;
        if (width <= 0f || height <= 0f)
        {
            return false;
        }

        clipRect = new Vector4(
            x0 / width * 2f - 1f,
            y0 / height * 2f - 1f,
            x1 / width * 2f - 1f,
            y1 / height * 2f - 1f);
        return true;
    }

    // PORTED_RVA: 0x44aaadc
    private void OnRenderObject()
    {
        if (!enabled || GraphicsSettings.currentRenderPipeline != null)
        {
            return;
        }

        if (Camera.current == _gameCamera)
        {
            DrawCensoredQuad(false);
        }

        if (_reflection && Camera.current == _reflectionCamera)
        {
            DrawCensoredQuad(true);
        }
    }

    // PORTED_RVA: 0x44aac28
    private void DrawCensoredQuad(bool up = false)
    {
        Vector3 screenPos = Camera.current.WorldToScreenPoint(GenTransform.position);
        GL.PushMatrix();
        Material.SetPass(0);
        GL.LoadPixelMatrix();
        GL.Viewport(Camera.current.pixelRect);
        GL.Begin(7);
        PixelSnap(Camera.current, screenPos, out int x0, out int y0, out int x1, out int y1);
        GL.TexCoord(new Vector3(0f, 0f, 0f));
        GL.Vertex3(x0, y0, 0f);
        GL.TexCoord(new Vector3(0f, 1f, 0f));
        GL.Vertex3(x0, y1, 0f);
        GL.TexCoord(new Vector3(1f, 1f, 0f));
        GL.Vertex3(x1, y1, 0f);
        GL.TexCoord(new Vector3(1f, 0f, 0f));
        GL.Vertex3(x1, y0, 0f);
        GL.End();
        GL.PopMatrix();
    }

    // PORTED_RVA: 0x44aade0
    private void PixelSnap(Vector3 pos, out int x0, out int y0, out int x1, out int y1)
    {
        PixelSnap(Camera.current, pos, out x0, out y0, out x1, out y1);
    }

    // PORTED_RVA: 0x44aa4c4
    private void PixelSnap(Camera camera, Vector3 pos, out int x0, out int y0, out int x1, out int y1)
    {
        _pixelSize = (int)camera.pixelRect.height / _pixelsInHeight;
        int sx = (int)Math.Round(pos.x / _pixelSize);
        int sy = (int)Math.Round(pos.y / _pixelSize);
        int texW = (int)camera.pixelRect.width / _pixelSize;
        int texH = (int)camera.pixelRect.height / _pixelSize;
        float stepX = (float)(int)camera.pixelRect.width / texW;
        float stepY = (float)(int)camera.pixelRect.height / texH;

        x0 = (int)Math.Round(stepX * (sx - 2));
        y0 = (int)Math.Round(stepY * (sy - 3));
        x1 = (int)Math.Round(stepX * (sx + 2));
        y1 = (int)Math.Round(stepY * (sy + 1));
    }

    // PORTED_RVA: 0x44aae58
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        CameraRegistrations.Clear();
    }
}
