// PORTED_CLASS: Assets.Core.Any.BattlerHud.MainUiHudBattlerController
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using UnityEngine;

namespace Assets.Core.Any.BattlerHud
{
    public class MainUiHudBattlerController : SinglePoolItemController
    {
        [SerializeField]
        private UiHpHudBattlerController _uiHpHudBattlerController;

        [SerializeField]
        private UiEffectsHudBattlerController _uiEffectsHudBattlerController;

        [SerializeField]
        private FollowUi _followUi;

        private GameManager _gameManager;
        private CharacterModel _characterModel;
        private MainUiHudBattlerDescription _description;

        // PORTED_RVA: 0x5348bc0
        public void Init(GameManager gameManager, CharacterModel characterModel, AvatarViewDescription avatarViewDescription)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _gameManager = gameManager;
            _characterModel = characterModel;

            ContentView view = _gameManager.References.ContentViews["battler_ui_hud"];
            _description = new MainUiHudBattlerDescription("", view.ParamsNode);

            _uiHpHudBattlerController.Init(_description.HpHudDescription, _characterModel, avatarViewDescription);
            _uiEffectsHudBattlerController.Init(_description.EffectsHudDescription, _gameManager, _characterModel);

            if (_gameManager.GameSceneManager.CurrentScene.SceneController is BattleController battleController)
            {
                IUiController uiController = battleController.BattleUiController;
                _followUi.Init(uiController.MainCanvas, uiController.MainCamera);
                _followUi.Follow(new FollowTransformTarget(transform, true), avatarViewDescription.BattlerHpBarOffset);
            }
        }

        // PORTED_RVA: 0x534920c
        private void Update()
        {
            if (!InitedController || _characterModel == null)
            {
                return;
            }

            transform.position = _characterModel.Position;
        }

        // PORTED_RVA: 0x5349270
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            base.Dispose();
            _uiHpHudBattlerController.Dispose();
            _uiEffectsHudBattlerController.Dispose();
            _followUi.Dispose();
        }

        // PORTED_RVA: 0x53492e0
        public MainUiHudBattlerController()
        {
        }
    }
}
