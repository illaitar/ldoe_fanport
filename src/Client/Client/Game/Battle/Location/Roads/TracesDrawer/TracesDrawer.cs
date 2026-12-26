// PORTED_CLASS: Client.Game.Battle.Location.Roads.TracesDrawer.TracesDrawer
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Client.Game.Battle.Location.Roads.TracesLifetime;
using Framework.Legacy.Core.Either;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Client.Game.Battle.Location.Roads.TracesDrawer
{
    public class TracesDrawer : BaseCoreController
    {
        private readonly struct DrawParams
        {
            public readonly bool CustomMaterial;
            public readonly bool IsErasing;
            public readonly int MaterialId;
            public readonly Vector4 Offset;
            public readonly Vector4 Mask;
            public readonly float BrushStrength;

            // PORTED_RVA: 0x525b59c
            public DrawParams(bool customMaterial, int materialId, bool isErasing, Vector4 offset, Vector4 mask, float brushStrength)
            {
                CustomMaterial = customMaterial;
                MaterialId = materialId;
                IsErasing = isErasing;
                Offset = offset;
                Mask = mask;
                BrushStrength = brushStrength;
            }
        }

        private const float RecoveryTextureFromTracesPeriod = 0.2f;
        private const float LerpCoefficient = 0.003f;
        private static readonly int WorldSize;
        private static readonly int WorldSizeHalf;
        private static readonly int MainTexturePropertyId;
        private static readonly int MainTexPropertyId;
        private static readonly int OffsetPropertyId;
        private static readonly int BlendOpPropertyId;
        private static readonly int ChannelMaskPropertyId;
        private static readonly int BrushStrengthPropertyId;
        private static readonly int BrushTexturePropertyId;
        private static readonly int BrushScalePropertyId;
        private static readonly int PaintUVPropertyId;
        private static readonly int RectanglePropertyId;

        private readonly List<MaterialPropertyBlock> _materialPropertyBlockCache = new List<MaterialPropertyBlock>();
        private readonly List<DrawParams> _params = new List<DrawParams>();
        private Mesh _quad;
        private Vector2Int _worldSize;
        private float _increasingRatio;
        private List<Texture2D> _traceTextures;
        private Dictionary<int, Texture2D> _customTraceTextures;
        private Texture _mainTexture;
        private int _textureSize;
        private RenderTexture _paintMainTexture;
        private Shader _clearMaterialShader;
        private Shader _paintMaterialShader;
        private Shader _recoveryMaterialShader;
        private LocalKeyword _rectPaintKeyword;
        private LocalKeyword _clearPaintKeyword;
        private Material _rectPaintMaterial;
        private Material _rectEraseMaterial;
        private List<Material> _tracePaintMaterials;
        private Dictionary<int, Material> _customTracePaintMaterials;
        private List<Material> _traceEraseMaterials;
        private Dictionary<int, Material> _customTraceEraseMaterials;
        private readonly List<Material> _clearMaterials = new List<Material>();
        private readonly Stack<Material> _clearMaterialsCache = new Stack<Material>();
        private Material _morphingMaterial;
        private Material _normalizedMorphingMaterial;
        private readonly TextureFormat _textureFormat;
        private readonly RenderTextureFormat _renderTextureFormat;
        private float _globalBrushScale;
        private float _globalBrushPower;
        private readonly GameManager _manager;
        private readonly TracesDrawerDescription _description;
        private readonly byte _drawChannelsWhiteList;
        private double _elapsedTime;
        private bool _needDestroyMainTexture;
        private readonly Camera _camera;

        // PORTED_RVA: 0x5258dbc
        public RenderTexture PaintMainTexture => _paintMainTexture;

        // PORTED_RVA: 0x525aec4
        private bool NeedRecoveryTextureFromTraces => _description.HideTrailsChannelsMask != 0;

        // PORTED_RVA: 0x525c274
        static TracesDrawer()
        {
            WorldSize = Shader.PropertyToID("_WorldSize");
            WorldSizeHalf = Shader.PropertyToID("_WorldSizeHalf");
            MainTexturePropertyId = Shader.PropertyToID("_RoadSystemBlendTex");
            MainTexPropertyId = Shader.PropertyToID("_MainTex");
            OffsetPropertyId = Shader.PropertyToID("_Offset");
            BlendOpPropertyId = Shader.PropertyToID("_BlendOp");
            ChannelMaskPropertyId = Shader.PropertyToID("_ChannelMask");
            BrushStrengthPropertyId = Shader.PropertyToID("_BrushStrength");
            BrushTexturePropertyId = Shader.PropertyToID("_Brush");
            BrushScalePropertyId = Shader.PropertyToID("_BrushScale");
            PaintUVPropertyId = Shader.PropertyToID("_PaintUV");
            RectanglePropertyId = Shader.PropertyToID("_RectangleSize");
        }

        // PORTED_RVA: 0x5253634
        public TracesDrawer(GameManager manager, Camera camera, TracesDrawerDescription tracesDescription, Vector2Int worldSize, float increasingRatio, TextureFormat textureFormat, RenderTextureFormat renderTextureFormat)
        {
            _manager = manager;
            _description = tracesDescription;
            _worldSize = worldSize;
            _increasingRatio = increasingRatio;
            _textureFormat = textureFormat;
            _renderTextureFormat = renderTextureFormat;
            _drawChannelsWhiteList = _description.DrawChannelsWhiteList;
            _camera = camera;
        }

        // PORTED_RVA: 0x5258dc4
        protected override void OnActivate()
        {
            SetShaderWorldSize();
            _clearMaterialShader = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Shader>(_description.ClearMaterialShader);
            _paintMaterialShader = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Shader>(_description.PaintMaterialShader);
            _recoveryMaterialShader = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Shader>(_description.RecoveryMaterialShader);
            _rectPaintKeyword = new LocalKeyword(_clearMaterialShader, "DRAW_RECTANGLE");
            _clearPaintKeyword = new LocalKeyword(_clearMaterialShader, "CLEAR");
            _traceTextures = new List<Texture2D>(_description.TraceTextures.Count);
            foreach (string traceTextureName in _description.TraceTextures)
            {
                Texture2D texture = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Texture2D>(traceTextureName);
                _traceTextures.Add(texture);
            }
            _customTraceTextures = new Dictionary<int, Texture2D>(_description.CustomTraceTextures.Count);
            foreach (KeyValuePair<string, string> pair in _description.CustomTraceTextures)
            {
                Texture2D texture = _manager.LoadManager.GetLoader(LoaderType.Other).Get<Texture2D>(pair.Value);
                _customTraceTextures.Add(HashCode.Combine(pair.Key), texture);
            }
            CreateMaterials();
            _quad = CreateMesh();
            Attach();
        }

        // PORTED_RVA: 0x5259ff0
        private static Mesh CreateMesh()
        {
            Mesh mesh = new Mesh();
            mesh.vertices = new Vector3[]
            {
                new Vector3(-1f, -1f, 0f),
                new Vector3(1f, -1f, 0f),
                new Vector3(-1f, 1f, 0f),
                new Vector3(1f, 1f, 0f)
            };
            mesh.uv = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };
            mesh.SetIndices(new int[] { 0, 2, 1, 2, 3, 1 }, MeshTopology.Triangles, 0);
            return mesh;
        }

        // PORTED_RVA: 0x525a2bc
        private Material CreatePaintMaterial(bool isRect)
        {
            if (!_clearMaterialsCache.TryPop(out Material material))
            {
                material = new Material(_clearMaterialShader);
            }
            material.SetKeyword(in _rectPaintKeyword, isRect);
            material.SetKeyword(in _clearPaintKeyword, true);
            return material;
        }

        // PORTED_RVA: 0x525a398
        private Material CreateClearPaintMaterial()
        {
            return CreatePaintMaterial(false);
        }

        // PORTED_RVA: 0x525a3a0
        private Material CreateClearRectPaintMaterial()
        {
            return CreatePaintMaterial(true);
        }

        // PORTED_RVA: 0x525a3a8
        private Texture GetMainTexture()
        {
            if (string.IsNullOrEmpty(_description.StartTexture))
            {
                return RoadsHelper.CreateEmptyTexture(_textureFormat);
            }
            return _manager.LoadManager.GetLoader(LoaderType.Other).Get<Texture2D>(_description.StartTexture);
        }

        // PORTED_RVA: 0x52594b4
        private void SetShaderWorldSize()
        {
            int maxDimension = Math.Max(_worldSize.x, _worldSize.y);
            Shader.SetGlobalFloat(WorldSize, maxDimension);
            Shader.SetGlobalFloat(WorldSizeHalf, maxDimension / 2f);
        }

        // PORTED_RVA: 0x525a1b4
        private void Attach()
        {
            _manager.QualityChanged.Selected += OnQualityChanged;
            RenderPipelineManager.beginCameraRendering += OnPreRender;
        }

        // PORTED_RVA: 0x525a444
        private void Detach()
        {
            _manager.QualityChanged.Selected -= OnQualityChanged;
            RenderPipelineManager.beginCameraRendering -= OnPreRender;
        }

        // PORTED_RVA: 0x525a54c
        private void OnPreRender(ScriptableRenderContext context, Camera cam)
        {
            if (cam != _camera)
            {
                return;
            }
            RealPaint();
        }

        // PORTED_RVA: 0x5253cec
        public void Update(double deltaTime)
        {
            if (!_inited || !NeedRecoveryTextureFromTraces)
            {
                return;
            }
            if (_elapsedTime >= RecoveryTextureFromTracesPeriod)
            {
                LerpTracesTexture(LerpCoefficient, _description.HideTrailsChannelsMask);
                _elapsedTime -= RecoveryTextureFromTracesPeriod;
            }
            _elapsedTime += deltaTime;
        }

        // PORTED_RVA: 0x5254de4
        public void LerpTracesTexture(float lerpCoefficient, byte channelsMask, bool useNormalizedMorphing = false)
        {
            Material morphingMaterial = useNormalizedMorphing ? _normalizedMorphingMaterial : _morphingMaterial;
            TextureMorphing.Lerp(ref _paintMainTexture, lerpCoefficient, morphingMaterial, RoadsHelper.GetVectorChannelMask(channelsMask), _renderTextureFormat);
        }

        // PORTED_RVA: 0x52543dc
        public IEither<bool, TracePoint> DrawBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, bool isCustomTexture = false, int traceTextureId = 0)
        {
            if ((_drawChannelsWhiteList & channelMask) == 0)
            {
                return new Left<bool, TracePoint>(false);
            }
            float scaledBrushScale = _globalBrushScale * brushScale;
            float scaledBrushStrength = _globalBrushPower * brushStrength;
            if (!isCustomTexture)
            {
                traceTextureId = UnityEngine.Random.Range(0, _tracePaintMaterials.Count);
            }
            DrawParams drawParams = SetBrushPaintData(
                position,
                ConvertWorldDistanceToTextureDistance(scaledBrushScale),
                scaledBrushStrength,
                RoadsHelper.GetVectorChannelMask(channelMask),
                isCustomTexture,
                traceTextureId,
                false);
            Paint(drawParams);
            return new Right<bool, TracePoint>(new TracePoint
            {
                TraceTextureIndex = traceTextureId,
                IsCustomTexture = isCustomTexture,
                Position = position,
                BrushScale = scaledBrushScale,
                BrushStrength = scaledBrushStrength
            });
        }

        // PORTED_RVA: 0x52549d8
        public void EraseBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, bool isCustomTexture, int traceTextureId)
        {
            DrawParams drawParams = SetBrushPaintData(
                position,
                ConvertWorldDistanceToTextureDistance(brushScale),
                brushStrength,
                RoadsHelper.GetVectorChannelMask(channelMask),
                isCustomTexture,
                traceTextureId,
                true);
            Paint(drawParams);
        }

        // PORTED_RVA: 0x525b034
        public void DrawRect(Vector3 position, Vector2 size, float strength, byte channelMask)
        {
            if ((_description.DrawChannelsWhiteList & channelMask) == 0)
            {
                return;
            }
            DrawParams drawParams = SetRectPaintData(
                position,
                size * _globalBrushScale,
                strength,
                RoadsHelper.GetVectorChannelMask(channelMask),
                false);
            Paint(drawParams);
        }

        // PORTED_RVA: 0x525b144
        public void EraseRect(Vector3 position, Vector2 size, float strength, byte channelMask)
        {
            DrawParams drawParams = SetRectPaintData(
                position,
                size,
                strength,
                RoadsHelper.GetVectorChannelMask(channelMask),
                true);
            Paint(drawParams);
        }

        // PORTED_RVA: 0x5254adc
        public void ClearBrush(Vector3 position, float brushScale, byte channelMask, bool isCustomTexture, int traceTextureId)
        {
            Texture2D traceTexture = isCustomTexture ? _customTraceTextures[traceTextureId] : _traceTextures[traceTextureId];
            Material clearMaterial = SetClearPaintData(
                position,
                ConvertWorldDistanceToTextureDistance(brushScale),
                RoadsHelper.GetVectorChannelMask(channelMask),
                traceTexture);
            Paint(clearMaterial);
        }

        // PORTED_RVA: 0x525b3cc
        public void ClearRect(Vector3 position, Vector2 size, byte channelMask)
        {
            Material clearMaterial = SetClearRectPaintData(position, size, RoadsHelper.GetVectorChannelMask(channelMask));
            Paint(clearMaterial);
        }

        // PORTED_RVA: 0x5254cb0
        public void EraseAllInChannel(ChannelMask channelMask)
        {
            Vector2 halfSize = new Vector2(_worldSize.x * 0.5f, _worldSize.y * 0.5f);
            Material clearMaterial = SetClearRectPaintData(Vector3.zero, halfSize, RoadsHelper.GetVectorChannelMask((byte)channelMask));
            Paint(clearMaterial);
        }

        // PORTED_RVA: 0x525aef4
        private DrawParams SetBrushPaintData(Vector3 position, float brushScale, float brushStrength, Vector4 channelMask, bool customMaterial, int traceMaterialId, bool isErasing)
        {
            Vector2 texPos = ConvertWorldPositionToTexturePosition(position);
            float scale = brushScale * _increasingRatio;
            return new DrawParams(customMaterial, traceMaterialId, isErasing, new Vector4(texPos.x, texPos.y, scale, scale), channelMask, brushStrength);
        }

        // PORTED_RVA: 0x525b1c4
        private Material SetClearPaintData(Vector3 position, float brushScale, Vector4 channelMask, Texture2D traceTexture)
        {
            Material material = CreateClearPaintMaterial();
            material.SetTexture(BrushTexturePropertyId, traceTexture);
            Vector2 texPos = ConvertWorldPositionToTexturePosition(position);
            material.SetVector(PaintUVPropertyId, new Vector4(texPos.x, texPos.y, 0f, 0f));
            material.SetVector(ChannelMaskPropertyId, channelMask);
            material.SetFloat(BrushScalePropertyId, brushScale * _increasingRatio);
            return material;
        }

        // PORTED_RVA: 0x525b0d4
        private DrawParams SetRectPaintData(Vector3 position, Vector2 size, float strength, Vector4 channelMask, bool isErasing)
        {
            Vector2 texPos = ConvertWorldPositionToTexturePosition(position);
            return new DrawParams(false, -1, isErasing, new Vector4(texPos.x, texPos.y, size.x * _increasingRatio, size.y * _increasingRatio), channelMask, 1f);
        }

        // PORTED_RVA: 0x525b420
        private Material SetClearRectPaintData(Vector3 position, Vector2 size, Vector4 channelMask)
        {
            Material material = CreateClearRectPaintMaterial();
            Vector2 texPos = ConvertWorldPositionToTexturePosition(position);
            material.SetVector(PaintUVPropertyId, new Vector4(texPos.x, texPos.y, 0f, 0f));
            material.SetVector(RectanglePropertyId, new Vector4(size.x * _increasingRatio, size.y * _increasingRatio, 0f, 0f));
            material.SetVector(ChannelMaskPropertyId, channelMask);
            material.SetFloat(BrushScalePropertyId, 1f);
            return material;
        }

        // PORTED_RVA: 0x525af58
        private void Paint(DrawParams drawParams)
        {
            _params.Add(drawParams);
        }

        // PORTED_RVA: 0x525b320
        private void Paint(Material paintMaterial)
        {
            _clearMaterials.Add(paintMaterial);
        }

        // PORTED_RVA: 0x525a5d4
        private void RealPaint()
        {
            if (_params.Count == 0 && _clearMaterials.Count == 0)
            {
                return;
            }
            CommandBuffer commandBuffer = new CommandBuffer();
            if (_params.Count > 0)
            {
                commandBuffer.SetRenderTarget(_paintMainTexture);
                Matrix4x4 proj = Matrix4x4.TRS(new Vector3(-1f, -1f, 0f), Quaternion.identity, new Vector3(2f, 2f, 1f));
                commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, proj);
                while (_materialPropertyBlockCache.Count < _params.Count)
                {
                    _materialPropertyBlockCache.Add(new MaterialPropertyBlock());
                }
                for (int i = 0; i < _params.Count; i++)
                {
                    DrawParams drawParams = _params[i];
                    Material material;
                    if (!drawParams.IsErasing)
                    {
                        if (drawParams.CustomMaterial)
                        {
                            material = _customTracePaintMaterials[drawParams.MaterialId];
                        }
                        else if (drawParams.MaterialId >= 0)
                        {
                            material = _tracePaintMaterials[drawParams.MaterialId];
                        }
                        else
                        {
                            material = _rectPaintMaterial;
                        }
                    }
                    else if (drawParams.CustomMaterial)
                    {
                        material = _customTraceEraseMaterials[drawParams.MaterialId];
                    }
                    else if (drawParams.MaterialId >= 0)
                    {
                        material = _traceEraseMaterials[drawParams.MaterialId];
                    }
                    else
                    {
                        material = _rectEraseMaterial;
                    }
                    MaterialPropertyBlock block = _materialPropertyBlockCache[i];
                    block.SetVector(OffsetPropertyId, drawParams.Offset);
                    block.SetVector(ChannelMaskPropertyId, drawParams.Mask);
                    block.SetFloat(BrushStrengthPropertyId, drawParams.BrushStrength);
                    commandBuffer.DrawMesh(_quad, Matrix4x4.identity, material, 0, 0, block);
                }
            }
            RenderTexture tempTexture = null;
            if (_clearMaterials.Count > 0)
            {
                tempTexture = RenderTexture.GetTemporary(_textureSize, _textureSize, 0, _renderTextureFormat);
                RenderTexture src = _paintMainTexture;
                RenderTexture dst = tempTexture;
                bool first = true;
                foreach (Material clearMaterial in _clearMaterials)
                {
                    commandBuffer.Blit(src, dst, clearMaterial);
                    if (first)
                    {
                        commandBuffer.SetRenderTarget(src);
                        commandBuffer.ClearRenderTarget(false, true, Color.clear);
                    }
                    _clearMaterialsCache.Push(clearMaterial);
                    first = false;
                    RenderTexture tmp = src;
                    src = dst;
                    dst = tmp;
                }
                if ((_clearMaterials.Count & 1) != 0)
                {
                    commandBuffer.Blit(src, _paintMainTexture);
                }
            }
            Graphics.ExecuteCommandBuffer(commandBuffer);
            if (tempTexture != null)
            {
                RenderTexture.ReleaseTemporary(tempTexture);
            }
            _clearMaterials.Clear();
            _params.Clear();
        }

        // PORTED_RVA: 0x525b5c4
        private void CreateRenderTextureFrom(Texture texture)
        {
            _paintMainTexture = new RenderTexture(_textureSize, _textureSize, 0, _renderTextureFormat);
            _paintMainTexture.name = "RoadsPaintRenderTexture";
            _paintMainTexture.wrapMode = TextureWrapMode.Clamp;
            Graphics.Blit(texture, _paintMainTexture);
            Shader.SetGlobalTexture(MainTexturePropertyId, _paintMainTexture);
        }

        // PORTED_RVA: 0x525b6fc
        private void OnQualityChanged(Selection<GraphicsQuality> self, GraphicsQuality oldQuality, GraphicsQuality newQuality)
        {
            Texture2D saved = GetBufferTexture();
            DestroyMaterials();
            CreateMaterials(saved);
        }

        // PORTED_RVA: 0x525b72c
        private Texture2D GetBufferTexture()
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = _paintMainTexture;
            Texture2D buffer = new Texture2D(_paintMainTexture.width, _paintMainTexture.height, _textureFormat, false);
            buffer.ReadPixels(new Rect(0f, 0f, _paintMainTexture.width, _paintMainTexture.height), 0, 0);
            buffer.Apply();
            RenderTexture.active = previous;
            return buffer;
        }

        // PORTED_RVA: 0x525b578
        private Vector2 ConvertWorldPositionToTexturePosition(Vector3 worldPosition)
        {
            return new Vector2(
                (worldPosition.x + _worldSize.x * 0.5f) / _worldSize.x,
                (worldPosition.z + _worldSize.y * 0.5f) / _worldSize.y);
        }

        // PORTED_RVA: 0x525aee4
        private float ConvertWorldDistanceToTextureDistance(float worldDistance)
        {
            return worldDistance * 0.01f;
        }

        // PORTED_RVA: 0x5259558
        private void CreateMaterials(Texture2D savedMainTexture = null)
        {
            _textureSize = RoadsHelper.CalcTextureSize(_manager, _worldSize, _description.CoverageDensityMode);
            _globalBrushScale = RoadsHelper.CalcBrushScale(_textureSize);
            _globalBrushPower = RoadsHelper.CalcBrushPower(_textureSize);
            if (savedMainTexture != null)
            {
                _mainTexture = savedMainTexture;
                _needDestroyMainTexture = true;
            }
            else
            {
                _mainTexture = GetMainTexture();
                _needDestroyMainTexture = string.IsNullOrEmpty(_description.StartTexture);
            }
            CreateRenderTextureFrom(_mainTexture);
            _tracePaintMaterials = new List<Material>(_description.TraceTextures.Count);
            _traceEraseMaterials = new List<Material>(_description.TraceTextures.Count);
            foreach (Texture2D traceTexture in _traceTextures)
            {
                Material paintMat = new Material(_paintMaterialShader);
                paintMat.SetInt(BlendOpPropertyId, (int)BlendOp.Add);
                paintMat.SetTexture(MainTexPropertyId, traceTexture);
                _tracePaintMaterials.Add(paintMat);

                Material eraseMat = new Material(_paintMaterialShader);
                eraseMat.SetInt(BlendOpPropertyId, (int)BlendOp.ReverseSubtract);
                eraseMat.SetTexture(MainTexPropertyId, traceTexture);
                _traceEraseMaterials.Add(eraseMat);
            }
            _customTracePaintMaterials = new Dictionary<int, Material>(_description.CustomTraceTextures.Count);
            _customTraceEraseMaterials = new Dictionary<int, Material>(_description.CustomTraceTextures.Count);
            foreach (KeyValuePair<int, Texture2D> pair in _customTraceTextures)
            {
                Material paintMat = new Material(_paintMaterialShader);
                paintMat.SetInt(BlendOpPropertyId, (int)BlendOp.Add);
                paintMat.SetTexture(MainTexPropertyId, pair.Value);
                _customTracePaintMaterials.Add(pair.Key, paintMat);

                Material eraseMat = new Material(_paintMaterialShader);
                eraseMat.SetInt(BlendOpPropertyId, (int)BlendOp.ReverseSubtract);
                eraseMat.SetTexture(MainTexPropertyId, pair.Value);
                _customTraceEraseMaterials.Add(pair.Key, eraseMat);
            }
            _rectPaintMaterial = new Material(_paintMaterialShader);
            _rectPaintMaterial.SetInt(BlendOpPropertyId, (int)BlendOp.Add);
            _rectPaintMaterial.SetTexture(MainTexPropertyId, Texture2D.whiteTexture);

            _rectEraseMaterial = new Material(_paintMaterialShader);
            _rectEraseMaterial.SetInt(BlendOpPropertyId, (int)BlendOp.ReverseSubtract);
            _rectEraseMaterial.SetTexture(MainTexPropertyId, Texture2D.whiteTexture);

            if (NeedRecoveryTextureFromTraces)
            {
                _morphingMaterial = new Material(_recoveryMaterialShader);
            }
            _normalizedMorphingMaterial = new Material(_recoveryMaterialShader);
            LocalKeyword normalizedKeyword = new LocalKeyword(_recoveryMaterialShader, "NORMALIZED_RECOVERY");
            _normalizedMorphingMaterial.SetKeyword(in normalizedKeyword, true);
        }

        // PORTED_RVA: 0x525b870
        private void DestroyMaterials()
        {
            var loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            RenderTexture.active = null;
            if (_needDestroyMainTexture)
            {
                Object.DestroyImmediate(_mainTexture);
            }
            else
            {
                loader.ReleaseAsset(_description.StartTexture, false);
            }
            Object.DestroyImmediate(_paintMainTexture);
            Object.DestroyImmediate(_rectPaintMaterial);
            Object.DestroyImmediate(_rectEraseMaterial);
            Object.DestroyImmediate(_morphingMaterial);
            Object.DestroyImmediate(_normalizedMorphingMaterial);
            foreach (Material material in _clearMaterials)
            {
                Object.DestroyImmediate(material);
            }
            _clearMaterials.Clear();
            while (_clearMaterialsCache.Count > 0)
            {
                Object.DestroyImmediate(_clearMaterialsCache.Pop());
            }
            foreach (Material material in _tracePaintMaterials)
            {
                Object.DestroyImmediate(material);
            }
            _tracePaintMaterials.Clear();
            foreach (Material material in _traceEraseMaterials)
            {
                Object.DestroyImmediate(material);
            }
            _traceEraseMaterials.Clear();
            foreach (KeyValuePair<int, Material> pair in _customTracePaintMaterials)
            {
                Object.DestroyImmediate(pair.Value);
            }
            _customTracePaintMaterials.Clear();
            foreach (KeyValuePair<int, Material> pair in _customTraceEraseMaterials)
            {
                Object.DestroyImmediate(pair.Value);
            }
            _customTraceEraseMaterials.Clear();
            loader.ReleaseAsset(_description.ClearMaterialShader, false);
            loader.ReleaseAsset(_description.PaintMaterialShader, false);
            loader.ReleaseAsset(_description.RecoveryMaterialShader, false);
            foreach (string traceTextureName in _description.TraceTextures)
            {
                loader.ReleaseAsset(traceTextureName, false);
            }
            foreach (string customTextureName in _description.CustomTraceTextures.Values)
            {
                loader.ReleaseAsset(customTextureName, false);
            }
        }

        // PORTED_RVA: 0x525c230
        private void ValidateBrushTexture(Texture2D texture, string name)
        {
            _ = texture.format;
            _ = texture.wrapMode;
        }

        // PORTED_RVA: 0x525c25c
        protected override void OnDeactivate()
        {
            Detach();
            DestroyMaterials();
        }
    }
}
