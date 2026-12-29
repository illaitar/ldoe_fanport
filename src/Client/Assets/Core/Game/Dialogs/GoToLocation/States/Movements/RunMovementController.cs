// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.RunMovementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using TMPro;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class RunMovementController : MovementControllerBase
    {
        [SerializeField]
        private GameObject _priceRoot;

        [SerializeField]
        private CustomText _priceLabel;

        private ISyncPrice _refillPrice;
        private IServerCommandModel _commandModel;
        private RunMovementExecutor _runMovementExecutor;

        // PORTED_RVA: 0x501930c
        protected override void OnInit()
        {
            int timeSec = (int)(Distance / Movement.GlobalMapDescription.MaxSpeed);
            int boostPrice = Movement.GetBoostPrice(LocationDescription);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                var plan = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan;
                boostPrice = plan.RunEnergyCost;
                timeSec = Mathf.CeilToInt(Mathf.Clamp((float)plan.WeightedDistance * 0.50f, 1.2f, 2.6f));
            }
            _timeLabel.text = timeSec > 0 ? TextHelper.ParsTime(timeSec) : string.Empty;
            _priceRoot.SetActive(boostPrice != 0);
            _priceLabel.text = boostPrice.ToString();
            _refillPrice = Manager.References.SyncPrices["refill_energy"];
            _commandModel = Manager.Player.ServerCommandModel;
            _runMovementExecutor = new RunMovementExecutor(Manager);
            SetMovementActive(IsMovementAvailable());
            UpdateButton();
            Attach();
        }

        // PORTED_RVA: 0x5019888
        protected override void OnSecondsRateTick()
        {
            UpdateMoveButtonInteractable(true);
        }

        // PORTED_RVA: 0x5019890
        protected override async void OnMoveClick()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToCell.HasValue)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                var target = ow.PendingGoToCell.Value;
                if (ow.StartMapTravel(target, global::Client.Core.OpenWorld.OpenWorldTravelMode.Run, out _))
                {
                    CallMovementStarted();
                }
                return;
            }
            if (Manager.ModelView.DialogsModel.OverlayDialogs.IsShow("buy_energy") ||
                _commandModel.ContainsCommand(command => command is DecreaseEnergyByRunCommand))
            {
                return;
            }
            if (!await IsMovementAllowedAsync())
            {
                return;
            }
            if (!Movement.CheckStartBoostPrice(LocationDescription))
            {
                int refillAmount = (int)_refillPrice.GetAmount(Manager.Player);
                ConfirmResetDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmResetDialog>("buy_energy");
                dialog.AddOnConfirm(OnBuyDialogClose);
                dialog.SetResource(_refillPrice.ResourceId, true);
                dialog.SetText("ui_buy_energy_dialog_question", refillAmount.ToString());
                dialog.Show();
            }
            else
            {
                Run();
            }
            CallMovementStarted();
        }

        // PORTED_RVA: 0x5019938
        protected override bool IsMovementAvailable()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan != null)
            {
                return global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.PendingGoToPlan.Reachable;
            }
            return LocationDescription.RunRequirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x50199fc
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x5019a00
        private void OnActionClear()
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x5019614
        private void UpdateButton()
        {
            bool canInteract = _commandModel.IsEmpty && !Movement.IsLocked;
            UpdateMoveButtonInteractable(canInteract);
        }

        // PORTED_RVA: 0x50196e4
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x5019a04
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x5019bac
        private void OnBuyDialogClose(bool result)
        {
            if (!result || !IsMovementAvailable())
            {
                return;
            }
            int boostPrice = Movement.GetBoostPrice(LocationDescription);
            DecreaseEnergyByRunCommand runCommand = new DecreaseEnergyByRunCommand(Manager.Player, boostPrice, LocationDescription.Id);
            _runMovementExecutor.TryExecuteThroughEnergyRefill(runCommand);
        }

        // PORTED_RVA: 0x501a090
        private async void Run()
        {
            int boostPrice = Movement.GetBoostPrice(LocationDescription);
            DecreaseEnergyByRunCommand runCommand = new DecreaseEnergyByRunCommand(Manager.Player, boostPrice, LocationDescription.Id);
            if (boostPrice == 0)
            {
                runCommand.Run();
                SendAnalytics(LocationDescription.Id, boostPrice);
                return;
            }
            var result = await _commandModel.AddAction(runCommand);
            if (result.Item1.IsRight)
            {
                SendAnalytics(LocationDescription.Id, boostPrice);
            }
        }

        // PORTED_RVA: 0x501a134
        private void SendAnalytics(string locationId, int price)
        {
            Manager.Player.Context.AnalyticsManager.HeroChangeLocation(locationId, price, "run");
        }

        // PORTED_RVA: 0x501a1bc
        public override void Dispose()
        {
            Detach();
            base.Dispose();
        }

        // PORTED_RVA: 0x501a1d4
        public RunMovementController()
        {
        }
    }
}
