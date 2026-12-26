using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController;
using UnityEngine;
using Extensions;

namespace Assets.Core.UI.Common.Preview
{
    public class PreviewRewardController : BaseCoreController
    {
        public enum RewardPreviewState
        {
            Character = 0,
            Bike = 1,
            Puppy = 2,
            Furniture = 3,
            Weapon = 4,
            DogEquip = 5,
            Atv = 6,
        }

        private readonly GameManager _manager;
        private readonly IPreviewRewardView _view;
        private readonly SingleRewardInfo _rewardInfo;
        private readonly IDictionary<string, string> _rewardsImages;
        private readonly string _settingsId;
        private IPreviewObjectController _previewController;
        private readonly ShopConstructorItemType _itemType;
        private const string ContentViewSettingsId = "reward_preview_settings";
        public bool UsePopUpParams;

        // PORTED_RVA: 0x53ed550
        public PreviewRewardController(
            GameManager manager,
            IPreviewRewardView view,
            SingleRewardInfo rewardInfo,
            IDictionary<string, string> rewardsImages,
            string settingsId,
            ShopConstructorItemType itemType = ShopConstructorItemType.Sprite)
        {
            _manager = manager;
            _view = view;
            _rewardInfo = rewardInfo;
            _rewardsImages = rewardsImages;
            _settingsId = settingsId;
            _itemType = itemType;
        }

        // PORTED_RVA: 0x53ed5ec
        protected override void OnActivate()
        {
            _view.PreviewRoot.gameObject.SetSafeActive(true);
            UpdateView();
        }

        // PORTED_RVA: 0x53ed6ac
        private void UpdateView()
        {
            Draw();
        }

        // PORTED_RVA: 0x53ee144
        public static bool Needs3dPreview(
            GameManager manager,
            IPreviewRewardView view,
            SingleRewardInfo rewardInfo,
            string settingsId,
            ShopConstructorItemType itemType = ShopConstructorItemType.Sprite)
        {
            IRewardPreviewDescription previewDescription = rewardInfo.PreviewDescription3D;
            if (previewDescription == null || previewDescription is EmptyRewardPreviewViewDescription)
            {
                return false;
            }
            if (previewDescription is CharacterSkinRewardPreviewViewDescription && manager.ModelView.DialogsModel.Dialogs == null)
            {
                return false;
            }
            if (itemType != ShopConstructorItemType.Sprite)
            {
                return true;
            }

            bool prefabDrawSettings;
            if (previewDescription is CharacterSkinRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawCharacterPreview;
            }
            else if (previewDescription is BikeSkinRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawBikePreview;
            }
            else if (previewDescription is AtvSkinRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawAtvPreview;
            }
            else if (previewDescription is FurnitureRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawFurniturePreview;
            }
            else if (previewDescription is DogEquipmentRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawDogEquipmentPreview;
            }
            else if (previewDescription is WeaponRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawWeaponPreview;
            }
            else if (previewDescription is PuppyRewardPreviewViewDescription)
            {
                prefabDrawSettings = view.DrawPuppyPreview;
            }
            else
            {
                prefabDrawSettings = false;
            }

            return GetSettings(manager).CheckToDraw(settingsId, rewardInfo.Id, prefabDrawSettings);
        }

        // PORTED_RVA: 0x53ee5a4
        private static PreviewRewardSettingsDescription GetSettings(GameManager manager)
        {
            return new PreviewRewardSettingsDescription(manager.References.ContentViews[ContentViewSettingsId].ParamsNode);
        }

        // PORTED_RVA: 0x53eeb50
        public static (string, string) GetImage(
            IPreviewRewardView view,
            SingleRewardInfo rewardInfo,
            IDictionary<string, string> rewardsImages)
        {
            string spriteId;
            if (!view.DrawBigImage || !rewardsImages.TryGetValue(rewardInfo.Id, out spriteId))
            {
                spriteId = rewardInfo.SpriteId;
            }

            string amountText;
            if (rewardInfo.InventoryStack is LimitedInventoryStack || rewardInfo.Amount > 1.0)
            {
                amountText = rewardInfo.Amount.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                amountText = string.Empty;
            }

            return (spriteId, amountText);
        }

