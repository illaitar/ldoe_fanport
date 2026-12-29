// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.SpeedUpButton.SpeedUpButtonController
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Resource.Renewable;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.SpeedUpButton
{
    public sealed class SpeedUpButtonController : ControllerBase
    {
        public SpeedUpButtonContainer Container;

        private GameManager _manager;

        private GlobalMapController _sceneController;

        private GlobalMapMovement _mapMovement;

        private bool _isActive;

        private Player _player;

        private RenewableResource _energy;

        private ISyncPrice _refillPrice;

        private IServerCommandModel _commandModel;

        private RunMovementExecutor _runMovementExecutor;

        // PORTED_RVA: 0x4852ca8
        public void Init(GameManager manager, GlobalMapController sceneController, Canvas canvas, Camera targetCamera)
        {
            _manager = manager;
            _sceneController = sceneController;
            _refillPrice = _manager.References.SyncPrices["refill_energy"];
            _commandModel = _manager.Player.ServerCommandModel;
            _energy = _manager.Player.Context.SyncModels.UserModel.Resources.Get<RenewableResource>("energy");
            _player = _manager.Player;
            _mapMovement = _player.GlobalMapMovement;
            _mapMovement.MoveStarted += MapMovementOnMoveStarted;
            _mapMovement.ChangeSpeed += MapMovementOnChangeSpeed;
            _mapMovement.Arrived += MapMovementOnArrived;
            Container.ActionButton.onClick.AddListener(OnClickBuy);
            Container.FollowPoint.Init(canvas, targetCamera);
            SetEnable(_mapMovement.IsMoving && !_mapMovement.IsBoosted);
            if (!_mapMovement.IsBoosted)
            {
                UpdateButtonPosition();
            }
            _runMovementExecutor = new RunMovementExecutor(_manager);
        }

        // PORTED_RVA: 0x485339c
        private void OnClickBuy()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.IsMapTravelActive)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.TryBoostActiveMapTravel();
                return;
            }
            if (!_commandModel.IsEmpty)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_manager.ModelView.DialogsModel.OverlayDialogs.IsShow("buy_energy"))
            {
                return;
            }
            if (_mapMovement.IsFreeRun(_mapMovement.GlobalMapLocationDescription))
            {
                _mapMovement.BoostMovement();
            }
            else if (_mapMovement.CheckBoostMovement())
            {
                Run();
            }
            else
            {
                ConfirmResetDialog confirmResetDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmResetDialog>("buy_energy");
                int num = (int)_refillPrice.GetAmount(_player);
                confirmResetDialog.AddOnConfirm(OnBuyDialogClose);
                confirmResetDialog.SetText("ui_buy_energy_dialog_question", num.ToString());
                confirmResetDialog.SetResource(_refillPrice.ResourceId, true);
                confirmResetDialog.Show();
            }
        }

        // PORTED_RVA: 0x4853868
        private void OnBuyDialogClose(bool result)
        {
            if (result)
            {
                int boostPrice = _mapMovement.IsFreeRun(_mapMovement.GlobalMapLocationDescription)
                    ? _mapMovement.GetBoostPrice(_mapMovement.GlobalMapLocationDescription)
                    : _mapMovement.BoostEnergyPrice;
                SpeedUpCommand runCommand = new SpeedUpCommand(_player, boostPrice, _mapMovement.GlobalMapLocationDescription.Id);
                _runMovementExecutor.TryExecuteThroughEnergyRefill(runCommand);
            }
        }

        // PORTED_RVA: 0x4853728
        private void Run()
        {
            int boostEnergyPrice = _mapMovement.BoostEnergyPrice;
            _manager.AnalyticsManager.HeroSpeedUp(_mapMovement.GlobalMapLocationDescription.Id, boostEnergyPrice);
            _commandModel.AddAction(new SpeedUpCommand(_player, boostEnergyPrice, _mapMovement.GlobalMapLocationDescription.Id));
        }

        // PORTED_RVA: 0x4853958
        private void MapMovementOnArrived(GlobalMapMovement globalMapMovement)
        {
            SetEnable(false);
        }

        // PORTED_RVA: 0x48531d8
        private void SetEnable(bool isEnable)
        {
            _isActive = isEnable;
            Container.CacheGameObject.SetActive(isEnable);
            if (_isActive)
            {
                Container.FollowPoint.Follow(_manager.Player.GlobalMapMovement.MapPoints.GetV3Position(_manager.References, _mapMovement.GlobalMapPointId));
            }
            else
            {
                Container.FollowPoint.Stop();
            }
            UpdatePrice();
        }

        // PORTED_RVA: 0x4853ac4
        private void MapMovementOnChangeSpeed(GlobalMapMovement globalMapMovement, int energyPrice, double timeToEnd)
        {
            SetEnable(_mapMovement.IsMoving && !_mapMovement.IsBoosted);
        }

        // PORTED_RVA: 0x4853960
        private void UpdatePrice()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                var tr = ow.ActiveMapTravel;
                bool showBoost = tr != null && tr.Mode == global::Client.Core.OpenWorld.OpenWorldTravelMode.Walk && tr.RemainingRealSec > 0.25f;
                if (Container.CacheGameObject != null && Container.CacheGameObject.activeSelf != showBoost)
                {
                    Container.CacheGameObject.SetActive(showBoost);
                }
                if (showBoost)
                {
                    int cost = tr.GetRemainingBoostEnergyCost();
                    Container.Text.text = cost.ToString();
                    if (ow.ActiveGlobalMapAdapter != null)
                    {
                        UnityEngine.Vector3 destWorld = ow.ActiveGlobalMapAdapter.CellToWorldOnTerrain(tr.Target, 0.2f) + new UnityEngine.Vector3(0f, 0f, -2.0f);
                        Container.FollowPoint.Follow(destWorld);
                    }
                }
                return;
            }
            if (_isActive)
            {
                int num = _mapMovement.IsFreeRun(_mapMovement.GlobalMapLocationDescription)
                    ? _mapMovement.GetBoostPrice(_mapMovement.GlobalMapLocationDescription)
                    : _mapMovement.BoostEnergyPrice;
                Container.Text.text = num.ToString();
                Container.CacheGameObject.SetSafeActive(num <= _energy.Description.Maximum);
            }
        }

        // PORTED_RVA: 0x4853afc
        private void Update()
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x4853b00
        private void MapMovementOnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            SetEnable(!globalMapMovement.IsBoosted);
            if (!globalMapMovement.IsBoosted)
            {
                UpdateButtonPosition();
            }
        }

        // PORTED_RVA: 0x48532a4
        private void UpdateButtonPosition()
        {
            GlobalMapPointsModel mapPoints = _manager.Player.GlobalMapMovement.MapPoints;
            string id = _mapMovement.GlobalMapLocationDescription.Id;
            Vector3 position = _sceneController.Container.LocationPoints.IsContains(id)
                ? _sceneController.Container.LocationPoints.Get(id).DefaultButtonsPosition
                : (mapPoints.GetV3Position(_manager.References, _mapMovement.GlobalMapPointId) + new Vector3(0f, 0f, -1.75f));
            Container.FollowPoint.Follow(position);
        }

        // PORTED_RVA: 0x4853c54
        public override void Dispose()
        {
            _mapMovement.MoveStarted -= MapMovementOnMoveStarted;
            _mapMovement.ChangeSpeed -= MapMovementOnChangeSpeed;
            _mapMovement.Arrived -= MapMovementOnArrived;
            Container.ActionButton.onClick.RemoveListener(OnClickBuy);
        }

        // PORTED_RVA: 0x4853e08
        public SpeedUpButtonController()
        {
        }
    }
}
