// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera
{
    public class CameramanController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.Character.CharacterAnimatorController _animationController;
        private global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanViewDescription _viewDescription;
        private static readonly int ActionPose;
        private static readonly int ActionIndex;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Game.Battle.ScreenShot.ScreenShotController _screenShotController;

        // PORTED_RVA: 0x4ccfac0
        public event global::System.Action OnClose;

        // PORTED_RVA: 0x4cd0e88
        static CameramanController()
        {
            ActionPose = global::UnityEngine.Animator.StringToHash("ActionPose");
            ActionIndex = global::UnityEngine.Animator.StringToHash("ActionIndex");
        }

        // PORTED_RVA: 0x4ccfbf8
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _viewDescription = new global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanViewDescription(_manager.References.ContentViews["camera_ui"].ParamsNode);
            _battleController = (global::Assets.Core.Game.Battle.BattleController)_manager.GameSceneManager.CurrentScene.SceneController;
            _animationController = _battleController.Characters[manager.Player.Character].CharacterContainer.AnimatorController;

            for (int i = 0; i < Container.PhotoEmptionButtons.Count; i++)
            {
                Container.PhotoEmptionButtons[i].Init(_manager, _viewDescription.Emotions[i]);
            }

            Attach();
        }

        // PORTED_RVA: 0x4cd06d8
        public void Show()
        {
            Container.Root.SetActive(true);
            SelectEmotion(Container.PhotoEmptionButtons[0]);
        }

        // PORTED_RVA: 0x4cd0874
        public void Hide()
        {
            Container.Root.SetActive(false);
            _manager.Player.Character.CallAnimationStop();
        }

        // PORTED_RVA: 0x4cd04c8
        private void Attach()
        {
            Container.CloseButton.onClick.AddListener(OnCloseClick);
            Container.EmotionButton.onClick.AddListener(OnEmotionClick);
            Container.PhotoButton.onClick.AddListener(OnPhotoClick);

            for (int i = 0; i < Container.PhotoEmptionButtons.Count; i++)
            {
                Container.PhotoEmptionButtons[i].OnClick += SelectEmotion;
            }
        }

        // PORTED_RVA: 0x4cd0974
        private void Detach()
        {
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            Container.EmotionButton.onClick.RemoveListener(OnEmotionClick);
            Container.PhotoButton.onClick.RemoveListener(OnPhotoClick);

            for (int i = 0; i < Container.PhotoEmptionButtons.Count; i++)
            {
                Container.PhotoEmptionButtons[i].OnClick -= SelectEmotion;
            }
        }

        // PORTED_RVA: 0x4cd0c34
        private void OnCloseClick()
        {
            OnClose?.Invoke();
        }

        // PORTED_RVA: 0x4cd0c50
        private void OnEmotionClick()
        {
            Container.EmotionsPanel.SetActive(true);
        }

        // PORTED_RVA: 0x4cd0c78
        private void OnPhotoClick()
        {
            _screenShotController = new global::Assets.Core.Game.Battle.ScreenShot.ScreenShotController();
            _screenShotController.Init(_manager, _battleController.CameraSystemController.LocationCamera);
            _screenShotController.TakeScreenShot();

            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.SharePhotoDialog>("share_photo");
            dialog.Setup(_screenShotController);
            dialog.AddOnConfirm(DisposeScreenShot);
            dialog.Show();

            _manager.SoundManager.PlaySound("sounds_new_year_photo_shoot");
        }

        // PORTED_RVA: 0x4cd0e18
        private void DisposeScreenShot(bool ok)
        {
            if (_screenShotController != null)
            {
                _screenShotController.Dispose();
                _screenShotController = null;
            }
        }

        // PORTED_RVA: 0x4cd075c
        private void SelectEmotion(global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.PhotoEmptionButton button)
        {
            Container.EmotionsPanel.SetActive(false);
            _animationController.AnimatorSetTrigger(ActionPose);
            _animationController.AnimatorSetInteger(ActionIndex, button.Index);
            Container.EmotionButtonIcon.sprite = _manager.LoadManager.GetSprite(button.SpriteName);
            Container.EmotionButtonIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x4cd0e4c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            DisposeScreenShot(false);
            Detach();
        }

        // PORTED_RVA: 0x4cd0e80
        public CameramanController()
        {
        }
    }
}
