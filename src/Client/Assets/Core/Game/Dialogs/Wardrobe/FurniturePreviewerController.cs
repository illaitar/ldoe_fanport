// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.FurniturePreviewerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class FurniturePreviewerController
    {
        private readonly GameManager _manager;
        private readonly FurniturePreviewerContainer _furniturePreviewerContainer;
        private GameObject _uiFurnitureGo;

        // PORTED_RVA: 0x4f04094
        public FurniturePreviewerController(GameManager manager, FurniturePreviewerContainer characterSkinPreviewerContainer)
        {
            _manager = manager;
            _furniturePreviewerContainer = characterSkinPreviewerContainer;
        }

        // PORTED_RVA: 0x4f040d8
        public void Init(FurniturePreviewViewDescription furnitureView)
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Builder).Get<GameObject>(furnitureView.PreviewPrefabBundle);
            _uiFurnitureGo = Object.Instantiate(prefab, _furniturePreviewerContainer.FurnitureRoot, false);
            _uiFurnitureGo.transform.localPosition = furnitureView.PreviewOffset;
            _uiFurnitureGo.transform.localScale = furnitureView.PreviewScale;
            _uiFurnitureGo.ChangeLayers(_furniturePreviewerContainer.Root.layer);
            _furniturePreviewerContainer.FurnitureRoot.rotation = Quaternion.Euler(furnitureView.PreviewRotation);
            _uiFurnitureGo.GetComponent<BuilderStructureContainer>().MiniMapIconLive.SetSafeActive(false);
            _furniturePreviewerContainer.HeroRotationComponent.TargetRotation = furnitureView.PreviewRotation;
            _furniturePreviewerContainer.HeroRotationComponent.SetToDefault();
            if (furnitureView.HasRotationLimits)
            {
                _furniturePreviewerContainer.HeroRotationComponent.SetRotationLimits(furnitureView.RotationLimits.x, furnitureView.RotationLimits.y);
            }
        }

        // PORTED_RVA: 0x4f0432c
        public void Dispose()
        {
            if (_uiFurnitureGo != null)
            {
                Object.Destroy(_uiFurnitureGo);
            }

            _uiFurnitureGo = null;
        }
    }
}
