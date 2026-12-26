// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController.CharacterSkinPreviewObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Models.Characters;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class CharacterSkinPreviewObjectController : BaseCoreController, IPreviewObjectController, global::Common.ReactCore.IController
    {
        private readonly GameManager _manager;
        private readonly Transform _root;
        private readonly ShopConstructorItemType _itemType;
        private readonly CharacterSkin _skin;
        private CharacterContainer _characterContainer;
        private readonly IMainSceneController _sceneController;
        private (CharacterContainer, CharacterGenerationData, int, string) _characterData;

        // PORTED_RVA: 0x4a1ab2c
        public string SkinCategory => _skin.ViewDescription.SkinCategory;

        // PORTED_RVA: 0x4a19514
        public CharacterSkinPreviewObjectController(GameManager manager, string skinId, Transform root, ShopConstructorItemType itemType)
        {
            _manager = manager;
            _root = root;
            _itemType = itemType;
            _skin = _manager.Player.Character.Skins.GetSkin(skinId);
            _sceneController = _manager.ModelView.DialogsModel.Dialogs.SceneController;
        }

        // PORTED_RVA: 0x4a1abd4
        protected override void OnActivate()
        {
            ReleasePreviewBody();
            _characterData = PreviewHelper.GetCharacterPreview(
                _manager,
                _sceneController,
                _root,
                _skin,
                _itemType == ShopConstructorItemType.BackpackOnly);
            _characterContainer = _characterData.Item1;
            if (_itemType == ShopConstructorItemType.BackpackOnly)
            {
                _characterContainer.Animator.enabled = false;
            }
            else
            {
                _characterContainer.AnimatorController.Init(_manager.Player.Character, _characterData.Item3 != 0 ? CharacterGender.Female : CharacterGender.Male);
                _characterContainer.Animator.enabled = true;
            }
            if (_skin.ViewDescription.CustomSkinPreviewSettings.IsEmpty)
            {
                _sceneController.CharacterGeneration.GenerateBody(_characterContainer.MeshRenderer, _characterData.Item2);
            }
        }

        // PORTED_RVA: 0x4a1b070
        protected override void OnDeactivate()
        {
            _characterContainer.AnimatorController.Dispose();
            ReleasePreviewBody();
            Object.Destroy(_characterContainer.gameObject);
            if (!string.IsNullOrEmpty(_characterData.Item4))
            {
                _manager.LoadManager.GetLoader(LoaderType.Character).ReleaseAsset(_characterData.Item4);
            }
        }

        // PORTED_RVA: 0x4a1ae8c
        private void ReleasePreviewBody()
        {
            if (_characterData.Item2.Clothes != null)
            {
                _sceneController.CharacterGeneration.ReleaseBody(
                    _characterData.Item2,
                    _characterContainer != null ? _characterContainer.MeshRenderer : null,
                    true);
            }
            _characterData.Item2 = default;
        }
    }
}
