// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CustomBackpackEquipCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class CustomBackpackEquipCharacterExtension : CharacterExtensionBase<ExtensionControllerDescription>
    {
        private readonly IInventoryCell _backpackCell;
        private readonly CharacterSkins _skins;
        private CustomSkinController _currentSkinController;
        private CharacterGenerationData? _generatedView;

        // PORTED_RVA: 0x4bcfa14
        public CustomBackpackEquipCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _backpackCell = _controller.Model.Equip.GetCellByTag("backpack");
            _skins = _controller.Model.Skins;
            _currentSkinController = new EmptyCustomSkinController();
        }

        // PORTED_RVA: 0x4bcfba0
        protected override void OnActivate()
        {
            _backpackCell.Changed += OnBackpackChanged;
            _battleController.PlayerBodyPartsController.Updated += OnCharacterGenerated;
            _skins.Changed += OnSkinChanged;
            UpdateCustomSkinController();
        }

        // PORTED_RVA: 0x4bcffd4
        protected override void OnUpdate(double deltaTime)
        {
            _currentSkinController.Update(deltaTime);
        }

        // PORTED_RVA: 0x4bcfff0
        private void OnBackpackChanged(IInventoryCell cell)
        {
            UpdateCustomSkinController();
        }

        // PORTED_RVA: 0x4bcfffc
        private void OnSkinChanged()
        {
            UpdateCustomSkinController();
        }

        // PORTED_RVA: 0x4bd0008
        private void OnCharacterGenerated(CharacterGenerationData characterGenerationData)
        {
            CharacterSkin currentSkin = _skins.GetCurrentSkin(BodyPartTypes.BACKPACK);
            bool equipped = currentSkin.ViewDescription.IsEquipped(_controller.Model, BodyPartTypes.BACKPACK);
            bool hideBackpack = characterGenerationData.Undressed;
            if (!equipped && !hideBackpack)
            {
                hideBackpack = characterGenerationData.Clothes[5] == -1;
            }

            UpdateCustomSkinController(true, hideBackpack);
        }

        // PORTED_RVA: 0x4bcfd60
        private void UpdateCustomSkinController(bool force = false, bool hideBackPack = false)
        {
            if (!_backpackCell.IsEmpty() && !hideBackPack)
            {
                CharacterSkin currentSkin = _skins.GetCurrentSkin(BodyPartTypes.BACKPACK);
                if (!force && currentSkin == _currentSkinController.Skin)
                {
                    return;
                }

                CharacterSkin previousSkin = _currentSkinController.Skin;
                _currentSkinController.Dispose();
                CreateNewController(currentSkin);
                if (currentSkin.ViewDescription.IsCustomBackpack)
                {
                    HideCombinedBackpack();
                    return;
                }

                if (previousSkin != null && previousSkin.ViewDescription.IsCustomBackpack)
                {
                    ShowCombinedBackpack();
                }
            }
            else
            {
                ClearSkinController();
            }
        }

        // PORTED_RVA: 0x4bd0184
        private void CreateNewController(CharacterSkin newSkin)
        {
            _currentSkinController = FactoryManager.FactoryBuilder.Build<CustomSkinController>(newSkin.ViewDescription.CustomSkinController);
            _currentSkinController.Init(_manager, _battleController, _controller, newSkin);
        }

        // PORTED_RVA: 0x4bd02c8
        private void HideCombinedBackpack()
        {
            CharacterGenerationData view = new CharacterGenerationData(_manager, _controller.ModelView, true, true, true);
            ReleaseGeneratedBody();
            _battleController.CharacterGenerationController.GenerateBody(new List<SkinnedMeshRenderer> { _controller.CharacterContainer.MeshRenderer }, view, true, true, true);
            _generatedView = view;
        }

        // PORTED_RVA: 0x4bd04b0
        private void ShowCombinedBackpack()
        {
            CharacterGenerationData view = new CharacterGenerationData(_manager, _controller.ModelView, false, true, true);
            ReleaseGeneratedBody();
            _battleController.CharacterGenerationController.GenerateBody(new List<SkinnedMeshRenderer> { _controller.CharacterContainer.MeshRenderer }, view, true, true, true);
            _generatedView = view;
        }

        // PORTED_RVA: 0x4bd0698
        private void ReleaseGeneratedBody()
        {
            if (!_generatedView.HasValue)
            {
                return;
            }

            _battleController.CharacterGenerationController.ReleaseBody(_generatedView.Value, true);
            _generatedView = null;
        }

        // PORTED_RVA: 0x4bd016c
        private void ClearSkinController()
        {
            _currentSkinController.Dispose();
        }

        // PORTED_RVA: 0x4bd0758
        protected override void OnDeactivate()
        {
            _currentSkinController.Dispose();
            ReleaseGeneratedBody();
            _battleController.PlayerBodyPartsController.Updated -= OnCharacterGenerated;
            _backpackCell.Changed -= OnBackpackChanged;
            _skins.Changed -= OnSkinChanged;
        }
    }
}
