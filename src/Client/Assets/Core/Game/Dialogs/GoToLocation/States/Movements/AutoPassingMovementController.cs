// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.AutoPassingMovementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Resources;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class AutoPassingMovementController : MovementControllerBase
    {
        [SerializeField]
        private GameObject _priceGo;

        [SerializeField]
        private CustomText _priceAmount;

        [SerializeField]
        private CustomText _payButtonLabel;

        [SerializeField]
        private GameObject _resourceIconGo;

        private IAutoPassingViewModel _modelView;
        private IServerCommandModel _commandModel;
        private bool _showTimer;
        private bool _canAuto;

        // PORTED_RVA: 0x5011370
        protected override void OnInit()
        {
            _commandModel = Manager.Player.ServerCommandModel;
            GlobalMapViewDescription mapView = Manager.References.GlobalMapsView[Manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[LocationDescription.Id];
            _priceGo.SetSafeActive(false);
            UpdateMoveButtonInteractable(false);
            _canAuto = locationView.CanAuto.Check(Manager.Player, Manager.EntityContext.Arguments);
            SetMovementActive(_canAuto);
            if (!_canAuto)
            {
                return;
            }
            _payButtonLabel.text = LocalizationManager.GetTermTranslation("ui_auto_button");
            _modelView = new RegionalEncountersAutoPassingViewModel(Manager.Player, LocationDescription.Id);
            _modelView.UpdateAuto();
            UpdateMoveButtonInteractable(true);
            if (!_modelView.CheckRequirement())
            {
                _timeLabel.enabled = true;
                _timeLabel.text = LocalizationManager.GetTermTranslation(locationView.AutoRequirementDescription);
            }
            else
            {
                _resourceIconGo.SetSafeActive(!_modelView.IsEnergyResource);
                _priceAmount.text = _modelView.GetPrice().ToString();
                UpdatePayButton();
            }
            Attach();
        }

        // PORTED_RVA: 0x5011f50
        private void Attach()
        {
            Movement.EventEnded += OnEventEnded;
        }

        // PORTED_RVA: 0x5011fe0
        private void OnEventEnded(IGlobalMapEvent @event, GlobalMapLocationDescription mapLocation)
        {
            if (mapLocation == LocationDescription)
            {
                UpdateMoveButtonInteractable(true);
            }
        }

        // PORTED_RVA: 0x5012024
        private void Detach()
        {
            Movement.EventEnded -= OnEventEnded;
        }

        // PORTED_RVA: 0x50120b4
        private async IAwaiter<Unit> Award()
        {
            string questResourceId = Manager.Player.SingleChallenges.Challenge.Quest?.ResourceId ?? string.Empty;
            StartAutopassing();
            bool success = await _modelView.MakeAutoPassAction("experience", questResourceId);
            CompleteAutopassing(success);
            return Unit.unit;
        }

        // PORTED_RVA: 0x501217c
        private void StartAutopassing()
        {
            Manager.Player.GlobalMapMovement.SetLock(true);
        }

        // PORTED_RVA: 0x50121b0
        private void CompleteAutopassing(bool success)
        {
            Manager.Player.GlobalMapMovement.SetLock(false);
            if (success)
            {
                Manager.Player.GlobalMapMovement.CallAutoPassingComplete();
            }
        }

        // PORTED_RVA: 0x5012228
        private void OnBuyDialogClose(bool result)
        {
            if (!result)
            {
                return;
            }
            if (_modelView.CheckRefillPrice())
            {
                Manager.SoundManager.PlaySound("sounds_other_coin");
                _commandModel.AddAction(new FillEnergyByCoinsCommand(Manager.Player));
                return;
            }
            CallMovementStarted();
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                "shop",
                new Dictionary<string, object>
                {
                    { "category", "money" },
                });
        }

        // PORTED_RVA: 0x50119a4
        private void UpdatePayButton()
        {
            _priceGo.SetSafeActive(IsMovementAvailable());
            _showTimer = _modelView.CheckRequirement() && !_modelView.CheckAttempts();
            _payButtonLabel.text = _showTimer
                ? _modelView.GetAttemptsCooldownTime().Item2
                : LocalizationManager.GetTermTranslation("ui_auto_button");
            GlobalMapViewDescription mapView = Manager.References.GlobalMapsView[Manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            GlobalMapLocationViewDescription locationView = mapView.Locations[LocationDescription.Id];
            if (!_modelView.IsEnergyResource && !string.IsNullOrEmpty(locationView.ResourceAutoId))
            {
                LimitedResource resource = Manager.Player.Resources.Get<LimitedResource>(locationView.ResourceAutoId);
                string attemptsTerm = LocalizationManager.GetTermTranslation("ui_auto_attempts");
                _timeLabel.text = string.Format("{0} {1}/{2}", attemptsTerm, resource.GetAmount(), resource.Maximum);
                _timeLabel.enabled = true;
                return;
            }
            _timeLabel.enabled = false;
        }

        // PORTED_RVA: 0x50124cc
        protected override bool IsMovementAvailable()
        {
            if (!_canAuto || !_modelView.Check())
            {
                return false;
            }
            if (!Movement.Events.TryGetValue(LocationDescription.Id, out var @event))
            {
                return true;
            }
            return @event.IsVisible;
        }

        // PORTED_RVA: 0x5012594
        protected override void OnSecondsRateTick()
        {
            UpdateMoveButtonInteractable(true);
            if (!_showTimer || !_canAuto)
            {
                return;
            }
            ValueTuple<bool, string> cooldown = _modelView.GetAttemptsCooldownTime();
            if (!cooldown.Item1)
            {
                _modelView.UpdateAuto();
                UpdatePayButton();
            }
            else
            {
                _payButtonLabel.text = cooldown.Item2;
            }
        }

        // PORTED_RVA: 0x50126e8
        protected override async void OnMoveClick()
        {
            if (!_modelView.Check())
            {
                return;
            }
            if (!_modelView.CheckPrice())
            {
                if (_modelView.IsEnergyResource)
                {
                    _modelView.BuyEnergyDialogShow(OnBuyDialogClose);
                }
                else
                {
                    CallMovementStarted();
                    string packId = Manager.References.ContentViews["auto_tokens_shop_pack"].Name;
                    Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                        "shop",
                        new Dictionary<string, object>
                        {
                            { "pack_id", packId },
                        });
                }
                return;
            }
            await Award();
            CallMovementStarted();
        }

        // PORTED_RVA: 0x5012790
        public override void Dispose()
        {
            Detach();
            if (Movement.IsLocked)
            {
                Movement.SetLock(false);
            }
            _modelView = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x5012858
        public AutoPassingMovementController()
        {
        }
    }
}