        // PORTED_RVA: 0x53ed6b0
        private void Draw()
        {
            _view.Reset();
            if (!Needs3dPreview(_manager, _view, _rewardInfo, _settingsId, _itemType))
            {
                DrawImage();
                return;
            }

            _previewController = _rewardInfo.PreviewDescription3D.GetPreviewController(_manager, _view.PreviewRoot, _itemType, UsePopUpParams);
            if (_view.ModelRenderer != null)
            {
                _view.ModelRenderer.StartRender(false, _manager.RenderTexturePool);
            }
            _previewController.Activate();

            if (_previewController is CharacterSkinPreviewObjectController characterController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Character);
                _view.UpdateCharacterPreview(characterController.SkinCategory);
            }
            else if (_previewController is BikeSkinPreviewObjectController bikeController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Bike);
                _view.UpdateBikePreview(bikeController.PreviewScale);
            }
            else if (_previewController is FurniturePreviewObjectController furnitureController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Furniture);
                _view.UpdateFurniturePreview(furnitureController.PreviewTransformData.Item1, furnitureController.PreviewTransformData.Item2);
            }
            else if (_previewController is DogEquipmentPreviewObjectController dogEquipController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.DogEquip);
                _view.UpdateDogEquipmentPreview(dogEquipController.PreviewTransformData.Item1, dogEquipController.PreviewTransformData.Item2);
            }
            else if (_previewController is WeaponPreviewObjectController weaponController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Weapon);
                _view.UpdateWeaponPreview(weaponController.PreviewScale);
            }
            else if (_previewController is PuppyPreviewObjectController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Puppy);
                _view.UpdatePuppyPreview();
            }
            else if (_previewController is AtvSkinPreviewObjectController atvController)
            {
                _view.UpdateRewardState((int)RewardPreviewState.Atv);
                _view.UpdateAtvPreview(atvController.PreviewScale);
            }

            float scale = GetSettings(_manager).GetScale(_settingsId, _rewardInfo.Id);
            if (!Mathf.Approximately(scale, 1f))
            {
                _view.PreviewRoot.localScale *= scale;
            }
            StartRotation();
        }

        // PORTED_RVA: 0x53ef130
        public void Set3dOrderOverride(int order)
        {
            Set3dOrder(_view.PreviewRoot, order);
        }

        // PORTED_RVA: 0x53ef1e4
        private void Set3dOrder(Transform targetTransform, int order)
        {
            if (targetTransform.TryGetComponent(out MeshRenderer meshRenderer))
            {
                meshRenderer.sortingOrder = order;
            }
            else if (targetTransform.TryGetComponent(out SkinnedMeshRenderer skinnedMeshRenderer))
            {
                skinnedMeshRenderer.sortingOrder = order;
            }

            for (int i = 0; i < targetTransform.childCount; i++)
            {
                Set3dOrder(targetTransform.GetChild(i), order);
            }
        }

        // PORTED_RVA: 0x53eeeb0
        private void StartRotation()
        {
            if (!_view.NeedStartRotation)
            {
                return;
            }
            _view.StartRotateAnimation.StopAndReset();
            _view.StartRotateAnimation.Play();
        }

        // PORTED_RVA: 0x53ef050
        private void DrawImage()
        {
            (string spriteId, string amount) = GetImage(_view, _rewardInfo, _rewardsImages);
            _view.DrawImage(_manager.LoadManager.GetSprite(spriteId), amount);
        }

        // PORTED_RVA: 0x53ef2ec
        protected override void OnDeactivate()
        {
            _view.PreviewRoot.gameObject.SetSafeActive(false);
            _view.StartRotateAnimation.Stop();
            if (_view.ModelRenderer != null)
            {
                _view.ModelRenderer.InterruptRender();
            }
            _previewController?.Deactivate();
        }
    }
}
