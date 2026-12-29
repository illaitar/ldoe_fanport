// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.AvailableGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public sealed class AvailableGoToState : GoToLocationViewStateBase<LocationRequirementDescription>
    {
        // PORTED_RVA: 0x500cd68
        public AvailableGoToState(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            LocationRequirementDescription requirementsDescription)
            : base(manager, container, locationDescription, requirementsDescription)
        {
        }

        // PORTED_RVA: 0x500cde0
        protected override void OnActivate()
        {
            LocationAvailabilityState state;
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                state = ow.PendingGoToCell.Value == ow.Session.ActiveCell
                    ? LocationAvailabilityState.GoIn
                    : LocationAvailabilityState.Available;
            }
            else
            {
                state = _locationDescription.Id == _manager.Player.GlobalMapMovement.GlobalMapLocationDescription.Id
                    ? LocationAvailabilityState.GoIn
                    : LocationAvailabilityState.Available;
            }
            _container.SetLocationAvailability(state, _mapLocationViewDescription.CustomDescriptionText);
            foreach (MovementControllerBase controller in _container.MovementControllers)
            {
                controller.MovementStarted += OnMovementStarted;
                controller.Init(_manager, _locationDescription);
            }
            UpdateRefreshButton(IsRefreshButtonAvailable());
            _container.SetMovementButtonsLayout(
                _container.MovementsContainer.RideMovementController.IsMovementActive,
                _container.MovementsContainer.WalkMovementController.IsMovementActive,
                _container.MovementsContainer.RunMovementController.IsMovementActive);
            _container.RefreshButton.onClick.AddListener(OnRefreshButtonClick);
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x500d420
        private void UpdateRefreshButton(bool active)
        {
            ValueTuple<int, int, int> data = GetRefreshButtonAmountData();
            _container.UpdateRefreshButton(active, data.Item1, data.Item2, data.Item3);
        }

        // PORTED_RVA: 0x500d45c
        private ValueTuple<int, int, int> GetRefreshButtonAmountData()
        {
            if (string.IsNullOrEmpty(_locationDescription.RefreshSyncAction))
            {
                return new ValueTuple<int, int, int>(0, 0, 0);
            }
            ISyncPriceAction syncPriceAction = _manager.References.SyncActions[_locationDescription.RefreshSyncAction];
            int amount = (int)syncPriceAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            if (string.IsNullOrEmpty(_locationDescription.RefreshAttemptsResource))
            {
                return new ValueTuple<int, int, int>(amount, 0, 0);
            }
            RecoveryResource attemptsResource = _manager.Player.Resources.Get<RecoveryResource>(_locationDescription.RefreshAttemptsResource);
            int current = (int)attemptsResource.GetAmount();
            int maximum = (int)attemptsResource.Maximum;
            return new ValueTuple<int, int, int>(amount, current, maximum);
        }

        // PORTED_RVA: 0x500d2b0
        private bool IsRefreshButtonAvailable()
        {
            if (string.IsNullOrEmpty(_locationDescription.RefreshSyncAction))
            {
                return false;
            }
            ISyncPriceAction syncPriceAction = _manager.References.SyncActions[_locationDescription.RefreshSyncAction];
            if (!syncPriceAction.CheckRequirement(_manager.Player, _manager.EntityContext.Arguments))
            {
                return false;
            }
            return NeedRefreshAvailableByCooldownTimer(_locationDescription);
        }

        // PORTED_RVA: 0x500d7cc
        private bool NeedRefreshAvailableByCooldownTimer(GlobalMapLocationDescription locationDescription)
        {
            GlobalMapViewDescription globalMapView = _manager.References.GlobalMapsView[_manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            if (!globalMapView.Locations.TryGetValue(locationDescription.Id, out GlobalMapLocationViewDescription locationView))
            {
                return false;
            }
            string cooldownResourceId = locationView.CooldownTimerResource;
            if (string.IsNullOrEmpty(cooldownResourceId))
            {
                return false;
            }
            IResource resource = _manager.Player.Resources.Get<IResource>(cooldownResourceId);
            return _manager.TsNow.Now < resource.GetAmount();
        }

        // PORTED_RVA: 0x500dae4
        private void OnRefreshButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!IsRefreshButtonAvailable())
            {
                return;
            }
            ISyncPriceAction syncPriceAction = _manager.References.SyncActions[_locationDescription.RefreshSyncAction];
            if (!syncPriceAction.CheckPrice(_manager.Player, _manager.EntityContext.Arguments))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object>
                    {
                        { "pack_id", _manager.References.ContentViews["auto_tokens_shop_pack"].Name },
                    });
                return;
            }
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup("refresh_location_confirm_dialog");
            dialog.AddOnConfirm(OnConfirmRefresh);
            dialog.Show();
        }

        // PORTED_RVA: 0x500de6c
        private void OnConfirmRefresh(bool result)
        {
            if (_inited && result)
            {
                RefreshLocation();
            }
        }

        // PORTED_RVA: 0x500de80
        private async void RefreshLocation()
        {
            Player player = _manager.Player;
            if (!player.ServerCommandModel.IsEmpty)
            {
                return;
            }
            UpdateRefreshButton(false);
            ISyncPriceAction syncPriceAction = _manager.References.SyncActions[_locationDescription.RefreshSyncAction];
            RefreshLocationClientCommand command = new RefreshLocationClientCommand(player, syncPriceAction, _locationDescription.Id);
            var result = await player.ServerCommandModel.AddAction(command);
            UpdateRefreshButton(IsRefreshButtonAvailable());
            if (result.Item1.IsLeft)
            {
                ShowMessageNotifyDialog notifyDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
                notifyDialog.Setup("refresh_location_server_error");
                notifyDialog.Show();
            }
            else
            {
                player.GlobalMapMovement.CallAutoPassingComplete();
                _container.RefreshAnimation.StopAndReset();
                _container.RefreshAnimation.Play(false);
            }
        }

        // PORTED_RVA: 0x500df24
        private void OnMovementStarted()
        {
            CallClosed();
        }

        // PORTED_RVA: 0x500df6c
        private void OnSecondRateTick()
        {
            bool available = IsRefreshButtonAvailable();
            if (available != _container.IsRefreshButtonAvailable)
            {
                UpdateRefreshButton(available);
            }
        }

        // PORTED_RVA: 0x500dfc8
        protected override void OnDeactivate()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _container.RefreshButton.onClick.RemoveListener(OnRefreshButtonClick);
            _container.RefreshAnimation.StopAndReset();
            foreach (MovementControllerBase controller in _container.MovementControllers)
            {
                controller.MovementStarted -= OnMovementStarted;
                controller.Dispose();
            }
        }
    }
}
