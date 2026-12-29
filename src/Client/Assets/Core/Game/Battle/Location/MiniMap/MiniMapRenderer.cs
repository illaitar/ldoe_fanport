// PORTED_CLASS: Assets.Core.Game.Battle.Location.MiniMap.MiniMapRenderer
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Game.Battle.Location.MiniMap
{
    public class MiniMapRenderer : ControllerBase
    {
        public Camera Camera;
        public MeshRenderer RadarRenderer;
        public Transform CameraStand;
        [Space]
        public float Radius = 30f;
        public int RenderTextureResolution = 256;
        public Color ExitZoneInnerColor = new Color(0f, 1f, 0f, 0.65f);
        public Color ExitZoneOuterColor = new Color(0f, 0f, 0f, 0f);
        public Color GameZoneColor = new Color(0.6f, 0.6f, 0.4f, 0.65f);
        private Transform _characterCachedTransform;
        private Transform _locationTransform;
        private RenderTexture _renderTexture;
        private MaterialPropertyBlock _radarPropertyBlock;
        private GameObject _exitZoneObject;
        private Mesh _exitZoneMesh;
        private Material _exitZoneMaterial;
        [HideInInspector]
        public bool FollowCharacter = true;
        [HideInInspector]
        public Vector3 FollowPosition;
        private GameManager _manager;
        private readonly BundleLoader _loader = new BundleLoader("");
        private bool _followOpenWorldGround;
        private static readonly int MainTex = Shader.PropertyToID("_MainTex");

        // PORTED_RVA: 0x4ac7054
        public void Init(GameManager manager, Transform characterTransform, ILocationSizeData sizeData, Transform locationTransform, bool showGreenZone)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _characterCachedTransform = characterTransform;
            _locationTransform = locationTransform;
            Transform t = transform;
            t.parent = null;
            t.position = Vector3.zero;
            t.localScale = Vector3.one;
            if (showGreenZone)
            {
                float innerX = sizeData.ChunkScale * (float)(sizeData.ChunksCountX - 2 * sizeData.ChunkBorder);
                float innerZ = sizeData.ChunkScale * (float)(sizeData.ChunksCountZ - 2 * sizeData.ChunkBorder);
                CreateExitZone(innerX, innerX + 100f, innerZ, innerZ + 100f);
            }
            else if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && _manager?.Player?.GlobalMapMovement?.CurrentLevel == 0)
            {
                CreateOpenWorldGroundQuad(140f);
                _followOpenWorldGround = true;
            }
            AttachManagerModelView();
            CallInited();
        }

        // PORTED_RVA: 0x4ac7e44
        private void AttachManagerModelView()
        {
            _manager.ModelView.UiFrameModelView.OnDrawAll += OnDrawAll;
            _manager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi += OnDrawOnlyUpperUi;
        }

        // PORTED_RVA: 0x4ac7f3c
        private void DetachManagerModelView()
        {
            _manager.ModelView.UiFrameModelView.OnDrawAll -= OnDrawAll;
            _manager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi -= OnDrawOnlyUpperUi;
        }

        // PORTED_RVA: 0x4ac8034
        private void OnDrawOnlyUpperUi()
        {
            Camera.enabled = false;
        }

        // PORTED_RVA: 0x4ac8050
        private void OnDrawAll()
        {
            Camera.enabled = true;
        }

        // PORTED_RVA: 0x4ac806c
        public void SetupRenderer(MeshRenderer radarRenderer)
        {
            RadarRenderer = radarRenderer;
            _renderTexture = new RenderTexture(RenderTextureResolution, RenderTextureResolution, 1);
            _renderTexture.format = RenderTextureFormat.ARGB32;
            _renderTexture.name = "MinimapTexture";
            Camera.targetTexture = _renderTexture;
            Camera.enabled = _manager.ModelView.UiFrameModelView.DrawAll;
            if (_radarPropertyBlock == null)
            {
                _radarPropertyBlock = new MaterialPropertyBlock();
            }
            RadarRenderer.GetPropertyBlock(_radarPropertyBlock);
            _radarPropertyBlock.SetTexture(MainTex, _renderTexture);
            RadarRenderer.SetPropertyBlock(_radarPropertyBlock);
        }

        // PORTED_RVA: 0x4ac823c
        public void LateUpdate()
        {
            if (!InitedController)
            {
                return;
            }
            Camera.orthographicSize = Radius;
            if (FollowCharacter)
            {
                if (_characterCachedTransform != null)
                {
                    CameraStand.position = _characterCachedTransform.position;
                }
            }
            else
            {
                CameraStand.position = FollowPosition;
            }
            if (_followOpenWorldGround && _exitZoneObject != null)
            {
                Vector3 p = CameraStand.position;
                _exitZoneObject.transform.position = new Vector3(p.x, -5f, p.z);
            }
        }

        private void CreateOpenWorldGroundQuad(float size)
        {
            _exitZoneObject = new GameObject("ow_minimap_ground");
            _exitZoneObject.transform.SetParent(_locationTransform);
            _exitZoneObject.layer = LayerMask.NameToLayer("MiniMapObjects");
            _exitZoneObject.transform.position = new Vector3(0f, -5f, 0f);
            MeshFilter meshFilter = _exitZoneObject.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = _exitZoneObject.AddComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            meshRenderer.lightProbeUsage = LightProbeUsage.Off;
            meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            meshRenderer.sortingOrder = -1;
            _exitZoneMaterial = new Material(_loader.Get<Shader>("shader_UnlitAlphaVertexColor"));
            meshRenderer.sharedMaterial = _exitZoneMaterial;
            float h = size * 0.5f;
            _exitZoneMesh = new Mesh
            {
                vertices = new Vector3[]
                {
                    new Vector3(-h, 0f, -h),
                    new Vector3( h, 0f, -h),
                    new Vector3(-h, 0f,  h),
                    new Vector3( h, 0f,  h)
                },
                triangles = new int[] { 0, 2, 1, 2, 3, 1 },
                normals = new Vector3[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) },
                colors = new Color[] { GameZoneColor, GameZoneColor, GameZoneColor, GameZoneColor }
            };
            _exitZoneMesh.RecalculateBounds();
            meshFilter.sharedMesh = _exitZoneMesh;
        }

        // PORTED_RVA: 0x4ac7450
        private void CreateExitZone(float innerScaleX, float outerScaleX, float innerScaleZ, float outerScaleZ)
        {
            _exitZoneObject = new GameObject("zone");
            _exitZoneObject.transform.SetParent(_locationTransform);
            _exitZoneObject.layer = LayerMask.NameToLayer("MiniMapObjects");
            _exitZoneObject.transform.Translate(0f, -5f, 0f);
            MeshFilter meshFilter = _exitZoneObject.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = _exitZoneObject.AddComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            meshRenderer.lightProbeUsage = LightProbeUsage.Off;
            meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            meshRenderer.sortingOrder = -1;
            _exitZoneMaterial = new Material(_loader.Get<Shader>("shader_UnlitAlphaVertexColor"));
            meshRenderer.sharedMaterial = _exitZoneMaterial;
            _exitZoneMesh = new Mesh();
            _exitZoneMesh.vertices = new Vector3[12]
            {
                new Vector3((0f - outerScaleX) / 2f, 0f, (0f - outerScaleZ) / 2f),
                new Vector3(outerScaleX / 2f, 0f, (0f - outerScaleZ) / 2f),
                new Vector3((0f - outerScaleX) / 2f, 0f, outerScaleZ / 2f),
                new Vector3(outerScaleX / 2f, 0f, outerScaleZ / 2f),
                new Vector3((0f - innerScaleX) / 2f, 0f, (0f - innerScaleZ) / 2f),
                new Vector3(innerScaleX / 2f, 0f, (0f - innerScaleZ) / 2f),
                new Vector3((0f - innerScaleX) / 2f, 0f, innerScaleZ / 2f),
                new Vector3(innerScaleX / 2f, 0f, innerScaleZ / 2f),
                new Vector3((0f - innerScaleX) / 2f, 0f, (0f - innerScaleZ) / 2f),
                new Vector3(innerScaleX / 2f, 0f, (0f - innerScaleZ) / 2f),
                new Vector3((0f - innerScaleX) / 2f, 0f, innerScaleZ / 2f),
                new Vector3(innerScaleX / 2f, 0f, innerScaleZ / 2f)
            };
            _exitZoneMesh.triangles = new int[30]
            {
                0, 4, 1, 4, 5, 1, 5, 7, 3, 5,
                3, 1, 6, 2, 7, 2, 3, 7, 0, 2,
                6, 0, 6, 4, 8, 10, 9, 10, 11, 9
            };
            _exitZoneMesh.normals = new Vector3[12]
            {
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back
            };
            _exitZoneMesh.uv = new Vector2[12]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.25f, 0.25f),
                new Vector2(0.75f, 0.25f),
                new Vector2(0.25f, 0.75f),
                new Vector2(0.75f, 0.75f),
                new Vector2(0.25f, 0.25f),
                new Vector2(0.75f, 0.25f),
                new Vector2(0.25f, 0.75f),
                new Vector2(0.75f, 0.75f)
            };
            _exitZoneMesh.colors = new Color[12]
            {
                ExitZoneOuterColor,
                ExitZoneOuterColor,
                ExitZoneOuterColor,
                ExitZoneOuterColor,
                ExitZoneInnerColor,
                ExitZoneInnerColor,
                ExitZoneInnerColor,
                ExitZoneInnerColor,
                GameZoneColor,
                GameZoneColor,
                GameZoneColor,
                GameZoneColor
            };
            _exitZoneMesh.RecalculateBounds();
            meshFilter.sharedMesh = _exitZoneMesh;
        }

        // PORTED_RVA: 0x4ac830c
        private void DestroyExitZone()
        {
            Object.Destroy(_exitZoneMaterial);
            Object.Destroy(_exitZoneMesh);
            Object.Destroy(_exitZoneObject);
            _loader.ReleaseAll();
        }

        // PORTED_RVA: 0x4ac8394
        public override void Dispose()
        {
            if (InitedController)
            {
                DestroyExitZone();
                DetachManagerModelView();
                if (RadarRenderer != null)
                {
                    RadarRenderer.sharedMaterial = null;
                }
                Camera.enabled = false;
                Camera.targetTexture = null;
                Object.Destroy(_renderTexture);
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x4ac8488
        public MiniMapRenderer()
        {
        }
    }
}
