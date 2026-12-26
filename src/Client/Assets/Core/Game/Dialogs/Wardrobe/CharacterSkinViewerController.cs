// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.CharacterSkinViewerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class CharacterSkinViewerController
    {
        private readonly Vector3 _characterOffset;
        private readonly GameManager _manager;
        private WardrobeDialogContainer _container;
        private CharacterSkinPreviewerContainer _characterSkinPreviewerContainer;
        private GameObject _uiCharacterGo;
        private CharacterModel _characterModel;
        private CharacterContainer _uiCharacterContainer;
        private Vector3 _backpackRotation;
        private Vector3 _underwearRotation;
        private CharacterGenerationController _characterGeneration;
        private int _beard;
        private int _skinColor;
        private int _hairColor;
        private int _hair;
        private int _gender;
        private Material _lockedMaterial;
        private Material _commonMaterial;
        private readonly IList<GameObject> _customViews;
        private CharacterGenerationData _viewNew;

        // PORTED_RVA: 0x4f04720
        public CharacterSkinViewerController(GameManager manager)
        {
            _characterOffset = new Vector3(0.06f, 0f, 0f);
            _customViews = new List<GameObject>();
            _manager = manager;
        }

        // PORTED_RVA: 0x4f047cc
        public void Init(IMainSceneController sceneController, CharacterSkinPreviewerContainer characterSkinPreviewerContainer)
        {
            _characterGeneration = sceneController.CharacterGeneration;
            _characterSkinPreviewerContainer = characterSkinPreviewerContainer;
            _backpackRotation = _characterSkinPreviewerContainer.BackpackRotation;
            _underwearRotation = _characterSkinPreviewerContainer.UnderwearRotation;
            _lockedMaterial = characterSkinPreviewerContainer.LockedMaterial;
            _characterModel = _manager.Player.Character;
            _gender = (int)_characterModel.Stats["gender"].GetAmount();
            LoadCharacterUi();
            UpdateStats();
        }

        // PORTED_RVA: 0x4f04c34
        public void Dispose()
        {
            DestroyPreviousCustomPreviews();
            DestroyCharacterUiView();
            _characterGeneration = null;
            _characterSkinPreviewerContainer = null;
            _uiCharacterContainer = null;
            _uiCharacterGo = null;
        }

        // PORTED_RVA: 0x4f04a3c
        private void LoadCharacterUi()
        {
            string prefabName = _gender == 0 ? "prefab_character_man_ui" : "prefab_character_woman_ui";
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Character).Get<GameObject>(prefabName);
            _uiCharacterGo = Object.Instantiate(prefab, _characterSkinPreviewerContainer.CharacterRoot, false);
            _uiCharacterGo.transform.localPosition = _characterOffset;
            _uiCharacterGo.ChangeLayers(_characterSkinPreviewerContainer.Root.layer);
            _uiCharacterContainer = _uiCharacterGo.GetComponent<CharacterContainer>();
            _uiCharacterContainer.AnimatorController.Init(_characterModel, _gender != 0 ? CharacterGender.Female : CharacterGender.Male);
            _commonMaterial = _uiCharacterContainer.MeshRenderer.material;
        }

        // PORTED_RVA: 0x4f050f0
        public void UpdateStats()
        {
            _skinColor = _characterModel.Stats.ContainsKey("skin_color")
                ? (int)_characterModel.Stats["skin_color"].GetAmount()
                : -1;
            _hairColor = _characterModel.Stats.ContainsKey("hair_color")
                ? (int)_characterModel.Stats["hair_color"].GetAmount()
                : -1;
            _hair = _characterModel.Stats.ContainsKey("hair")
                ? (int)_characterModel.Stats["hair"].GetAmount()
                : -1;
            _beard = _characterModel.Stats.ContainsKey("beard")
                ? (int)_characterModel.Stats["beard"].GetAmount()
                : -1;
        }

        // PORTED_RVA: 0x4f057c0
        public void DrawCharacter(CharacterSkin currentSkin, bool isAvailable, Dictionary<string, CharacterSkin> preSavedSkins = null)
        {
            RebindCharacterGeneration();
            DestroyPreviousCustomPreviews();
            ICharacterSkinViewDescription viewDescription = currentSkin.ViewDescription;
            _uiCharacterContainer.MeshRenderer.material = _commonMaterial;
            Dictionary<string, List<CharacterSkin>> skinsByBodyPart = GetSkinsByBodyPart(preSavedSkins);

            if (viewDescription.SkinCategory == SkinCategories.BACKPACK)
            {
                _characterSkinPreviewerContainer.HeroRotation.TargetRotation = _backpackRotation;
                _viewNew = GetBackpackGenerationData(viewDescription, skinsByBodyPart);
                CreateCustomPreviewObject(currentSkin.ViewDescription, _uiCharacterContainer.AnimatorController.CustomBackpackTransform);
            }
            else
            {
                _characterSkinPreviewerContainer.HeroRotation.TargetRotation = _underwearRotation;
                _viewNew = viewDescription.SkinCategory == SkinCategories.PANTS
                    ? GetPantsGenerationData(viewDescription)
                    : GetSuitGenerationData(viewDescription, skinsByBodyPart);
            }

            _viewNew.SetCacheVariant(3);
            _characterGeneration.GenerateBody(_uiCharacterContainer.MeshRenderer, _viewNew, true);
        }

        // PORTED_RVA: 0x4f05afc
        private void RebindCharacterGeneration()
        {
            CharacterGenerationController currentGeneration = _manager.GameSceneManager.CurrentScene.SceneController.CharacterGeneration;
            if (currentGeneration == _characterGeneration)
            {
                return;
            }

            DestroyPreviousCustomPreviews();
            _characterGeneration = currentGeneration;
        }

        // PORTED_RVA: 0x4f05c30
        private Dictionary<string, List<CharacterSkin>> GetSkinsByBodyPart(Dictionary<string, CharacterSkin> presavedSkins = null)
        {
            Dictionary<string, List<CharacterSkin>> skinsByBodyPart = new Dictionary<string, List<CharacterSkin>>();
            if (presavedSkins != null)
            {
                foreach (CharacterSkin skin in presavedSkins.Values)
                {
                    foreach (string bodyPart in skin.Description.BodyParts)
                    {
                        if (!skinsByBodyPart.TryGetValue(bodyPart, out List<CharacterSkin> skins))
                        {
                            skins = new List<CharacterSkin>();
                            skinsByBodyPart.Add(bodyPart, skins);
                        }

                        skins.Add(skin);
                    }
                }
            }

            foreach (List<CharacterSkin> skins in skinsByBodyPart.Values)
            {
                skins.Sort(SkinsSort);
            }

            return skinsByBodyPart;
        }

        // PORTED_RVA: 0x4f04c8c
        private void DestroyPreviousCustomPreviews()
        {
            if (_viewNew.Clothes != null && _characterGeneration != null)
            {
                _characterGeneration.ReleaseBody(_viewNew, _uiCharacterContainer.MeshRenderer, false);
            }

            _viewNew = default;
            foreach (GameObject customView in _customViews)
            {
                Object.Destroy(customView);
            }

            _customViews.Clear();
        }

        // PORTED_RVA: 0x4f06b70
        private void CreateCustomPreviewObject(ICharacterSkinViewDescription skinView, Transform parentTransform)
        {
            if (skinView == null)
            {
                return;
            }

            if (skinView.CustomSkinPreviewSettings.IsEmpty)
            {
                return;
            }

            if (!_characterModel.Skins.GetSkin(skinView.Id).IsAvailable)
            {
                return;
            }

            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(skinView.CustomSkinPreviewSettings.PrefabId);
            GameObject go = Object.Instantiate(prefab, parentTransform);
            go.ChangeLayers(parentTransform.gameObject.layer);
            go.transform.localPosition += skinView.CustomSkinPreviewSettings.PositionOffset;
            go.transform.localRotation = Quaternion.Euler(skinView.CustomSkinPreviewSettings.RotationOffset);
            _customViews.Add(go);
        }

        // PORTED_RVA: 0x4f07170
        private CharacterGenerationData GetPantsGenerationData(ICharacterSkinViewDescription skinView)
        {
            int gender = (int)_characterModel.Stats["gender"].GetAmount();
            int legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            int chest = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            return new CharacterGenerationData(gender, _skinColor, _hairColor, _hair, _beard, -1, -1, chest, legs, 0, -1, true);
        }

        // PORTED_RVA: 0x4f07468
        private CharacterGenerationData GetSuitGenerationData(ICharacterSkinViewDescription skinView, Dictionary<string, List<CharacterSkin>> skinsByBodyPart = null)
        {
            ICharacterSkinViewDescription bpView = null;
            if (skinsByBodyPart != null)
            {
                List<CharacterSkin> backpackSkins = skinsByBodyPart.GetValue(BodyPartTypes.BACKPACK);
                if (backpackSkins != null)
                {
                    bpView = backpackSkins.FirstOrDefault(skin => !skin.ViewDescription.SkinCategory.Equals(skinView.SkinCategory))?.ViewDescription;
                }
            }

            int gender = (int)_characterModel.Stats["gender"].GetAmount();
            int defaultLegs = bpView != null ? bpView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true) : 0;
            int legs = skinView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, defaultLegs, true);
            int defaultChest = bpView != null ? bpView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true) : 0;
            int chest = skinView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, defaultChest, true);
            int head = skinView.GetBodyPartPreview(gender, BodyPartTypes.HEAD, -1, true);
            int mask = skinView.GetBodyPartPreview(gender, BodyPartTypes.MASK, -1, true);
            int boots = skinView.GetBodyPartPreview(gender, BodyPartTypes.BOOTS, 0, true);
            return new CharacterGenerationData(gender, _skinColor, _hairColor, _hair, _beard, head, mask, chest, legs, boots, -1, true);
        }

        // PORTED_RVA: 0x4f061cc
        private CharacterGenerationData GetBackpackGenerationData(ICharacterSkinViewDescription skinView, Dictionary<string, List<CharacterSkin>> skinsByBodyPart = null)
        {
            CharacterSkin baseSkin = null;
            if (skinsByBodyPart != null)
            {
                List<CharacterSkin> list = skinsByBodyPart.GetValue(BodyPartTypes.BACKPACK);
                if (list != null)
                {
                    baseSkin = list.LastOrDefault(skin => !(skin.ViewDescription is DefaultCharacterSkinViewDescription));
                    if (baseSkin == null)
                    {
                        baseSkin = list.Last();
                    }
                }
            }

            if (baseSkin == null)
            {
                baseSkin = _characterModel.Skins.GetCurrentSkin(BodyPartTypes.BACKPACK);
            }

            int gender = (int)_characterModel.Stats["gender"].GetAmount();
            ICharacterSkinViewDescription baseView = baseSkin.ViewDescription;
            int head = baseView.GetBodyPartPreview(gender, BodyPartTypes.HEAD, -1, true);
            int mask = baseView.GetBodyPartPreview(gender, BodyPartTypes.MASK, -1, true);
            int chest = baseView.GetBodyPartPreview(gender, BodyPartTypes.CHEST, 0, true);
            int legs = baseView.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
            int boots = baseView.GetBodyPartPreview(gender, BodyPartTypes.BOOTS, 0, true);

            InventoryCell cell = _characterModel.TaggedEquip[BodyPartTypes.BACKPACK];
            string inventoryId = _characterModel.Equip.InventoryParts[cell.InventoryIndex].Id;
            int defaultBackpack = !cell.IsEmpty()
                ? _manager.References.InventoryStackViews[cell.Stack.Id].Bodypart
                : _manager.References.InventoryViews[inventoryId].Cells[cell.Id].Bodypart;

            bool isAvailable = _characterModel.Skins.GetSkin(skinView.Id).IsAvailable;
            int backpack = skinView.GetBodyPartPreview(gender, BodyPartTypes.BACKPACK, defaultBackpack, isAvailable);
            return new CharacterGenerationData(gender, _skinColor, _hairColor, _hair, _beard, head, mask, chest, legs, boots, backpack, true);
        }

        // PORTED_RVA: 0x4f07b48
        private int SkinsSort(CharacterSkin x, CharacterSkin y)
        {
            int px = x.Description.Priority;
            int py = y.Description.Priority;
            if (px < py)
            {
                return -1;
            }
            return py < px ? 1 : 0;
        }

        // PORTED_RVA: 0x4f05060
        private void DestroyCharacterUiView()
        {
            if (_uiCharacterGo != null)
            {
                Object.Destroy(_uiCharacterGo);
            }
        }
    }
}
