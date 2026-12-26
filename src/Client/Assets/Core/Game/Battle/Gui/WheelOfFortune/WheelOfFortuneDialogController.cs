// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneDialogController
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class WheelOfFortuneDialogController : global::Assets.Core.Game.Dialogs.DialogController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneContainer _container;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Game.Battle.Gui.WheelOfFortune.IWheelOfFortuneController _wheelOfFortuneController;

        public override string DialogId
        {
            // PORTED_RVA: 0x4c84b74
            get => "wheel_dialog";
        }

        // PORTED_RVA: 0x4c84bb4
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.RootGo;
        }

        // PORTED_RVA: 0x4c84bcc
        protected override void OnInit()
        {
            _battleController = Manager.GameSceneManager.CurrentScene.SceneController as global::Assets.Core.Game.Battle.BattleController;
        }

        // PORTED_RVA: 0x4c84ca4
        protected override void OnShow()
        {
            string contentId = GetParam<string>("content_id");
            global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject = GetParam<global::Assets.Core.Models.Users.LocationObject.ILocationObject>("location_object");
            global::System.Collections.Generic.IDictionary<string, object> paramsNode = Manager.References.ContentViews[contentId].ParamsNode;
            string type = global::Extensions.RawNodeExtension.GetString(paramsNode, "type", "");
            if (type == "vip")
            {
                _wheelOfFortuneController = CreateVipWheelOfFortuneController(locationObject);
            }
            else if (type == "home")
            {
                _wheelOfFortuneController = CreateHomeWheelOfFortuneController(paramsNode, locationObject);
            }
            else
            {
                throw new global::System.ArgumentOutOfRangeException();
            }
            _wheelOfFortuneController.Activate();
            PlayShowAnimation();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4c84f2c
        private global::Assets.Core.Game.Battle.Gui.WheelOfFortune.IWheelOfFortuneController CreateVipWheelOfFortuneController(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject)
        {
            global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel = (global::Assets.Core.Models.Users.LocationObject.LocationObjectModel)locationObject;
            global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> pair =
                _battleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(locationObjectModel);
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneObjectContainer container =
                (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneObjectContainer)pair.Value.Container;
            return new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneController(Manager, container);
        }

        // PORTED_RVA: 0x4c850b0
        private global::Assets.Core.Game.Battle.Gui.WheelOfFortune.IWheelOfFortuneController CreateHomeWheelOfFortuneController(global::System.Collections.Generic.IDictionary<string, object> paramsNode, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject)
        {
            global::Assets.Core.Models.Builder.Building.IBuilding building = (global::Assets.Core.Models.Builder.Building.IBuilding)locationObject;
            global::Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureContainer container =
                (global::Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureContainer)_battleController.BuilderController.GetBuildingController(building, building.X, building.Y).Container;
            return new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneController(
                Manager,
                new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneViewDescription(paramsNode),
                container);
        }

        // PORTED_RVA: 0x4c852d0
        private void PlayShowAnimation()
        {
            _container.Group.blocksRaycasts = false;
            _container.RootAnimation.Duration = GetParam<float>("enter_camera_duration");
            // PORTED_RVA: 0x4c86234
            _container.RootAnimation.AddOnFinish(_ => _container.Group.blocksRaycasts = true);
            _container.RootAnimation.Play();
        }

        // PORTED_RVA: 0x4c853f0
        private void UpdateView()
        {
            UpdateSpinButton();
            UpdateBottomPanel();
            UpdateCloseButton();
        }

        // PORTED_RVA: 0x4c856bc
        private void UpdateSpinButton()
        {
            _container.SpinButton.interactable = !_wheelOfFortuneController.UiLock && _wheelOfFortuneController.IsHasAttempts;
        }

        // PORTED_RVA: 0x4c85804
        private void UpdateBottomPanel()
        {
            int attemptsCount = _wheelOfFortuneController.AttemptsCount;
            _container.BottomPanel.State = attemptsCount != 0 ? 1 : 0;
            if (attemptsCount == 0)
            {
                _container.TimerText.text = global::Utils.TextHelper.ParsTime(_wheelOfFortuneController.RemainingTimeToUpdateAttempts.TotalSeconds);
            }
            else
            {
                _container.AttemptsCounterText.text = attemptsCount.ToString();
            }
        }

        // PORTED_RVA: 0x4c85a08
        private void UpdateCloseButton()
        {
            _container.CloseButton.interactable = !_wheelOfFortuneController.UiLock;
            _container.CloseButtonGroup.alpha = _wheelOfFortuneController.UiLock ? 0.6f : 1f;
        }

        // PORTED_RVA: 0x4c85410
        private void Attach()
        {
            Manager.ModelView.SecondsRate.OnTick += OnTimerTick;
            _container.SpinButton.onClick.AddListener(OnSpinButtonClick);
            _container.CloseButton.onClick.AddListener(CloseButtonClick);
            _wheelOfFortuneController.SpinCompleted += OnSpinCompleted;
            _wheelOfFortuneController.AttemptsChanged += OnAttemptsChanged;
        }

        // PORTED_RVA: 0x4c85b6c
        private void OnAttemptsChanged()
        {
            UpdateSpinButton();
            UpdateBottomPanel();
        }

        // PORTED_RVA: 0x4c85b84
        private void OnSpinButtonClick()
        {
            if (_wheelOfFortuneController.UiLock || !_wheelOfFortuneController.IsHasAttempts)
            {
                return;
            }
            _wheelOfFortuneController.SpinWheel();
            UpdateView();
        }

        // PORTED_RVA: 0x4c85d0c
        private void OnSpinCompleted()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c85d10
        private void CloseButtonClick()
        {
            if (_wheelOfFortuneController.UiLock)
            {
                return;
            }
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4c85dd0
        private void OnTimerTick()
        {
            if (_container.BottomPanel.State == 0)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4c85e10
        protected override void OnNativeReturn()
        {
            CloseButtonClick();
        }

        // PORTED_RVA: 0x4c85e14
        protected override void OnHide()
        {
            _wheelOfFortuneController.Deactivate();
            Detach();
        }

        // PORTED_RVA: 0x4c85ebc
        private void Detach()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnTimerTick;
            _container.SpinButton.onClick.RemoveListener(OnSpinButtonClick);
            _container.CloseButton.onClick.RemoveListener(CloseButtonClick);
            _wheelOfFortuneController.SpinCompleted -= OnSpinCompleted;
            _wheelOfFortuneController.AttemptsChanged -= OnAttemptsChanged;
        }

        // PORTED_RVA: 0x4c8616c
        protected override void OnDispose()
        {
            _container.RootAnimation.Stop();
            _wheelOfFortuneController.Deactivate();
            Detach();
        }

        // PORTED_RVA: 0x4c8622c
        public WheelOfFortuneDialogController()
        {
        }
    }
}
