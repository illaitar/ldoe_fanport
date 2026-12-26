// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.SkinPreviewDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Sync;
using Extensions;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview
{
    public class SkinPreviewDialogController
    {
        private readonly GameManager _manager;
        private readonly IMainSceneController _sceneController;
        private readonly CharacterSkinPreviewerContainer _characterSkinPreviewerContainer;
        private readonly Vector3 _backpackRotation;
        private readonly Vector3 _underwearRotation;
        private readonly IGenerationDataProvider _data;
        private readonly Vector3 _characterOffset = new Vector3(0.06f, 0f, 0f);
        private GameObject _uiCharacterGo;
        private CharacterContainer _uiCharacterContainer;
        private readonly IList<GameObject> _customPreviews = new List<GameObject>();
        private CharacterGenerationData _generationData;
        private BundleLoader _loader;

        // PORTED_RVA: 0x4f2c478
        public SkinPreviewDialogController(GameManager manager, IMainSceneController sceneController, CharacterSkinPreviewerContainer characterSkinPreviewerContainer)
        {
            _manager = manager;
            _sceneController = sceneController;
            _characterSkinPreviewerContainer = characterSkinPreviewerContainer;
            _backpackRotation = _characterSkinPreviewerContainer.BackpackRotation;
            _underwearRotation = _characterSkinPreviewerContainer.UnderwearRotation;

            if (_manager.Player.Character.States["is_sync"].Activated)
            {
                IAppearanceModel appearance;
                ISelectedSkinsModel selectedSkins;
                IInventoryModel equip;
                if (sceneController is SyncController)
                {
                    var player = _manager.SyncGameManager.Models.EntitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
                    appearance = player.AppearanceModel;
                    selectedSkins = player.SelectedSkinsModel;
                    equip = player.Inventories.GetInventory("equip");
                }
                else
                {
                    var userModel = _manager.SyncGameManager.Models.UserModel;
                    appearance = userModel.AppearanceModel;
                    selectedSkins = userModel.SelectedSkinsModel;
                    equip = userModel.Inventories.GetInventory("equip");
                }

                var schemeProvider = new AppearanceSchemeProvider(appearance);
                var skinProvider = new CharacterSkinProvider(appearance, selectedSkins, schemeProvider);
                var inventoryProvider = new EquipBodyPartProvider(new RefWrapper<bool>(), equip, _manager.References);
                _data = new SyncGenerationDataProvider(schemeProvider, skinProvider, inventoryProvider, _manager.References);
            }
            else
            {
                _data = new SingleGenerationDataProvider(_manager.Player.Character, _manager.References);
            }

            LoadCharacterUi(_manager.Player.Character);
        }

        // PORTED_RVA: 0x4f2d26c
        private void LoadCharacterUi(CharacterModel characterModel)
        {
            var gender = _data.Gender;
            var prefabId = gender == 0 ? "prefab_character_man_ui" : "prefab_character_woman_ui";
            _loader = _manager.LoadManager.GetLoader(LoaderType.Character);
            var prefab = _loader.Get<GameObject>(prefabId);
            _uiCharacterGo = Object.Instantiate(prefab, _characterSkinPreviewerContainer.CharacterRoot);
            _uiCharacterGo.transform.localPosition = _characterOffset;
            _uiCharacterGo.transform.localScale = _characterSkinPreviewerContainer.HeroScale;
            _uiCharacterGo.ChangeLayers(_characterSkinPreviewerContainer.CharacterRoot.gameObject.layer);
            _uiCharacterContainer = _uiCharacterGo.GetComponent<CharacterContainer>();
            _uiCharacterContainer.AnimatorController.Init(characterModel, (CharacterGender)gender);
        }

        // PORTED_RVA: 0x4f2d504
        public void SetSkin(CharacterSkin currentSkin)
        {
            DestroyPreviousCustomPreviews();
            var viewDescription = currentSkin.ViewDescription;
            if (viewDescription.SkinCategory == SkinCategories.BACKPACK)
            {
                _characterSkinPreviewerContainer.HeroRotation.TargetRotation = _backpackRotation;
                _generationData = GetBackpackGenerationData(viewDescription);
                CreateCustomPreviewObject(viewDescription, _uiCharacterContainer.AnimatorController.CustomBackpackTransform);
            }
            else if (viewDescription.SkinCategory == SkinCategories.PANTS)
            {
                _characterSkinPreviewerContainer.HeroRotation.TargetRotation = _underwearRotation;
                _generationData = GetLegsGenerationData(viewDescription);
            }
            else
            {
                _characterSkinPreviewerContainer.HeroRotation.TargetRotation = _underwearRotation;
                _generationData = GetSuitGenerationData(viewDescription);
            }

            _generationData.SetCacheVariant(4);
            _characterSkinPreviewerContainer.HeroRotation.SetToDefault();
            _sceneController.CharacterGeneration.GenerateBody(_uiCharacterContainer.MeshRenderer, _generationData, false);
        }

        // PORTED_RVA: 0x4f2eaec
        private CharacterGenerationData GetSuitGenerationData(ICharacterSkinViewDescription skinView)
        {
            var gender = _data.Gender;
            var legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            var torso = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            var head = skinView.GetBodyPartPreview(gender, BodyPartTypes.HEAD, -1, true);
            var mask = skinView.GetBodyPartPreview(gender, BodyPartTypes.MASK, -1, true);
            var feet = skinView.GetBodyPartPreview(gender, BodyPartTypes.BOOTS, 0, true);
            return new CharacterGenerationData(gender, _data.SkinColor, _data.HaircutColor, _data.Haircut, _data.Beard, head, mask, torso, legs, feet, -1, true);
        }

        // PORTED_RVA: 0x4f2e6f0
        private CharacterGenerationData GetLegsGenerationData(ICharacterSkinViewDescription skinView)
        {
            var gender = _data.Gender;
            var torso = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            var legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            return new CharacterGenerationData(gender, _data.SkinColor, _data.HaircutColor, _data.Haircut, _data.Beard, -1, -1, torso, legs, 0, -1, true);
        }

        // PORTED_RVA: 0x4f2dca0
        private CharacterGenerationData GetBackpackGenerationData(ICharacterSkinViewDescription skinView)
        {
            var gender = _data.Gender;
            var backpack = skinView.GetBodyPartPreview(gender, BodyPartTypes.BACKPACK, _data.Backpack.PartIndex, true);
            return new CharacterGenerationData(
                gender,
                _data.SkinColor,
                _data.HaircutColor,
                _data.Haircut,
                _data.Beard,
                -1,
                -1,
                _data.Chest.PartIndex,
                _data.Legs.PartIndex,
                0,
                backpack,
                true);
        }

        // PORTED_RVA: 0x4f2d880
        private void DestroyPreviousCustomPreviews()
        {
            if (_generationData.Clothes != null)
            {
                _sceneController.CharacterGeneration.ReleaseBody(_generationData, _uiCharacterContainer.MeshRenderer, false);
            }

            _generationData = default;
            foreach (var customPreview in _customPreviews)
            {
                Object.DestroyImmediate(customPreview);
            }

            _customPreviews.Clear();
        }

        // PORTED_RVA: 0x4f2e16c
        private void CreateCustomPreviewObject(ICharacterSkinViewDescription skinView, Transform parentTransform)
        {
            if (skinView.CustomSkinPreviewSettings.IsEmpty)
            {
                return;
            }

            var prefabId = skinView.CustomSkinPreviewSettings.PrefabId;
            var loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            var prefab = loader.Get<GameObject>(prefabId);
            var previewGo = Object.Instantiate(prefab, parentTransform);
            previewGo.ChangeLayers(parentTransform.gameObject.layer);
            loader.ReleaseAsset(prefabId, false);
            previewGo.transform.localPosition += skinView.CustomSkinPreviewSettings.PositionOffset;
            previewGo.transform.localRotation = Quaternion.Euler(skinView.CustomSkinPreviewSettings.RotationOffset);
            _customPreviews.Add(previewGo);
        }

        // PORTED_RVA: 0x4f2f080
        public void Dispose()
        {
            DestroyPreviousCustomPreviews();
            if (_uiCharacterContainer != null)
            {
                _uiCharacterContainer.AnimatorController.Dispose();
            }

            if (_uiCharacterGo != null)
            {
                Object.DestroyImmediate(_uiCharacterGo);
            }

            _uiCharacterContainer = null;
            _uiCharacterGo = null;
            var prefabId = _data.Gender == 0 ? "prefab_character_man_ui" : "prefab_character_woman_ui";
            _loader.ReleaseAsset(prefabId);
        }
    }
}
