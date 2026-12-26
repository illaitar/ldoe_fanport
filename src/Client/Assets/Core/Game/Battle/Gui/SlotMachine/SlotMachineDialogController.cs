// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineDialogController
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class SlotMachineDialogController : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineContainer Container;
        private global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineViewModel _slotMachine;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectModel _slotMachineLocationObjectModel;

        public override string DialogId
        {
            // PORTED_RVA: 0x4c9b064
            get => "slot_machine_dialog";
        }

        // PORTED_RVA: 0x4c9b0a4
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return Container.RootGo;
        }

        // PORTED_RVA: 0x4c9b0bc
        protected override void OnInit()
        {
            _battleController = Manager.GameSceneManager.CurrentScene.SceneController as global::Assets.Core.Game.Battle.BattleController;
            Container.QuestsListViewController.Init(Manager, global::Assets.Core.Models.QuestsNew.View.QuestsListContext.SlotMachine);
        }

        // PORTED_RVA: 0x4c9b1b8
        protected override void OnShow()
        {
            string targetId = GetParam<string>("target_id");
            _slotMachineLocationObjectModel = GetLocationObjectModel(targetId);
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.ISlotMachineObjectContainer container =
                (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.ISlotMachineObjectContainer)
                    _battleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(_slotMachineLocationObjectModel).Value.Container;
            _slotMachine = new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotMachineViewModel(Manager.Player.Context, GetParam<string>("content_id"));
            _slotMachine.Init(container);
            PlayShowAnimation();
            UpdateBet();
            UpdateShowDropChanceState();
            UpdateCoins(true);
            Attach();
        }

        // PORTED_RVA: 0x4c9b3f0
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectModel GetLocationObjectModel(string targetId)
        {
            // PORTED_RVA: 0x4c9e974
            return global::System.Linq.Enumerable.FirstOrDefault(
                _battleController.LocationController.ObjectsCollection.LyingObjectValuesCollection,
                locationObject => locationObject.Key.Id == targetId).Key;
        }

        // PORTED_RVA: 0x4c9bd14
        private void PlayShowAnimation()
        {
            Container.Group.blocksRaycasts = false;
            Container.RootAnimation.Duration = GetParam<float>("enter_camera_duration");
            Container.RootAnimation.AddOnFinish(OnShowAnimationFinish);
            Container.RootAnimation.Play();
            Container.SpinButton.interactable = true;
        }

        // PORTED_RVA: 0x4c9c1d4
        private void Attach()
        {
            _slotMachine.ActiveUi += OnActiveUi;
            _slotMachine.Auto += OnAuto;
            _slotMachine.SpinComplete += OnSpinComplete;
            _slotMachine.CoinsResource.AmountChanged += OnCoinsAmountChanged;
            _slotMachine.ShowNotification += OnShowNotify;
            Container.SpinButton.onClick.AddListener(SpinButtonClick);
            Container.AutoSpinButton.onClick.AddListener(AutoSpinButtonClick);
            Container.StopAutoSpinButton.onClick.AddListener(StopAutoSpinButtonClick);
            Container.IncBetButton.onClick.AddListener(IncBetButtonClick);
            Container.DecBetButton.onClick.AddListener(DecBetButtonClick);
            Container.CloseButton.onClick.AddListener(CloseButtonClick);
            Container.AddCoinsButton.onClick.AddListener(AddCoinsButtonClick);
            if (Container.DropChanceInfoButton != null)
            {
                Container.DropChanceInfoButton.onClick.AddListener(OnDropChanceInfoButtonClick);
            }
        }

        // PORTED_RVA: 0x4c9c9f4
        private void OnShowAnimationFinish(global::Assets.Core.Any.Tween.TweenAnimation obj)
        {
            _slotMachine.CheckSuperGame();
            Container.Group.blocksRaycasts = true;
            Container.RootAnimation.ClearCallbacks();
        }

        // PORTED_RVA: 0x4c9cb08
        private void SpinButtonClick()
        {
            if (_slotMachine.SpinLock)
            {
                return;
            }
            if (!_slotMachine.CheckPrice())
            {
                AddCoinsButtonClick();
                return;
            }
            Container.SpinButton.interactable = false;
            Container.CloseButton.interactable = false;
            Container.CloseButtonGroup.alpha = 0.6f;
            if (_slotMachine.IsAutoSpin)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.SpinButtonGo, false);
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.StopAutoSpinButtonGo, true);
            }
            _slotMachine.Spin();
        }

        // PORTED_RVA: 0x4c9d230
        private void AutoSpinButtonClick()
        {
            _slotMachine.AutoSpin();
            if (_slotMachine.IsAutoSpin && !_slotMachine.SpinLock)
            {
                SpinButtonClick();
            }
        }

        // PORTED_RVA: 0x4c9d2cc
        private void StopAutoSpinButtonClick()
        {
            _slotMachine.AutoSpin();
        }

        // PORTED_RVA: 0x4c9d30c
        private void IncBetButtonClick()
        {
            _slotMachine.IncBet();
            UpdateBet();
        }

        // PORTED_RVA: 0x4c9d3b0
        private void DecBetButtonClick()
        {
            _slotMachine.DecBet();
            UpdateBet();
        }

        // PORTED_RVA: 0x4c9d09c
        private void AddCoinsButtonClick()
        {
            if (_slotMachine.SpinLock)
            {
                return;
            }
            global::System.Collections.Generic.Dictionary<string, object> param = new global::System.Collections.Generic.Dictionary<string, object>();
            param["pack_id"] = "caps_pack_small";
            // PORTED_RVA: 0x4c9e970
            param["action"] = new global::System.Action(() => OnShopClose());
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x4c9d424
        private void OnDropChanceInfoButtonClick()
        {
            if (_slotMachine.SpinLock)
            {
                return;
            }
            Manager.ModelView.DialogsModel.OverlayDialogs.Get("slot_machine_combinations").Show();
        }

        // PORTED_RVA: 0x4c9d524
        private void OnShopClose()
        {
            global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase useSlotActionDesc = Player.References.LocationActions["use_slot_machine"];
            global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction useSlotAction =
                global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                    useSlotActionDesc.Type, useSlotActionDesc, _battleController.BattleContext, Player.Character, _slotMachineLocationObjectModel);
            _battleController.Location.Actions.AddAction(useSlotAction);
            global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase convertCoinsActionDesc = Player.References.LocationActions["convert_slot_machine_coins"];
            global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction convertCoinsAction =
                global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction>(
                    convertCoinsActionDesc.Type, convertCoinsActionDesc, _battleController.BattleContext, Player.Character, _slotMachineLocationObjectModel);
            _battleController.Location.Actions.AddAction(convertCoinsAction);
        }

        // PORTED_RVA: 0x4c9d908
        private void CloseButtonClick()
        {
            if (_slotMachine.SpinLock)
            {
                return;
            }
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4c9be50
        private void UpdateBet()
        {
            Container.BetAmount.text = string.Format("Bet: {0}", _slotMachine.GetBet());
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition betPosition = _slotMachine.GetBetPosition();
            Container.IncBetButton.interactable = betPosition != global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition.Right;
            Container.DecBetButton.interactable = betPosition != global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BetPosition.Left;
        }

        // PORTED_RVA: 0x4c9bff4
        private void UpdateCoins(bool immediately)
        {
            Container.CounterAnimation.Stop();
            double amount = _slotMachine.CoinsResource.GetAmount();
            float target = (float)amount;
            float duration = amount - Container.CounterAnimation.To > 100.0 ? 2f : 1f;
            float from = immediately ? target : Container.CounterAnimation.CurrentValue;
            Container.CounterAnimation.From = from;
            Container.CounterAnimation.To = target;
            Container.CounterAnimation.Delay = from < target ? 0.2f : 0f;
            if (_slotMachine.IsAutoSpin)
            {
                Container.CounterAnimation.Delay *= 0.6f;
            }
            Container.CounterAnimation.Duration = duration;
            Container.CounterAnimation.Play(immediately);
            if (target > from && !immediately)
            {
                Container.CoinsScaleAnimation.Duration = duration;
                if (_slotMachine.IsAutoSpin)
                {
                    Container.CoinsScaleAnimation.Delay *= 0.6f;
                }
                Container.CoinsScaleAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4c9bf48
        private void UpdateShowDropChanceState()
        {
            if (Container.DropChanceState != null)
            {
                Container.DropChanceState.State = _slotMachine.GetShowDropChanceState();
            }
        }

        // PORTED_RVA: 0x4c9dca0
        private void OnActiveUi(bool state)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.RootGo, state);
        }

        // PORTED_RVA: 0x4c9dcc0
        private void OnAuto(bool state)
        {
            Container.AutoSpinButtonText.color = state ? Container.AutoSpinColor : global::UnityEngine.Color.white;
            if (!state || _slotMachine.SpinLock)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.SpinButtonGo, !state);
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.StopAutoSpinButtonGo, state);
            }
        }

        // PORTED_RVA: 0x4c9dd74
        private void OnSpinComplete()
        {
            Container.CloseButton.interactable = !_slotMachine.SpinLock;
            Container.CloseButtonGroup.alpha = Container.CloseButton.interactable ? 1f : 0.6f;
            Container.SpinButton.interactable = true;
        }

        // PORTED_RVA: 0x4c9de04
        private void OnCoinsAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            UpdateCoins(false);
        }

        // PORTED_RVA: 0x4c9de0c
        private void OnShowNotify(string rewardAmount, string icon)
        {
            Manager.GameSceneManager.CurrentScene.SceneController.UiController.FollowNotify(
                rewardAmount,
                global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral,
                false,
                icon);
        }

        // PORTED_RVA: 0x4c9df60
        protected override void OnNativeReturn()
        {
            CloseButtonClick();
        }

        // PORTED_RVA: 0x4c9df64
        protected override void OnHide()
        {
            _slotMachine.Dispose();
            Detach();
        }

        // PORTED_RVA: 0x4c9e0c4
        private void Detach()
        {
            _slotMachine.ActiveUi -= OnActiveUi;
            _slotMachine.Auto -= OnAuto;
            _slotMachine.SpinComplete -= OnSpinComplete;
            _slotMachine.CoinsResource.AmountChanged -= OnCoinsAmountChanged;
            _slotMachine.ShowNotification -= OnShowNotify;
            Container.SpinButton.onClick.RemoveListener(SpinButtonClick);
            Container.AutoSpinButton.onClick.RemoveListener(AutoSpinButtonClick);
            Container.StopAutoSpinButton.onClick.RemoveListener(StopAutoSpinButtonClick);
            Container.IncBetButton.onClick.RemoveListener(IncBetButtonClick);
            Container.DecBetButton.onClick.RemoveListener(DecBetButtonClick);
            Container.CloseButton.onClick.RemoveListener(CloseButtonClick);
            Container.AddCoinsButton.onClick.RemoveListener(AddCoinsButtonClick);
            if (Container.DropChanceInfoButton != null)
            {
                Container.DropChanceInfoButton.onClick.RemoveListener(OnDropChanceInfoButtonClick);
            }
        }

        // PORTED_RVA: 0x4c9e8e0
        protected override void OnDispose()
        {
            Container.CounterAnimation.Stop();
            Container.CoinsScaleAnimation.Stop();
            Container.RootAnimation.Stop();
            Container.QuestsListViewController.Dispose();
            _slotMachine.Dispose();
            Detach();
        }

        // PORTED_RVA: 0x4c9e968
        public SlotMachineDialogController()
        {
        }
    }
}
