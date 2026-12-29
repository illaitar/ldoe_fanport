// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Preinitialized;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Extensions;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.DeathScreen
{
    public class DeathScreenController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.Characters.CharacterModel _playerCharacter;
        private global::Assets.Core.Game.Battle.Character.CharacterController _playerCharacterController;
        private global::Assets.Core.Models.Actions.IActionDescription _adsInsuranceReviveAction;
        private global::Assets.Core.Models.Actions.IActionDescription _freeInsuranceReviveAction;
        private global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction _coinReviveAction;
        private global::Models.Model.GlobalTimers.IGlobalTimer _globalTimer;
        private global::Assets.Core.Models.Resources.IResource _lastAdsInsuranceReviveTs;
        private global::Assets.Core.Game.Dialogs.AdsButtonController _adsButtonController;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private bool _isShown;
        private global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollController _itemsScrollController;
        private global::Assets.Core.UI.Common.ResourceView.ResourceViewController _currencyViewController;
        private bool _isProcessing;
        private int _reviveDelaySeconds;
        private int _reviveRemainingSeconds;

        // PORTED_RVA: 0x4cebc98
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            _manager = manager;
            _battleController = battleController;

            _adsButtonController = new AdsButtonController(_manager, Container.InsuranceReviveButtonContainer, "revive");
            _adsButtonController.Activate();
            _adsButtonController.Clicked += OnAdsInsuranceReviveButtonClicked;

            Container.FreeInsuranceReviveButton.onClick.AddListener(OnFreeInsuranceReviveButtonClicked);
            Container.ReviveButton.onClick.AddListener(OnReviveButtonClick);
            Container.CoinReviveButton.onClick.AddListener(OnCoinReviveButtonClicked);

            _arguments = (Arguments)_manager.EntityContext.Arguments.Clone();
            _arguments.Set("location", _manager.LocationsManager.Current);
            _arguments.Set("sublabel", _manager.LocationsManager.Current?.Id);

            _playerCharacter = _manager.Player.Character;
            _playerCharacterController = _battleController.Characters[_playerCharacter];
            _playerCharacterController.OnDead += OnPlayerCharacterDead;

            if (_playerCharacter.Stats["health"].GetAmount() <= 0.0)
            {
                OnPlayerCharacterDead(_playerCharacterController);
            }

            IDictionary<string, object> paramsNode = _manager.References.ContentViews["death_screen"].ParamsNode;
            string adsActionId = paramsNode.GetString("insurance_revive_action", "");
            string freeActionId = paramsNode.GetString("insurance_free_revive_action", "");
            string globalTimerId = paramsNode.GetString("global_timer_id", "");
            string lastTsResourceId = paramsNode.GetString("last_ads_insurance_revive_ts_resource_id", "");

            _adsInsuranceReviveAction = _manager.References.Actions[adsActionId];
            _freeInsuranceReviveAction = _manager.References.Actions[freeActionId];
            _coinReviveAction = _manager.References.SyncActions[paramsNode.GetString("coin_revive_action", "")];
            _globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[globalTimerId];
            _lastAdsInsuranceReviveTs = _manager.Player.Resources[lastTsResourceId];
            _reviveDelaySeconds = paramsNode.GetInt("revive_delay_seconds", 0);

            _itemsScrollController = new DeathScreenItemsScrollController(_manager, Container.ItemsScrollAdapter, _playerCharacter, Container);
            _itemsScrollController.Activate();

            Framework.Legacy.Ecs.Resource.IResource coinsResource = _manager.SyncGameManager.Models.UserModel.Resources["coins"];
            _currencyViewController = new ResourceViewController(_manager, Container.CurrencyResourceView, new SimpleResourceViewFormatter(), coinsResource.AsResourceProvider());
            _currencyViewController.Activate();

            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogShown += OnPreinitializedDialogShown;
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogHidden += OnPreinitializedDialogClosed;
        }

        // PORTED_RVA: 0x4cecc24
        private void OnSecondRateTick()
        {
            if (!_isShown)
            {
                return;
            }
            if (_reviveRemainingSeconds > 0)
            {
                _reviveRemainingSeconds--;
            }
            UpdateViewState();
        }

        // PORTED_RVA: 0x4cecc44
        private void UpdateViewState()
        {
            bool isCooldown;
            TimeSpan remainingTime;
            bool isBlocked;

            if (!CheckAdsInsurance())
            {
                isCooldown = false;
                isBlocked = true;
                remainingTime = TimeSpan.Zero;
            }
            else
            {
                (isCooldown, remainingTime) = GetAdsInsuranceCooldownRemainingTime();
                isBlocked = isCooldown;
            }

            SetupReviveButtons();
            UpdateReviveButton();

            _adsButtonController.SetTimer(false, 0.0);
            _adsButtonController.SetInteractable(false);
            if (Container.InsuranceReviveButtonContainer != null)
            {
                Container.InsuranceReviveButtonContainer.gameObject.SetActive(false);
            }
            if (Container.CoinReviveButton != null)
            {
                Container.CoinReviveButton.gameObject.SetActive(false);
            }
            if (Container.CurrencyResourceView != null)
            {
                Container.CurrencyResourceView.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ced04c
        private global::System.ValueTuple<bool, global::System.TimeSpan> GetAdsInsuranceCooldownRemainingTime()
        {
            double ts = _lastAdsInsuranceReviveTs.GetAmount();
            (bool completed, _) = _globalTimer.GetCompletionInfo(TimeSpan.FromSeconds((long)ts));
            (_, TimeSpan remaining) = _globalTimer.GetActivityInfo();
            return (!completed, remaining);
        }

        // PORTED_RVA: 0x4cecafc
        private void OnPlayerCharacterDead(global::Assets.Core.Game.Battle.Character.CharacterController characterController)
        {
            _manager.Player.SaveLastDeadCharacter();
            _manager.ModelView.DialogsModel.HideDialogImmediate();
            _manager.ModelView.DialogsModel.HideAllOverlayDialogs(true);
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.HideDialog();
            StartCoroutine(ShowScreen());
        }

        // PORTED_RVA: 0x4ced36c
        private global::System.Collections.IEnumerator ShowScreen()
        {
            yield return null;
            yield return null;

            _isShown = true;
            _reviveRemainingSeconds = _reviveDelaySeconds;
            Container.Root.SetActive(true);
            UpdateViewState();

            string lifeTime = TextHelper.ParsTime(_manager.TsNow.Now - _playerCharacter.TsCreate);
            Container.TimeLife.text = string.Format(lifeTime);

            if (_playerCharacter.DeathReason.IsViolentDeath)
            {
                ShowViolentDeathReason(_playerCharacter.DeathReason);
            }
            else
            {
                ShowAccidentDeathReason(_playerCharacter.DeathReason.HitSource);
            }

            TrackRobodogItems();
            Container.ItemsScrollAdapter.gameObject.SetActive(true);
            _itemsScrollController.Show();

            int price = (int)_coinReviveAction.SyncPrice.GetAmount(_manager.Player);
            Container.CoinRevivePrice.text = price.ToString();
            SetupReviveButtons();
            Container.BackgrounAnimation.Play();
        }

        // PORTED_RVA: 0x4ced400
        private void ShowViolentDeathReason(global::Assets.Core.Models.Characters.IDeathReason deathReason)
        {
            if (deathReason.IsAccidentDeathFromAvatar)
            {
                Container.CaptionLabel.text = LocalizationManager.GetTermTranslation("death_screen_caption_died");
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("death_screen_reason_occasionally");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "occasionally");
            }
            else if (deathReason.IsDeathFromBot)
            {
                Container.CaptionLabel.text = LocalizationManager.GetTermTranslation("death_screen_caption_killed");
                string weaponTerm = deathReason.LastHitWeaponId == "fist"
                    ? "death_screen_fists"
                    : _manager.References.InventoryStackViews[deathReason.LastHitWeaponId].Name;
                Container.ReasonLabel.text = string.Format(
                    LocalizationManager.GetTermTranslation("death_screen_killed_by"),
                    LocalizationManager.GetTermTranslation(weaponTerm));
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "bot");
            }
            else if (!string.IsNullOrEmpty(deathReason.LastHitCharacterName))
            {
                Container.CaptionLabel.text = LocalizationManager.GetTermTranslation("death_screen_caption_killed_by_creature");
                Container.ReasonLabel.text = string.Format(
                    LocalizationManager.GetTermTranslation("death_screen_killed_by_creature"),
                    LocalizationManager.GetTermTranslation(deathReason.LastHitCharacterName));
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "zombie", deathReason.LastHitCharacter?.AvatarDescription.Id);
            }
            else
            {
                Container.CaptionLabel.text = LocalizationManager.GetTermTranslation("death_screen_caption_died");
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("death_screen_reason_occasionally");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "zombie", deathReason.LastHitCharacter?.AvatarDescription.Id);
            }
        }

        // PORTED_RVA: 0x4cedc18
        private void ShowAccidentDeathReason(global::Assets.Core.Models.Characters.HitSource hitSource)
        {
            Container.CaptionLabel.text = LocalizationManager.GetTermTranslation("death_screen_caption_died");
            if (hitSource == HitSource.Radiation)
            {
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("sync_death_reason_radiation");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "radiation");
            }
            else if (hitSource == HitSource.Thirst)
            {
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("death_screen_reason_thirst");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "thirst");
            }
            else if (hitSource == HitSource.Hunger)
            {
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("death_screen_reason_hunger");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "hunger");
            }
            else
            {
                Container.ReasonLabel.text = LocalizationManager.GetTermTranslation("death_screen_reason_occasionally");
                _manager.AnalyticsManager.PlayerDeath(_manager.LocationsManager.Current.Id, "occasionally");
            }
        }

        // PORTED_RVA: 0x4cedf98
        private void TrackRobodogItems()
        {
            CharacterModel robodogCharacter = _manager.Player.RobodogModel?.CharacterModel;
            if (robodogCharacter == null)
            {
                return;
            }
            string locationId = _manager.LocationsManager.Current.Id;
            foreach (IInventoryCell cell in robodogCharacter.Inventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    _manager.AnalyticsManager.RobodogItemOnDeath(locationId, cell.Stack.Id, cell.Stack.GetAmount());
                }
            }
        }

        // PORTED_RVA: 0x4cee584
        private void OnFreeInsuranceReviveButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!_freeInsuranceReviveAction.Check(_manager.Player, _arguments))
            {
                return;
            }
            string locationId = _manager.LocationsManager.Current?.Id;
            _freeInsuranceReviveAction.Make(_manager.Player, _arguments);
            _manager.AnalyticsManager.SendRevival("free_revive", locationId, 0);
        }

        // PORTED_RVA: 0x4cee778
        private async void OnAdsInsuranceReviveButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!_adsInsuranceReviveAction.Check(_manager.Player, _arguments))
            {
                return;
            }
            string locationId = _manager.LocationsManager.Current?.Id;
            var (success, _) = await _adsInsuranceReviveAction.MakeAsync(_manager.Player, _arguments);
            if (success)
            {
                _manager.AnalyticsManager.SendRevival("ads_revive", locationId);
            }
        }

        // PORTED_RVA: 0x4cee81c
        private bool IsInsuranceActive()
        {
            return CheckFreeInsurance() || CheckAdsInsurance();
        }

        // PORTED_RVA: 0x4cee844
        private bool CheckFreeInsurance()
        {
            return _freeInsuranceReviveAction.Check(_manager.Player, _manager.Player.Context.Arguments);
        }

        // PORTED_RVA: 0x4cecf60
        private bool CheckAdsInsurance()
        {
            return _adsInsuranceReviveAction.Check(_manager.Player, _manager.Player.Context.Arguments);
        }

        // PORTED_RVA: 0x4ced278
        private void SetupReviveButtons()
        {
            Container.SetButtonsLayout(false, false);
        }

        // PORTED_RVA: 0x4ced2b0
        private void UpdateReviveButton()
        {
            Container.ReviveButton.interactable = _reviveRemainingSeconds <= 0 && !_isProcessing;
            Container.ReviveButtonTimerState.State = _reviveRemainingSeconds > 0 ? 1 : 0;
            if (_reviveRemainingSeconds > 0)
            {
                Container.ReviveButtonTimerText.text = _reviveRemainingSeconds.ToString();
            }
        }

        // PORTED_RVA: 0x4cee930
        private void OnReviveButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _manager.AnalyticsManager.SendRevival("free_revive", _manager.LocationsManager.Current?.Id);
            _manager.Player.SetRevive();
            _battleController.Location.StopOnLeave();
            _manager.Player.GlobalMapMovement.SetLocationToHome();
        }

        // PORTED_RVA: 0x4ceea38
        private async void OnCoinReviveButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_isProcessing || !_manager.Player.ServerCommandModel.IsEmpty || _manager.LocationsManager.Current == null || !_coinReviveAction.CheckRequirement(_manager.Player))
            {
                return;
            }
            if (!_coinReviveAction.CheckPrice(_manager.Player))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object> { { "category", "money" } });
                return;
            }

            _isProcessing = true;
            SetButtonsInteractable(false);

            bool isAbTestGroup = _manager.References.Requirements["coin_revive_dynamic_price_ab_requirement"].Requirement.Check(_manager.Player.Context.Player);
            int amount = (int)_coinReviveAction.SyncPrice.GetAmount(_manager.Player);
            CoinReviveCommand command = new CoinReviveCommand(_manager.Player, _manager.LocationsManager.Current.Id, amount, _coinReviveAction, isAbTestGroup);

            var (result, _) = await _manager.Player.ServerCommandModel.AddAction(command);
            if (result.IsLeft)
            {
                _isProcessing = false;
                SetButtonsInteractable(true);
            }
        }

        // PORTED_RVA: 0x4ceeae0
        private void OnPreinitializedDialogShown(global::Assets.Core.Game.Dialogs.Preinitialized.IPreinitializedDialogController dialogController)
        {
            Container.SetVisibleState(false);
        }

        // PORTED_RVA: 0x4ceeaf8
        private void OnPreinitializedDialogClosed(global::Assets.Core.Game.Dialogs.Preinitialized.IPreinitializedDialogController dialogController)
        {
            if (_isShown && !_manager.ModelView.DialogsModel.PreinitializedDialogsModelView.IsShown)
            {
                Container.SetVisibleState(true);
            }
        }

        // PORTED_RVA: 0x4ceeb54
        private void SetButtonsInteractable(bool interactable)
        {
            Container.ReviveButton.interactable = interactable && _reviveRemainingSeconds <= 0;
            Container.FreeInsuranceReviveButton.interactable = interactable;
            Container.CoinReviveButton.interactable = interactable && _coinReviveAction.CheckRequirement(_manager.Player);
            _adsButtonController.SetInteractable(interactable);
        }

        // PORTED_RVA: 0x4ceecb8
        public override void Dispose()
        {
            _isShown = false;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _playerCharacterController.OnDead -= OnPlayerCharacterDead;
            _adsButtonController.Clicked -= OnAdsInsuranceReviveButtonClicked;
            _adsButtonController.Deactivate();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogShown -= OnPreinitializedDialogShown;
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogHidden -= OnPreinitializedDialogClosed;

            Container.FreeInsuranceReviveButton.onClick.RemoveListener(OnFreeInsuranceReviveButtonClicked);
            Container.ReviveButton.onClick.RemoveListener(OnReviveButtonClick);
            Container.CoinReviveButton.onClick.RemoveListener(OnCoinReviveButtonClicked);

            _itemsScrollController.Deactivate();
            _currencyViewController.Deactivate();
            if (Container.Root.activeSelf)
            {
                Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4cef038
        public DeathScreenController()
        {
        }
    }
}
