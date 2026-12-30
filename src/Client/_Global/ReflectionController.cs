// PORTED_CLASS: ReflectionController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ReflectionController : MonoBehaviour
{
    private struct PuddleNode
    {
        public Bounds Bounds;
        public int End;
    }

    private sealed class BoundsCenterComparer : IComparer<Bounds>
    {
        private readonly int _axis;

        // PORTED_RVA: 0x44c101c
        public BoundsCenterComparer(int axis)
        {
            _axis = axis;
        }

        // PORTED_RVA: 0x44c1044
        public int Compare(Bounds a, Bounds b)
        {
            return a.center[_axis].CompareTo(b.center[_axis]);
        }
    }

    private sealed class ReflectionSurface
    {
        public Renderer Renderer;
        public GameObject GameObject;
        public Transform Transform;
        public PuddleNode[] LocalPuddleBounds;
        public PuddleNode[] WorldPuddleBounds;
        public Matrix4x4 Matrix;

        // PORTED_RVA: 0x44bf244
        public ReflectionSurface()
        {
        }
    }

    private static readonly int ReflectionAmbientID;
    private static readonly int ReflectionTex;
    private const string HeightFog = "HEIGHT_FOG";
    private UniversalAdditionalCameraData _reflectionCameraData;
    public LayerMask IgnoreLayers;
    public bool ReflectionInEditor;
    private RenderTexture _reflectionTexture;
    private float _clipPlaneOffset;
    private Camera _viewCamera;
    private GameObject _reflectionCameraGO;
    private bool _init;
    private bool _initTexture;
    private bool _heightFogReflection;
    private float _time;
    private Color32 _nightColor;
    private Color _color;
    private Color _tempAmbientColor;
    private Color _lastSentAmbient;
    private bool _hasSentAmbient;
    private float _nextReflectionRenderTime;
    private Vector3 _lastReflCamPos;
    private bool _hasRenderedReflection;
    private const float ReflectionRefreshInterval = 1f / 30f;
    private GameManager _gameManager;
    private bool _isRendering;
    private readonly Plane[] _reflectionFrustumPlanes;
    private readonly List<Material> _reflectionMaterials;
    private readonly List<Renderer> _rendererBuffer;
    private readonly List<ReflectionSurface> _reflectionSurfaces;
    private readonly Dictionary<Renderer, int> _surfaceIndices;
    private readonly Dictionary<Mesh, PuddleNode[]> _terrainPuddleBounds;
    private Transform _reflectionRoot;
    private ReflectionSurface _lastVisibleSurface;
    private static readonly BoundsCenterComparer[] PuddleBoundsComparers;

    public Camera ReflectionCamera
    {
        // PORTED_RVA: 0x44bd764
        get;
        // PORTED_RVA: 0x44bd76c
        private set;
    }

    // PORTED_RVA: 0x44c0e70
    static ReflectionController()
    {
        ReflectionAmbientID = Shader.PropertyToID("_Ref_Ambient");
        ReflectionTex = Shader.PropertyToID("_ReflectionTex");
        PuddleBoundsComparers = new BoundsCenterComparer[3]
        {
            new BoundsCenterComparer(0),
            new BoundsCenterComparer(1),
            new BoundsCenterComparer(2)
        };
    }

    // PORTED_RVA: 0x44c0c48
    public ReflectionController()
    {
        IgnoreLayers = 1 << 31;
        _clipPlaneOffset = 0.07f;
        _nightColor = new Color32(203, 102, 37, 255);
        _reflectionFrustumPlanes = new Plane[6];
        _reflectionMaterials = new List<Material>();
        _rendererBuffer = new List<Renderer>();
        _reflectionSurfaces = new List<ReflectionSurface>();
        _surfaceIndices = new Dictionary<Renderer, int>();
        _terrainPuddleBounds = new Dictionary<Mesh, PuddleNode[]>();
    }

    // PORTED_RVA: 0x44bd774
    public void Init(GameManager gameManager, bool heightFogReflection, Transform reflectionRoot = null)
    {
        _gameManager = gameManager;
        _heightFogReflection = heightFogReflection;
        _viewCamera = GetComponent<Camera>();
        _reflectionRoot = reflectionRoot;
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        _init = true;
    }

    // PORTED_RVA: 0x44bdbf8
    public void RefreshReflectionObjects()
    {
        if (_reflectionRoot != null)
        {
            RegisterReflectionObjects(_reflectionRoot.gameObject);
        }
    }

    // PORTED_RVA: 0x44bdc88
    public void RegisterReflectionObjects(GameObject root)
    {
        if (root == null)
        {
            return;
        }
        root.GetComponentsInChildren<Renderer>(true, _rendererBuffer);
        for (int i = 0; i < _rendererBuffer.Count; i++)
        {
            RegisterReflectionRenderer(_rendererBuffer[i]);
        }
        _rendererBuffer.Clear();
    }

    // PORTED_RVA: 0x44be5f4
    public void UnregisterReflectionObjects(GameObject root)
    {
        if (root == null)
        {
            return;
        }
        root.GetComponentsInChildren<Renderer>(true, _rendererBuffer);
        for (int i = 0; i < _rendererBuffer.Count; i++)
        {
            if (_surfaceIndices.TryGetValue(_rendererBuffer[i], out int index))
            {
                RemoveReflectionSurface(index);
            }
        }
        _rendererBuffer.Clear();
    }

    // PORTED_RVA: 0x44bddc0
    public void RegisterReflectionRenderer(Renderer renderer)
    {
        if (renderer == null)
        {
            return;
        }
        bool hasSurface = _surfaceIndices.TryGetValue(renderer, out int existingIndex);
        renderer.GetSharedMaterials(_reflectionMaterials);
        bool usesReflection = false;
        PuddleNode[] puddleBounds = null;
        foreach (Material material in _reflectionMaterials)
        {
            if (UsesReflectionTexture(material))
            {
                usesReflection = true;
                if (material.shader.name == "LDoE/Terrain" &&
                    !material.IsKeywordEnabled("WINTER") &&
                    !material.IsKeywordEnabled("VCOLOR_FROM_TEXTURE") &&
                    !material.IsKeywordEnabled("VCOLOR_OVERRIDE_FROM_HEIGHT") &&
                    !renderer.isPartOfStaticBatch &&
                    renderer.TryGetComponent<MeshFilter>(out MeshFilter meshFilter) &&
                    meshFilter.sharedMesh != null &&
                    meshFilter.sharedMesh.isReadable)
                {
                    Mesh sharedMesh = meshFilter.sharedMesh;
                    if (!_terrainPuddleBounds.TryGetValue(sharedMesh, out puddleBounds))
                    {
                        puddleBounds = BuildTerrainPuddleBounds(sharedMesh);
                        _terrainPuddleBounds.Add(sharedMesh, puddleBounds);
                    }
                }
                else
                {
                    puddleBounds = null;
                    break;
                }
            }
        }
        _reflectionMaterials.Clear();

        if (!usesReflection || (puddleBounds != null && puddleBounds.Length == 0))
        {
            if (hasSurface)
            {
                RemoveReflectionSurface(existingIndex);
            }
            return;
        }

        ReflectionSurface surface;
        if (!hasSurface)
        {
            surface = new ReflectionSurface();
            surface.Renderer = renderer;
            surface.GameObject = renderer.gameObject;
            surface.Transform = renderer.transform;
        }
        else
        {
            surface = _reflectionSurfaces[existingIndex];
        }

        PuddleNode[] previousLocalBounds = surface.LocalPuddleBounds;
        surface.LocalPuddleBounds = puddleBounds;
        if (puddleBounds == null)
        {
            surface.WorldPuddleBounds = null;
        }
        else
        {
            if (surface.WorldPuddleBounds == null || surface.WorldPuddleBounds.Length != puddleBounds.Length)
            {
                surface.WorldPuddleBounds = new PuddleNode[puddleBounds.Length];
            }
            Matrix4x4 localToWorld = surface.Transform.localToWorldMatrix;
            if (previousLocalBounds != puddleBounds || localToWorld != surface.Matrix)
            {
                UpdatePuddleBounds(surface, localToWorld);
            }
        }

        if (!hasSurface)
        {
            _surfaceIndices.Add(renderer, _reflectionSurfaces.Count);
            _reflectionSurfaces.Add(surface);
        }
    }

    // PORTED_RVA: 0x44be760
    private void RemoveReflectionSurface(int index)
    {
        ReflectionSurface removed = _reflectionSurfaces[index];
        if (removed == _lastVisibleSurface)
        {
            _lastVisibleSurface = null;
        }
        _surfaceIndices.Remove(removed.Renderer);
        int lastIndex = _reflectionSurfaces.Count - 1;
        if (index != lastIndex)
        {
            ReflectionSurface last = _reflectionSurfaces[lastIndex];
            _reflectionSurfaces[index] = last;
            _surfaceIndices[last.Renderer] = index;
        }
        _reflectionSurfaces.RemoveAt(lastIndex);
    }

    // PORTED_RVA: 0x44bf3ec
    private bool NeedRenderReflections(Camera viewCamera)
    {
        if (_reflectionSurfaces.Count == 0 || !Shader.IsKeywordEnabled("ULTRA"))
        {
            return false;
        }
        GeometryUtility.CalculateFrustumPlanes(viewCamera, _reflectionFrustumPlanes);
        int cullingMask = viewCamera.cullingMask;
        if (_lastVisibleSurface != null && IsSurfaceVisible(_lastVisibleSurface, cullingMask))
        {
            return true;
        }
        for (int i = _reflectionSurfaces.Count - 1; i >= 0; i--)
        {
            ReflectionSurface surface = _reflectionSurfaces[i];
            if (surface.Renderer == null)
            {
                RemoveReflectionSurface(i);
            }
            else if (IsSurfaceVisible(surface, cullingMask))
            {
                _lastVisibleSurface = surface;
                return true;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x44bf5a0
    private bool IsSurfaceVisible(ReflectionSurface surface, int cullingMask)
    {
        if (surface.Renderer == null ||
            !surface.Renderer.enabled ||
            surface.Renderer.forceRenderingOff ||
            !surface.GameObject.activeInHierarchy ||
            (cullingMask & (1 << surface.GameObject.layer)) == 0)
        {
            return false;
        }

        if (surface.WorldPuddleBounds == null)
        {
            return GeometryUtility.TestPlanesAABB(_reflectionFrustumPlanes, surface.Renderer.bounds);
        }

        Matrix4x4 localToWorld = surface.Transform.localToWorldMatrix;
        if (localToWorld != surface.Matrix)
        {
            UpdatePuddleBounds(surface, localToWorld);
        }

        PuddleNode[] worldBounds = surface.WorldPuddleBounds;
        int i = 0;
        while (i < worldBounds.Length)
        {
            PuddleNode node = worldBounds[i];
            if (GeometryUtility.TestPlanesAABB(_reflectionFrustumPlanes, node.Bounds))
            {
                int next = i + 1;
                if (node.End == next)
                {
                    return true;
                }
                i = next;
            }
            else
            {
                i = node.End;
            }
        }
        return false;
    }

    // PORTED_RVA: 0x44bf24c
    private static void UpdatePuddleBounds(ReflectionSurface surface, Matrix4x4 matrix)
    {
        surface.Matrix = matrix;
        PuddleNode[] localNodes = surface.LocalPuddleBounds;
        PuddleNode[] worldNodes = surface.WorldPuddleBounds;
        for (int i = 0; i < localNodes.Length; i++)
        {
            Bounds localBounds = localNodes[i].Bounds;
            Vector3 center = matrix.MultiplyPoint3x4(localBounds.center);
            Vector3 ext = localBounds.extents;
            float ex = Mathf.Abs(matrix.m00) * ext.x + Mathf.Abs(matrix.m01) * ext.y + Mathf.Abs(matrix.m02) * ext.z;
            float ey = Mathf.Abs(matrix.m10) * ext.x + Mathf.Abs(matrix.m11) * ext.y + Mathf.Abs(matrix.m12) * ext.z;
            float ez = Mathf.Abs(matrix.m20) * ext.x + Mathf.Abs(matrix.m21) * ext.y + Mathf.Abs(matrix.m22) * ext.z;
            worldNodes[i] = new PuddleNode
            {
                Bounds = new Bounds(center, new Vector3(ex * 2f, ey * 2f, ez * 2f)),
                End = localNodes[i].End
            };
        }
    }

    // PORTED_RVA: 0x44beb80
    private static PuddleNode[] BuildTerrainPuddleBounds(Mesh mesh)
    {
        Vector3[] vertices = mesh.vertices;
        Color32[] colors = mesh.colors32;
        if (colors.Length != vertices.Length)
        {
            return new PuddleNode[1]
            {
                new PuddleNode
                {
                    Bounds = mesh.bounds,
                    End = 1
                }
            };
        }

        int[] triangles = mesh.triangles;
        List<Bounds> leafBounds = new List<Bounds>();
        for (int i = 0; i < triangles.Length; i += 3)
        {
            bool hasBounds = false;
            Bounds bounds = default(Bounds);
            for (int e = 0; e < 3; e++)
            {
                int next = e == 2 ? 0 : e + 1;
                int idx0 = triangles[i + e];
                int idx1 = triangles[i + next];
                float b0 = colors[idx0].b / 255f;
                float b1 = colors[idx1].b / 255f;
                bool in0 = b0 < 0.801f;
                bool in1 = b1 < 0.801f;
                if (in0)
                {
                    if (hasBounds)
                    {
                        bounds.Encapsulate(vertices[idx0]);
                    }
                    else
                    {
                        bounds = new Bounds(vertices[idx0], Vector3.zero);
                        hasBounds = true;
                    }
                }
                if (in0 != in1)
                {
                    float t = Mathf.Clamp01((0.801f - b0) / (b1 - b0));
                    Vector3 point = Vector3.Lerp(vertices[idx0], vertices[idx1], t);
                    if (hasBounds)
                    {
                        bounds.Encapsulate(point);
                    }
                    else
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                }
            }
            if (hasBounds)
            {
                bounds.Expand(0.02f);
                leafBounds.Add(bounds);
            }
        }

        if (leafBounds.Count == 0)
        {
            return Array.Empty<PuddleNode>();
        }

        Bounds[] leaves = leafBounds.ToArray();
        List<PuddleNode> nodes = new List<PuddleNode>(leaves.Length * 2 - 1);
        BuildPuddleTree(leaves, 0, leaves.Length, nodes);
        return nodes.ToArray();
    }

    // PORTED_RVA: 0x44bf868
    private static void BuildPuddleTree(Bounds[] leaves, int start, int count, List<PuddleNode> nodes)
    {
        Bounds bounds = leaves[start];
        for (int i = 1; i < count; i++)
        {
            bounds.Encapsulate(leaves[start + i]);
        }

        int nodeIndex = nodes.Count;
        nodes.Add(default(PuddleNode));
        if (count > 1)
        {
            Vector3 size = bounds.size;
            int axis = 0;
            if (size.y > size.x)
            {
                axis = 1;
            }
            if (size.z > size[axis])
            {
                axis = 2;
            }
            Array.Sort(leaves, start, count, PuddleBoundsComparers[axis]);
            int mid = count / 2;
            BuildPuddleTree(leaves, start, mid, nodes);
            BuildPuddleTree(leaves, start + mid, count - mid, nodes);
        }

        nodes[nodeIndex] = new PuddleNode
        {
            Bounds = bounds,
            End = nodes.Count
        };
    }

    // PORTED_RVA: 0x44be8dc
    private static bool UsesReflectionTexture(Material material)
    {
        if (material == null || material.shader == null)
        {
            return false;
        }
        string shaderName = material.shader.name;
        if (shaderName == "LDoE/Water Stencil" || shaderName == "LDoE/Water BOG")
        {
            return true;
        }
        if (shaderName == "LDoE/TerrainPuddle")
        {
            return material.IsKeywordEnabled("PUDDLE_SIMPLE");
        }
        if (shaderName == "LDoE/TerrainDecal")
        {
            return material.IsKeywordEnabled("REFLECTIONS") && !material.IsKeywordEnabled("COVERAGE_SIMPLE");
        }
        if (shaderName == "LDoE/TerrainSnow")
        {
            return material.IsKeywordEnabled("REFLECTIONS");
        }
        if (shaderName == "LDoE/Terrain" && material.IsKeywordEnabled("REFLECTIONS"))
        {
            if (material.IsKeywordEnabled("LAYERWET"))
            {
                return material.IsKeywordEnabled("WINTER");
            }
            return true;
        }
        return false;
    }

    // PORTED_RVA: 0x44bfb9c
    private Camera CreateReflectionCamera()
    {
        _reflectionCameraGO = new GameObject("_Reflection Camera");
        Camera camera = _reflectionCameraGO.AddComponent<Camera>();
        _reflectionCameraData = camera.GetUniversalAdditionalCameraData();
        camera.renderingPath = RenderingPath.Forward;
        camera.useOcclusionCulling = false;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.depth = -100f;
        camera.cullingMask = ~(1 << 4) & ~(1 << 5) & ~IgnoreLayers.value;
        camera.enabled = false;
        _reflectionCameraData.renderShadows = false;
        _reflectionCameraData.renderPostProcessing = false;
        _reflectionCameraData.requiresDepthOption = CameraOverrideOption.Off;
        _reflectionCameraData.requiresColorOption = CameraOverrideOption.Off;
        _reflectionCameraData.antialiasing = AntialiasingMode.None;
        _reflectionCameraData.stopNaN = false;
        return camera;
    }

    // PORTED_RVA: 0x44bfce0
    private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
    {
        if (!_init)
        {
            return;
        }
        if (cam != _viewCamera && !IsActiveSceneViewCamera(cam))
        {
            return;
        }
        UpdateColor();
        if (NeedInitTexture(_gameManager))
        {
            if (cam.cullingMask != 0 && NeedRenderReflections(cam))
            {
                if (!_initTexture)
                {
                    InitTexture();
                }
                float now = Time.unscaledTime;
                Vector3 camPos = cam.transform.position;
                bool shouldRefresh = !_hasRenderedReflection ||
                                     now >= _nextReflectionRenderTime ||
                                     (camPos - _lastReflCamPos).sqrMagnitude > 4f;
                if (shouldRefresh)
                {
                    _hasRenderedReflection = true;
                    _nextReflectionRenderTime = now + ReflectionRefreshInterval;
                    _lastReflCamPos = camPos;
                    ReflectionCamera.cullingMask = cam.cullingMask & ~(1 << 4) & ~(1 << 5) & ~IgnoreLayers.value;
                    RenderReflections(context, cam);
                }
            }
        }
        else
        {
            DisposeTexture();
        }
    }

    // PORTED_RVA: 0x44c0768
    private void OnDestroy()
    {
        Dispose();
    }

    // PORTED_RVA: 0x44bfe0c
    private static bool IsActiveSceneViewCamera(Camera cam)
    {
        return false;
    }

    // PORTED_RVA: 0x44bd8bc
    private bool NeedInitTexture(GameManager manager)
    {
        if (manager == null)
        {
            return false;
        }
        GraphicsQuality quality = manager.QualityChanged.Item;
        bool isHigh = quality == GraphicsQuality.High;
        bool isUltra = quality == GraphicsQuality.Ultra;
        switch (Platform.CurrentLdoePlatform)
        {
            case LdoePlatform.Mobile:
            case LdoePlatform.Support:
            case LdoePlatform.UITest:
            case LdoePlatform.Pc:
                return isUltra;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    // PORTED_RVA: 0x44bda58
    private void InitTexture()
    {
        if (ReflectionCamera == null)
        {
            ReflectionCamera = CreateReflectionCamera();
        }
        _reflectionTexture = new RenderTexture(_viewCamera.pixelWidth / 2, _viewCamera.pixelHeight / 2, 16)
        {
            name = "ReflectionController.InitTexture",
            hideFlags = HideFlags.DontSave
        };
        ReflectionCamera.targetTexture = _reflectionTexture;
        Shader.SetGlobalTexture(ReflectionTex, _reflectionTexture);
        _initTexture = true;
    }

    // PORTED_RVA: 0x44c0624
    private void DisposeTexture()
    {
        if (_initTexture)
        {
            if (ReflectionCamera != null)
            {
                ReflectionCamera.targetTexture = null;
            }
            if (_reflectionTexture != null)
            {
                DestroyImmediate(_reflectionTexture);
            }
            _initTexture = false;
        }
        if (_reflectionCameraGO != null)
        {
            DestroyImmediate(_reflectionCameraGO);
        }
        ReflectionCamera = null;
        _reflectionCameraGO = null;
    }

    // PORTED_RVA: 0x44c076c
    public void Dispose()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        DisposeTexture();
        _reflectionRoot = null;
        _lastVisibleSurface = null;
        _reflectionSurfaces.Clear();
        _surfaceIndices.Clear();
        _rendererBuffer.Clear();
        _reflectionMaterials.Clear();
        _terrainPuddleBounds.Clear();
        _init = false;
        _hasRenderedReflection = false;
        _hasSentAmbient = false;
    }

    // PORTED_RVA: 0x44bfe14
    private void UpdateColor()
    {
        _time = GameManager.Instance.DayNightTimeManager.CurrentTime;
        if (_time >= 19f || _time < 6f)
        {
            _color = _nightColor;
        }
        if (_time >= 17f && _time < 19f)
        {
            _color = Color.Lerp(RenderSettings.ambientLight, _nightColor, (_time - 17f) * 0.5f);
        }
        if (_time >= 6f && _time < 7f)
        {
            _color = Color.Lerp(_nightColor, RenderSettings.ambientLight, _time - 6f);
        }
        if (_time >= 7f && _time < 17f)
        {
            _color = RenderSettings.ambientLight;
        }
        if (!_hasSentAmbient || _color != _lastSentAmbient)
        {
            _hasSentAmbient = true;
            _lastSentAmbient = _color;
            if (ReflectionCamera != null)
            {
                ReflectionCamera.backgroundColor = _color;
            }
            Shader.SetGlobalColor(ReflectionAmbientID, _color);
        }
    }

    // PORTED_RVA: 0x44c00c0
    private void RenderReflections(ScriptableRenderContext context, Camera viewCamera)
    {
        if (_isRendering)
        {
            return;
        }
        ReflectionCamera.nearClipPlane = viewCamera.nearClipPlane;
        ReflectionCamera.farClipPlane = viewCamera.farClipPlane;
        ReflectionCamera.fieldOfView = viewCamera.fieldOfView;
        ReflectionCamera.aspect = viewCamera.aspect;
        ReflectionCamera.transform.position = viewCamera.transform.position;
        ReflectionCamera.transform.rotation = viewCamera.transform.rotation;

        Vector3 normal = Vector3.up;
        Vector3 pos = Vector3.zero;
        float d = -Vector3.Dot(normal, pos) - _clipPlaneOffset;
        Vector4 reflectionPlane = new Vector4(normal.x, normal.y, normal.z, d);
        Matrix4x4 reflection = Matrix4x4.zero;
        CalculateReflectionMatrix(ref reflection, reflectionPlane);

        Vector3 oldPos = transform.position;
        ReflectionCamera.worldToCameraMatrix = viewCamera.worldToCameraMatrix * reflection;
        Vector4 clipPlane = CameraSpacePlane(ReflectionCamera, Vector3.zero, Vector3.up);
        ReflectionCamera.projectionMatrix = viewCamera.CalculateObliqueMatrix(clipPlane);
        GL.invertCulling = true;
        _tempAmbientColor = RenderSettings.ambientSkyColor;
        RenderSettings.ambientSkyColor = _color;
        ReflectionCamera.transform.position = reflection.MultiplyPoint(oldPos);
        if (_heightFogReflection)
        {
            Shader.EnableKeyword(HeightFog);
        }
        _isRendering = true;
        try
        {
            UniversalRenderPipeline.RenderSingleCamera(context, ReflectionCamera);
        }
        finally
        {
            _isRendering = false;
        }
        Shader.DisableKeyword(HeightFog);
        ReflectionCamera.transform.position = oldPos;
        RenderSettings.ambientSkyColor = _tempAmbientColor;
        GL.invertCulling = false;
    }

    // PORTED_RVA: 0x44c09ac
    private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal)
    {
        Vector3 offsetPos = pos + normal * _clipPlaneOffset;
        Matrix4x4 m = cam.worldToCameraMatrix;
        Vector3 cpos = m.MultiplyPoint(offsetPos);
        Vector3 cnormal = m.MultiplyVector(normal).normalized;
        return new Vector4(cnormal.x, cnormal.y, cnormal.z, -Vector3.Dot(cpos, cnormal));
    }

    // PORTED_RVA: 0x44c0914
    private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
    {
        reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
        reflectionMat.m01 = -2f * plane[0] * plane[1];
        reflectionMat.m02 = -2f * plane[0] * plane[2];
        reflectionMat.m03 = -2f * plane[3] * plane[0];
        reflectionMat.m10 = -2f * plane[1] * plane[0];
        reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
        reflectionMat.m12 = -2f * plane[1] * plane[2];
        reflectionMat.m13 = -2f * plane[3] * plane[1];
        reflectionMat.m20 = -2f * plane[2] * plane[0];
        reflectionMat.m21 = -2f * plane[2] * plane[1];
        reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
        reflectionMat.m23 = -2f * plane[3] * plane[2];
        reflectionMat.m30 = 0f;
        reflectionMat.m31 = 0f;
        reflectionMat.m32 = 0f;
        reflectionMat.m33 = 1f;
    }
}
