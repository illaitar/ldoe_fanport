// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.ChargeDroneAnimationsController
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class ChargeDroneAnimationsController : ControllerBase
    {
        [SerializeField]
        private ChargeDroneAnimationContainer _container;
        private GameManager _manager;
        private DroneChargerDialogDescription _description;
        private IInventories _targetInventories;
        private IInventoryCell _targetCell;
        private PlayerDroneModel _droneModel;

        // PORTED_RVA: 0x50ec608
        public void Init(GameManager manager, DroneChargerDialogDescription description)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _description = description;
            _targetInventories = _manager.Player.PlayerInventories.Get(_description.InventoryForDrone);
            _targetCell = _targetInventories.InventoryParts[0].Cells[0];
            _droneModel = _manager.Player.Drone;
            InitCircleAnimation();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50ecb54
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondTick;
            _targetInventories.InventoryChanged += OnInventoryChanged;
            _droneModel.DroneSkipCharge += OnDroneSkipCharge;
        }

        // PORTED_RVA: 0x50ecd04
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondTick;
            _targetInventories.InventoryChanged -= OnInventoryChanged;
            _droneModel.DroneSkipCharge -= OnDroneSkipCharge;
        }

        // PORTED_RVA: 0x50eceb4
        private void OnSecondTick()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50eceb8
        private void OnInventoryChanged(IInventories inventories)
        {
            InitCircleAnimation();
        }

        // PORTED_RVA: 0x50ec85c
        private void InitCircleAnimation()
        {
            if (!_targetCell.IsEmpty() && _targetCell.Stack is IDurabilityInventoryStack stack)
            {
                int maxDurability = stack.GetMaximumDurability();
                _container.ChargeDroneSegmentAnimationController.SetSegmentsCount(maxDurability);
                _container.ChargeDroneSegmentBackgroundController.SetSegmentsCount(maxDurability);
                _container.ChargeDroneSegmentAnimationController.gameObject.SetActive(true);
                UpdateView();
                return;
            }
            int droneMaxDurability = _droneModel.GetPlayerDroneStack().GetMaximumDurability();
            _container.ChargeDroneSegmentAnimationController.SetSegmentsCount(droneMaxDurability);
            _container.ChargeDroneSegmentAnimationController.gameObject.SetActive(false);
            _container.ChargeDroneSegmentBackgroundController.SetSegmentsCount(droneMaxDurability);
            for (int i = 0; i < droneMaxDurability; i++)
            {
                _container.ChargeDroneSegmentAnimationController.SetSegmentState(i, 0);
            }
        }

        // PORTED_RVA: 0x50ecebc
        private void OnDroneSkipCharge()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50ecb2c
        private void UpdateView()
        {
            UpdateTipText();
            UpdateTimer();
            UpdateChargeAnimation();
            UpdateProgressBar();
        }

        // PORTED_RVA: 0x50ecec0
        private void UpdateTipText()
        {
            if (!_targetCell.IsEmpty() && _targetCell.Stack is IDurabilityInventoryStack stack)
            {
                if (_description.IsCharged(_droneModel, stack))
                {
                    _container.Tip.text = LocalizationManager.GetTranslation(_description.FullChargeDroneTipTerm);
                }
                else
                {
                    _container.Tip.text = string.Format(
                        LocalizationManager.GetTermTranslation(_description.ChargeDroneTipTerm),
                        _description.CalcCurrentDurability(_droneModel, stack),
                        stack.GetMaximumDurability());
                }
                return;
            }
            _container.Tip.text = LocalizationManager.GetTranslation(_description.WithoutDroneTipTerm);
        }

        // PORTED_RVA: 0x50ed204
        private void UpdateTimer()
        {
            if (_targetCell.Stack is IDurabilityInventoryStack stack && !_description.IsCharged(_droneModel, stack))
            {
                double currentTime = _description.CalcCurrentSegmentChargeTime(_droneModel, stack);
                double duration = _droneModel.GetOneSegmentChargeDuration();
                _container.TimerGO.SetSafeActive(true);
                _container.TimerText.text = TextHelper.ParsTime(duration - currentTime);
                return;
            }
            _container.TimerGO.SetSafeActive(false);
        }

        // PORTED_RVA: 0x50ed63c
        private void UpdateProgressBar()
        {
            if (_targetCell.IsEmpty() || !(_targetCell.Stack is IDurabilityInventoryStack stack))
            {
                return;
            }
            Arguments arguments = new Arguments(_manager.EntityContext.Arguments);
            int maxDurability = stack.GetMaximumDurability();
            int currentDurability = _description.CalcCurrentDurability(_droneModel, stack);
            for (int i = 0; i < maxDurability; i++)
            {
                arguments.Set("progress", _description.CalcCurrentSegmentChargeProgress(_droneModel, stack));
                int state;
                if (i > currentDurability)
                {
                    state = (int)_description.UnchargedSegmentColorStateAmount.Generate(_manager.Player, arguments);
                }
                else if (i == currentDurability)
                {
                    state = (int)_description.ChargingSegmentColorStateAmount.Generate(_manager.Player, arguments);
                }
                else
                {
                    state = (int)_description.ChargedSegmentColorStateAmount.Generate(_manager.Player, arguments);
                }
                _container.ChargeDroneSegmentAnimationController.SetSegmentState(i, state);
            }
        }

        // PORTED_RVA: 0x50ed3ac
        private void UpdateChargeAnimation()
        {
            bool shouldPlay = !_targetCell.IsEmpty()
                && _targetCell.Stack is IDurabilityInventoryStack stack
                && !_description.IsCharged(_droneModel, stack);
            foreach (Animation animation in _container.ChargeAnimations)
            {
                if (animation.isPlaying != shouldPlay)
                {
                    if (shouldPlay)
                    {
                        animation.Play();
                    }
                    else
                    {
                        StopAnimations();
                    }
                }
            }
        }

        // PORTED_RVA: 0x50edccc
        private void StopAnimations()
        {
            foreach (Animation animation in _container.ChargeAnimations)
            {
                animation.Stop();
            }
            foreach (Image item in _container.ItemsForChargeAnimations)
            {
                item.color = _container.DefaultColorOfItemForChargeAnimations;
            }
        }

        // PORTED_RVA: 0x50edf3c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            StopAnimations();
        }

        // PORTED_RVA: 0x50edf6c
        public ChargeDroneAnimationsController()
        {
        }
    }
}
