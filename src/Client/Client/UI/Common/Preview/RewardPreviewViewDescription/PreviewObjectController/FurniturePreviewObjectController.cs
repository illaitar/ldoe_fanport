// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController.FurniturePreviewObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class FurniturePreviewObjectController : BaseCoreController, IPreviewObjectController, global::Common.ReactCore.IController
    {
        private readonly GameManager _manager;
        private readonly string _workbench;
        private readonly Transform _root;
        private readonly FurniturePreviewViewDescription _previewDescription;
        private readonly List<Material> _cachedMaterial = new List<Material>();
        private static readonly int IconPreviewLightMode = Shader.PropertyToID("_IconPreviewLightMode");
        public const string PreviewShaderId = "shader_CharacterUI";
        private GameObject _furniturePreviewGameObject;
        private BuilderStructureContainer _builderStructureContainer;

        // PORTED_RVA: 0x4a1b364
        public (Vector3, Vector3) PreviewTransformData => (_previewDescription.PreviewScale, _previewDescription.PreviewRotation);

        // PORTED_RVA: 0x4a19fb0
        public FurniturePreviewObjectController(GameManager manager, string stack, string workbench, Transform root, bool usePopUpParams = false)
        {
            _manager = manager;
            _workbench = workbench;
            _root = root;
            InventoryStackView stackView = _manager.References.InventoryStackViews[stack];
            _previewDescription = usePopUpParams ? stackView.PopUpPreview : stackView.Preview;
        }

        // PORTED_RVA: 0x4a1b3d0
        protected override void OnActivate()
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Shop).Get<GameObject>(_previewDescription.PreviewPrefabBundle);
            _furniturePreviewGameObject = Object.Instantiate(prefab, _root, true);
            _furniturePreviewGameObject.ChangeLayers(_root.gameObject.layer);
            _builderStructureContainer = _furniturePreviewGameObject.GetComponent<BuilderStructureContainer>();
            if (_builderStructureContainer != null)
            {
                _builderStructureContainer.ShowPreviewState(_manager, _workbench);
                if (_builderStructureContainer.MiniMapIconLive != null)
                {
                    _builderStructureContainer.MiniMapIconLive.SetSafeActive(false);
                }
            }
            _furniturePreviewGameObject.transform.localScale = Vector3.one;
            _furniturePreviewGameObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
            _furniturePreviewGameObject.transform.localPosition = Vector3.zero + _previewDescription.PreviewOffset;
            UpdateFurnitureShader(_manager, _builderStructureContainer);
        }

        // PORTED_RVA: 0x4a1b700
        private void UpdateFurnitureShader(GameManager manager, BuilderStructureContainer container)
        {
            Shader shader = manager.LoadManager.GetLoader(LoaderType.Shop).Get<Shader>(PreviewShaderId);
            Renderer[] renderers = _furniturePreviewGameObject.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (IsLitByScene(renderer) || (container != null && container.Renderers.Contains(renderer)))
                {
                    Material[] materials = renderer.materials;
                    for (int j = 0; j < materials.Length; j++)
                    {
                        Material material = materials[j];
                        if (material != null)
                        {
                            material.shader = shader;
                            _cachedMaterial.Add(material);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x4a1b9b0
        private static bool IsLitByScene(Renderer renderer)
        {
            Material[] sharedMaterials = renderer.sharedMaterials;
            for (int i = 0; i < sharedMaterials.Length; i++)
            {
                Material material = sharedMaterials[i];
                if (material != null && material.HasProperty(IconPreviewLightMode))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4a1bacc
        protected override void OnDeactivate()
        {
            if (_builderStructureContainer != null)
            {
                _builderStructureContainer.HidePreviewState();
            }
            foreach (Material material in _cachedMaterial)
            {
                Object.Destroy(material);
            }
            _cachedMaterial.Clear();
            Object.Destroy(_furniturePreviewGameObject);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Shop);
            loader.ReleaseAsset(_previewDescription.PreviewPrefabBundle);
            loader.ReleaseAsset(PreviewShaderId);
        }
    }
}
