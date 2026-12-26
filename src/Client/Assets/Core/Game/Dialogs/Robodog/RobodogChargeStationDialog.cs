// PORTED_CLASS: Assets.Core.Game.Dialogs.Robodog.RobodogChargeStationDialog
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Robodog
{
    public class RobodogChargeStationDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private RobodogChargeStationDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private LimitedResource _energyResource;
        private TooltipModelView _tooltipModelView;
        private AdsButtonController _skipAdsButton;
        private ISyncPrice _skipPrice;
        private IServerCommandModel _commandModel;
        private string _putOnChargeTerm;
        private string _takeOffChargeTerm;
        private string _statusChargingTerm;
        private string _statusChargedTerm;
        private string _statusNoDogTerm;
        private string _robodogTooltipTitle;
        private string _robodogTooltipDescription;
        private string _infoDialogView;
        private string _infoContentView;
        private string _chargeOnSound;
        private string _chargeOffSound;
        private const string EnergyResourceId = "robodog_energy";
        private const string SkipAdUnit = "skip_workbenches";
        private const string InfoFirstOpenPrefKey = "robodog_charge_station_first_open_show_info_dialog";

        // PORTED_RVA: 0x4e97fa0
        public override string DialogId => "robodog_charge_station_dialog";

        // PORTED_RVA: 0x4e97fe0
        protected override void OnInit()
        {
            _putOnChargeTerm = GetDialogParam<string>("put_on_charge_button_term");
            _takeOffChargeTerm = GetDialogParam<string>("take_off_charge_button_term");
            _statusChargingTerm = GetDialogParam<string>("status_charging_term");
            _statusChargedTerm = GetDialogParam<string>("status_charged_term");
            _statusNoDogTerm = GetDialogParam<string>("status_no_dog_term");
            _robodogTooltipTitle = GetDialogParam<string>("robodog_tooltip_title");
            _robodogTooltipDescription = GetDialogParam<string>("robodog_tooltip_description");
            _infoDialogView = GetDialogParam<string>("info_dialog_view");
            _infoContentView = GetDialogParam<string>("info_content_view");
            _chargeOnSound = GetDialogParam<string>("charge_on_sound");
            _chargeOffSound = GetDialogParam<string>("charge_off_sound");
            _skipPrice = Manager.Player.References.SyncPrices[GetDialogParam<string>("skip_charge_price_id")];
        }

        // PORTED_RVA: 0x4e98328
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x4e98340
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<RobodogChargeStationDialogContainer>(DialogId);
            _container.Root.SetSafeActive(true);
            InventoryUiController.ShowWithBackpack();
            InventoryUiController.Container.TakeAllButton.SetActive(false);
            InventoryUiController.Container.MergeButton.SetActive(false);
            InventoryUiController.Container.PutAllButton.SetActive(false);

            _buttonsHandler = new InventoryButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController);

            _energyResource = Manager.Player.Resources.Get<LimitedResource>(EnergyResourceId);
            _tooltipModelView = Manager.ModelView.TooltipModelView;
            _commandModel = Manager.Player.ServerCommandModel;
            Manager.Player.RobodogModel.ApplyCharge();

            _skipAdsButton = new AdsButtonController(
                Manager,
                _container.SkipByAdsButtonContainer,
                SkipAdUnit);
            _skipAdsButton.Activate();

            Attach();
            UpdateTitle();
            UpdateChargeButton();
            UpdateEnergy();
            TryToShowInfoDialog();
        }

        // PORTED_RVA: 0x4e98a3c
        private void UpdateTitle()
        {
            if (Manager.Player.RobodogModel.TryGetBuiltChargingStationId(out string furnitureId))
            {
                string name = Manager.References.FurnitureViews[furnitureId].Name;
                _container.SetTitle(LocalizationManager.GetTermTranslation(name));
            }
        }

        // PORTED_RVA: 0x4e98eec
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InventoryUiController.HideWithBackpack();
            InnerDispose();
        }

        // PORTED_RVA: 0x4e986d0
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ChargeButton.onClick.AddListener(OnChargeButtonClick);
            _container.InfoButton.onClick.AddListener(ShowInfoDialog);
            _container.DogIconClick.AddOnTapAction(OnDogIconTap);
            _container.SkipByCoinsButton.onClick.AddListener(OnSkipByCoinsClick);
            _skipAdsButton.Clicked += OnSkipByAdsClick;
            _energyResource.AmountChanged += OnEnergyChanged;
            _energyResource.BoostChanged += OnEnergyChanged;
            Manager.ModelView.SecondsRate.OnTick += OnChargeTick;
        }

        // PORTED_RVA: 0x4e98f90
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_energyResource != null)
            {
                _energyResource.AmountChanged -= OnEnergyChanged;
                _energyResource.BoostChanged -= OnEnergyChanged;
            }

            if (_container != null)
            {
                _container.ChargeButton.onClick.RemoveListener(OnChargeButtonClick);
                _container.InfoButton.onClick.RemoveListener(ShowInfoDialog);
                _container.DogIconClick.RemoveOnTapAction(OnDogIconTap);
                _container.SkipByCoinsButton.onClick.RemoveListener(OnSkipByCoinsClick);
            }

            if (_skipAdsButton != null)
            {
                _skipAdsButton.Clicked -= OnSkipByAdsClick;
            }

            _tooltipModelView?.HideTooltip();
            Manager.ModelView.SecondsRate.OnTick -= OnChargeTick;
        }

        // PORTED_RVA: 0x4e99350
        private void OnDogIconTap(PointerEventData eventData, bool state)
        {
            if (state && !Manager.Player.RobodogModel.IsActive)
            {
                _tooltipModelView.ShowTooltip(
                    _robodogTooltipTitle,
                    _robodogTooltipDescription,
                    eventData.position,
                    Vector3.zero);
                return;
            }

            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4e99438
        private void OnChargeTick()
        {
            Manager.Player.RobodogModel.ApplyCharge();
        }

        // PORTED_RVA: 0x4e99468
        private void OnSkipByCoinsClick()
        {
            IArguments arguments = BuildSkipPriceArguments();
            if (!_skipPrice.Check(Player, arguments))
            {
                arguments.Release();
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" },
                    { "action", new Action(OnShopClosed) }
                };
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
                return;
            }

            if (!_commandModel.IsEmpty)
            {
                arguments.Release();
                return;
            }

            int cost = (int)_skipPrice.GetAmount(Player, arguments);
            arguments.Release();

            if (cost <= 0)
            {
                Manager.Player.RobodogModel.SkipCharge();
                return;
            }

            _commandModel.AddAction(new SkipRobodogChargeCommand(
                "skip_robodog_charge",
                Manager.Player,
                cost,
                _skipPrice.ResourceId));
        }

        // PORTED_RVA: 0x4e99a50
        private IArguments BuildSkipPriceArguments()
        {
            Arguments arguments = Arguments.GetFromPoolAndPrepare(null);
            arguments.AddDouble("value", Manager.Player.RobodogModel.GetSecondsUntilFullCharge());
            return arguments;
        }

        // PORTED_RVA: 0x4e99b08
        private void OnShopClosed()
        {
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId));
        }

        // PORTED_RVA: 0x4e99bd0
        private void ShowInfoDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("content_view", _infoContentView);
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_infoDialogView, param));
        }

        // PORTED_RVA: 0x4e98e2c
        private async void TryToShowInfoDialog()
        {
            if (LdoePlayerPrefs.GetInt(InfoFirstOpenPrefKey, 0) == 1)
            {
                return;
            }

            LdoePlayerPrefs.SetInt(InfoFirstOpenPrefKey, 1);
            await Task.Yield();
            ShowInfoDialog();
        }

        // PORTED_RVA: 0x4e99d0c
        private async void OnSkipByAdsClick()
        {
            if (!Manager.ModelView.AdsModelView.CheckAvailable(Manager.EntityContext, SkipAdUnit))
            {
                return;
            }

            if (await Manager.ModelView.AdsModelView.ShowAds(new RewardedAdsContext(Manager.EntityContext, SkipAdUnit)))
            {
                Manager.Player.RobodogModel.SkipCharge();
            }
        }

        // PORTED_RVA: 0x4e99db4
        private void OnChargeButtonClick()
        {
            RobodogModel robodogModel = Manager.Player.RobodogModel;
            LocationModel location = Manager.LocationsManager.Current;
            if (!robodogModel.IsActive)
            {
                robodogModel.SetActiveRobodog(true);
                if (location != null)
                {
                    robodogModel.TrySpawnActiveRobodog(location);
                }

                Manager.SoundManager.PlaySound(_chargeOffSound);
                Manager.AnalyticsManager.RobodogTakeWithYou();
                CloseDialog();
                return;
            }

            if (location == null)
            {
                robodogModel.SetActiveRobodog(false);
            }
            else
            {
                robodogModel.TryDespawnRobodog(location);
            }

            Manager.SoundManager.PlaySound(_chargeOnSound);
            UpdateChargeButton();
            UpdateEnergy();
        }

        // PORTED_RVA: 0x4e98b54
        private void UpdateChargeButton()
        {
            bool isActive = Manager.Player.RobodogModel.IsActive;
            string term = isActive ? _putOnChargeTerm : _takeOffChargeTerm;
            _container.SetChargeButtonText(LocalizationManager.GetTermTranslation(term));
            _container.SetDogPresent(!isActive);
        }

        // PORTED_RVA: 0x4e99ef8
        private void OnEnergyChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateEnergy();
        }

        // PORTED_RVA: 0x4e98c4c
        private void UpdateEnergy()
        {
            RobodogModel robodogModel = Manager.Player.RobodogModel;
            float amount = (float)_energyResource.GetAmount();
            float maxEnergy = (float)robodogModel.MaxEnergy;
            _container.SetEnergy(amount, maxEnergy);

            bool isCharging = !robodogModel.IsActive && amount < maxEnergy;
            _container.SetChargingActive(isCharging);
            _container.SetChargeAnimation(isCharging);
            UpdateSkipButtons(isCharging);

            string statusTerm;
            if (isCharging)
            {
                _container.SetChargeTime(TextHelper.ParseTimeFromSeconds(robodogModel.GetSecondsUntilFullCharge()));
                statusTerm = _statusChargingTerm;
            }
            else
            {
                statusTerm = robodogModel.IsActive ? _statusNoDogTerm : _statusChargedTerm;
            }

            _container.SetStatusText(LocalizationManager.GetTermTranslation(statusTerm));
        }

        // PORTED_RVA: 0x4e9a2b0
        private void UpdateSkipButtons(bool canSkip)
        {
            _container.SkipByCoinsButtonGo.SetSafeActive(canSkip);
            if (canSkip)
            {
                IArguments arguments = BuildSkipPriceArguments();
                int cost = (int)_skipPrice.GetAmount(Player, arguments);
                _container.SkipByCoinsAmountLabel.text = cost.ToString();
                arguments.Release();
            }

            _skipAdsButton.SetVisibility(canSkip);
            bool adsInteractable = canSkip && Manager.ModelView.AdsModelView.CheckAvailable(Manager.EntityContext, SkipAdUnit);
            _skipAdsButton.SetInteractable(adsInteractable);
        }

        // PORTED_RVA: 0x4e9a510
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4e98f2c
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            _skipAdsButton?.Deactivate();
            _skipAdsButton = null;
        }

        // PORTED_RVA: 0x4e9a518
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4e9a51c
        public RobodogChargeStationDialog()
        {
        }
    }
}
