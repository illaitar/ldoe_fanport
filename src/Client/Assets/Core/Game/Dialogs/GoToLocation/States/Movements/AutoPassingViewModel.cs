// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.AutoPassingViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Utils;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public class AutoPassingViewModel : IAutoPassingViewModel, IAutoPassingLocationsCurrencyProvider
    {
        private readonly Player _player;
        private readonly GlobalMapLocationDescription _locationDescription;
        private readonly IResource _attemptsCooldown;
        private readonly IResource _attemptsByAdsCooldown;
        private readonly ISyncPriceAction _autoPassSyncAction;
        private readonly ISyncPrice _refillEnergyPrice;
        private readonly IActionDescription _autoPassByAdsAction;
        private readonly ILocationsCurrencyBuilder _locationsCurrencyBuilder;

        // PORTED_RVA: 0x5013bac
        public bool IsEnergyResource { get; }

        // PORTED_RVA: 0x5013478
        private double AttemptsCooldown => Math.Max(0.0, _attemptsCooldown.GetAmount() - _player.TsNow.Now);

        // PORTED_RVA: 0x50135dc
        protected AutoPassingViewModel(Player player, string locationId)
        {
            _player = player;
            _locationDescription = _player.GlobalMapMovement.GlobalMapDescription.Locations[locationId];
            _autoPassSyncAction = _player.References.SyncActions[_locationDescription.AutoPassSyncAction];
            _refillEnergyPrice = _player.References.SyncPrices["refill_energy"];
            if (_player.References.Actions.TryGetValue(_locationDescription.AutoPassByAdsAction, out IActionDescription autoPassByAdsAction))
            {
                _autoPassByAdsAction = autoPassByAdsAction;
            }
            _locationsCurrencyBuilder = new ResourceLocationsCurrencyBuilder(_player);
            IsEnergyResource = _autoPassSyncAction.SyncPrice.ResourceId == "energy";
            if (!CheckRequirement())
            {
                return;
            }
            GlobalMapViewDescription mapView = _player.References.GlobalMapsView[_player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[_locationDescription.Id];
            if (!string.IsNullOrEmpty(locationView.AutoCooldownTsResourceId))
            {
                _attemptsCooldown = _player.Resources[locationView.AutoCooldownTsResourceId];
            }
            if (!string.IsNullOrEmpty(_locationDescription.AttemptsByAdsResourceId))
            {
                _attemptsByAdsCooldown = _player.Resources[_locationDescription.AttemptsByAdsResourceId];
            }
        }

        // PORTED_RVA: 0x5013c5c
        public int GetPrice()
        {
            return (int)_autoPassSyncAction.SyncPrice.GetAmount(_player);
        }

        // PORTED_RVA: 0x5013da0
        public ValueTuple<bool, string> GetAttemptsCooldownTime()
        {
            if (AttemptsCooldown <= 3600.0)
            {
                return new ValueTuple<bool, string>(AttemptsCooldown > 0.0, TextHelper.ParsTimeDigits((int)AttemptsCooldown));
            }
            return new ValueTuple<bool, string>(true, TextHelper.ParsTime(AttemptsCooldown));
        }

        // PORTED_RVA: 0x5013eb0
        public TimeSpan GetAutoPassByAdsCooldownRemainingTime()
        {
            ExpiringResource resource = _player.Resources.Get<ExpiringResource>(_locationDescription.AttemptsByAdsResourceId);
            long begin = resource.Begin;
            long period = resource.Period;
            long now = (long)_player.TsNow.Now;
            long elapsed = Math.Max(now - begin, 0L);
            long cycleCount = period != 0 ? elapsed / period : 0L;
            return TimeSpan.FromSeconds((double)(begin - now + period + period * cycleCount));
        }

        // PORTED_RVA: 0x5013fa0
        public bool CheckPrice()
        {
            return _autoPassSyncAction.CheckPrice(_player) && _autoPassSyncAction.CheckClientPrice(_player);
        }

        // PORTED_RVA: 0x501411c
        public bool CheckRefillPrice()
        {
            return _refillEnergyPrice.Check(_player);
        }

        // PORTED_RVA: 0x5013bac
        public bool CheckRequirement()
        {
            return _autoPassSyncAction.CheckRequirement(_player);
        }

        // PORTED_RVA: 0x50141cc
        public bool Check()
        {
            return CheckRequirement() && _autoPassSyncAction.CheckClientPrice(_player);
        }

        // PORTED_RVA: 0x50141f4
        public bool CheckAutoPassByAdsPossibleOnLocation()
        {
            return CheckRequirement() && CheckAttempts(_locationDescription.Id);
        }

        // PORTED_RVA: 0x50141f4
        private bool CheckAttempts(string _)
        {
            return CheckAttempts();
        }

        // PORTED_RVA: 0x501422c
        public bool CheckAdsAvailable()
        {
            return _autoPassByAdsAction != null && _autoPassByAdsAction.Check(_player);
        }

        // PORTED_RVA: 0x50142e8
        public bool CheckAdsRequirement()
        {
            return _autoPassByAdsAction != null && _autoPassByAdsAction.Requirement.Check(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x5014430
        public bool CheckAutoPassByAdsHasAttempts()
        {
            return _attemptsByAdsCooldown.GetAmount() < _locationDescription.AutopassingByAdsDailyLimit;
        }

        // PORTED_RVA: 0x501406c
        public bool CheckAttempts()
        {
            return _autoPassSyncAction.CheckClientPrice(_player);
        }

        // PORTED_RVA: 0x50144f0
        public void UpdateAuto()
        {
            string actionId = _locationDescription.UpdateAutoActionId;
            if (!string.IsNullOrEmpty(actionId))
            {
                IActionDescription action = _player.References.Actions[actionId];
                if (action.Check(_player))
                {
                    action.Make(_player);
                }
            }
        }

        // PORTED_RVA: 0x5014678
        public void BuyEnergyDialogShow(Action<bool> action)
        {
            ResetEnergyDialog dialog = _player.Context.ModelView.DialogsModel.OverlayDialogs.Get<ResetEnergyDialog>("buy_energy");
            dialog.AddOnConfirm(action);
            string priceStr = _refillEnergyPrice.GetAmount(_player).ToString(System.Globalization.CultureInfo.InvariantCulture);
            dialog.SetText("ui_buy_energy_dialog_question", priceStr);
            dialog.Show();
        }

        // PORTED_RVA: 0x5014828
        public async IAwaiter<bool> MakeAutoPassAction(string experienceResourceId, string questResourceId)
        {
            if (!await CheckCurrencyLimit(_locationDescription.Id))
            {
                return false;
            }
            if (!_player.ServerCommandModel.IsEmpty)
            {
                return false;
            }
            var result = await _player.ServerCommandModel.AddAction(
                new AutoPassLocationClientCommand(
                    _autoPassSyncAction.GetCurrency(),
                    "auto_pass",
                    _player,
                    _autoPassSyncAction,
                    _locationDescription.Id,
                    experienceResourceId,
                    questResourceId,
                    this));
            return result.Item1.IsRight;
        }

        // PORTED_RVA: 0x5014924
        public async IAwaiter<bool> MakeAutoPassByAdsAction(string experienceResourceId, string questResourceId)
        {
            if (!CheckAutoPassByAdsPossibleOnLocation() || !CheckAdsAvailable())
            {
                return false;
            }
            if (!await CheckCurrencyLimit(_locationDescription.Id))
            {
                return false;
            }
            double startExp = CalculateResourceAmount(experienceResourceId, _player);
            double startQuest = CalculateResourceAmount(questResourceId, _player);
            BuildLocationsCurrency(_locationDescription.Id);
            Arguments args = new Arguments();
            args.AddString("sublabel", _locationDescription.Id);
            var rewardResult = await _autoPassByAdsAction.MakeAsync(_player, args);
            OnAutoPassByAdsCompleted(rewardResult.Item1);
            if (!rewardResult.Item1)
            {
                return false;
            }
            double endExp = CalculateResourceAmount(experienceResourceId, _player);
            double endQuest = CalculateResourceAmount(questResourceId, _player);
            _player.GlobalMapMovement.LocationAutopassingModel.SetAutoPass(
                _locationDescription.Id,
                endExp - startExp,
                endQuest - startQuest,
                GetDiffLocationsCurrency());
            return true;
        }

        // PORTED_RVA: 0x5014a20
        public virtual void OnAutoPassCompleted(bool success)
        {
        }

        // PORTED_RVA: 0x5014a24
        protected virtual void OnAutoPassByAdsCompleted(bool success)
        {
        }

        // PORTED_RVA: 0x5014a28
        public virtual IAwaiter<bool> CheckCurrencyLimit(string locationId)
        {
            return _locationsCurrencyBuilder.CheckCurrencyLimitAsync(locationId);
        }

        // PORTED_RVA: 0x5014ad0
        public virtual void BuildLocationsCurrency(string locationId)
        {
            _locationsCurrencyBuilder.Build(locationId);
        }

        // PORTED_RVA: 0x5014b7c
        public virtual Dictionary<string, double> GetDiffLocationsCurrency()
        {
            return _locationsCurrencyBuilder.GetDiff();
        }

        // PORTED_RVA: 0x5014c20
        public virtual bool TryGetIconByCurrency(string currencyId, out string icon)
        {
            return _locationsCurrencyBuilder.TryGetCurrencyIcon(currencyId, out icon);
        }

        // PORTED_RVA: 0x5014cdc
        private static double CalculateResourceAmount(string resourceId, Player player)
        {
            if (string.IsNullOrEmpty(resourceId))
            {
                return 0.0;
            }
            return player.Resources[resourceId].GetAmount();
        }
    }
}
