// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.Model3DPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Dialogs.WeaponTable;
using Assets.Core.Manager;
using Assets.Core.Models.Transport;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class Model3DPreviewController : ControllerBase
    {
        public Transform RootPlacer;
        public PlacerRootRatatorController Rotator;
        public float Scale = 140f;
        public Vector3 StartRotation = Vector3.zero;
        public string ModelLayer = "UI";
        public RawImageModelContainer ModelRenderer;
        private readonly Dictionary<Renderer, Material> _normalBikeMaterials = new Dictionary<Renderer, Material>();
        private MaterialPropertyBlock _propertyBlock;
        private Material _disabledMaterial;
        private List<Renderer> _allRenderers = new List<Renderer>(0);
        private GameManager _manager;
        private GameObject _previewModelGameObject;
        private TransportRendererController _transportRenderer;
        private IPreviewTransportRendererController _previewTransportRenderer;
        private TransportModel _model;
        private static readonly int ClipBorder;

        // PORTED_RVA: 0x5270cf0
        static Model3DPreviewController()
        {
            ClipBorder = Shader.PropertyToID("_ClipBorder");
        }

        // PORTED_RVA: 0x526fdc0
        public void Init(GameManager manager, TransportModel model, Material disableMaterial, string previewPrefabPath, Vector3 offset = default)
        {
            _manager = manager;
            _disabledMaterial = disableMaterial;
            _model = model;
            InstantiateModel(previewPrefabPath, offset);
            if (ModelRenderer != null)
            {
                ModelRenderer.StartRender(false);
            }

            if (Rotator != null)
            {
                Rotator.Init(_manager.ModelView.CameraModelView);
            }
        }

        // PORTED_RVA: 0x5270348
        public void SetupModelMaterial(string view, string textureKey)
        {
            _transportRenderer.SetTransportView(view, textureKey);
            if (_normalBikeMaterials.Count > 0)
            {
                SetNormalMaterials();
            }
        }

        // PORTED_RVA: 0x5270604
        public void SetupNewModel(string newPreviewPrefab, Vector3 offset = default)
        {
            DisposeCurrentModel();
            InstantiateModel(newPreviewPrefab, offset);
        }

        // PORTED_RVA: 0x526ff28
        private void InstantiateModel(string previewPrefabPath, Vector3 offset)
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(previewPrefabPath);
            _previewModelGameObject = Object.Instantiate(prefab, RootPlacer);
            _previewModelGameObject.transform.localPosition += offset;
            _previewModelGameObject.transform.localScale = Vector3.one * Scale;
            _previewModelGameObject.transform.eulerAngles = StartRotation;
            _previewModelGameObject.SetLayerRecursive(LayerMask.NameToLayer(ModelLayer));
            _transportRenderer = _previewModelGameObject.GetComponent<TransportRendererController>();
            if (_transportRenderer == null)
            {
                throw new MissingComponentException(previewPrefabPath + " preview prefab must contain a TransportRendererController component.");
            }

            _previewTransportRenderer = _transportRenderer as IPreviewTransportRendererController;
            _transportRenderer.Init(_model, _manager);
            _allRenderers = new List<Renderer> { _transportRenderer.Renderer };
            _allRenderers.AddRange(_transportRenderer.AdditionalRenderers);
            _propertyBlock = new MaterialPropertyBlock();
            FillNormalMaterials();
        }

        // PORTED_RVA: 0x5270940
        public void SetupScale(float previewScale)
        {
            _previewModelGameObject.transform.localScale = Vector3.one * Scale * previewScale;
        }

        // PORTED_RVA: 0x52709dc
        public void SetUiMaterial(Material material, float leftBorder, float rightBorder)
        {
            Renderer renderer = _transportRenderer.Renderer;
            MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(propertyBlock);
            renderer.sharedMaterial = material;
            propertyBlock.SetVector(ClipBorder, new Vector4(leftBorder, rightBorder, 0f, 0f));
            renderer.SetPropertyBlock(propertyBlock);
        }

        // PORTED_RVA: 0x52703e0
        private void SetTransportView(string view, string textureKey)
        {
            _transportRenderer.SetTransportView(view, textureKey);
        }

        // PORTED_RVA: 0x52707a0
        private void FillNormalMaterials()
        {
            _normalBikeMaterials.Clear();
            foreach (Renderer renderer in _allRenderers)
            {
                _normalBikeMaterials[renderer] = renderer.material;
            }
        }

        // PORTED_RVA: 0x52703f8
        private void SetNormalMaterials()
        {
            foreach (Renderer renderer in _allRenderers)
            {
                if (_normalBikeMaterials.TryGetValue(renderer, out Material material))
                {
                    renderer.material = material;
                }
            }

            _previewTransportRenderer?.SetNormalMaterials();
        }

        // PORTED_RVA: 0x5270654
        private void DisposeCurrentModel()
        {
            if (_transportRenderer != null)
            {
                _transportRenderer.Dispose();
            }

            Object.Destroy(_previewModelGameObject);
            _transportRenderer = null;
            _previewTransportRenderer = null;
            _previewModelGameObject = null;
            _normalBikeMaterials.Clear();
            _allRenderers.Clear();
        }

        // PORTED_RVA: 0x5270adc
        public override void Dispose()
        {
            DisposeCurrentModel();
            if (ModelRenderer != null)
            {
                ModelRenderer.InterruptRender();
            }

            if (Rotator != null)
            {
                Rotator.Dispose();
            }
        }

        // PORTED_RVA: 0x5270ba4
        public Model3DPreviewController()
        {
        }
    }
}
