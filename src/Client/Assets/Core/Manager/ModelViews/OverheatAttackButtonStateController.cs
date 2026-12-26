// PORTED_CLASS: Assets.Core.Manager.ModelViews.OverheatAttackButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class OverheatAttackButtonStateController : ButtonStateController<ButtonModelState>
    {
        private readonly AttackContainer _attackContainer;
        private readonly CharacterModel _characterModel;
        private OverheatInventoryStack _overheatStack;
        private readonly IState _hasTargetState;
        private double _maxTemperature;
        private readonly int _showTrigger = Animator.StringToHash("Show");
        private readonly int _defaultTrigger = Animator.StringToHash("ToDefault");
        private readonly int _overheatTrigger = Animator.StringToHash("Overheat");
        private bool _isAvailable;
        private bool _isOverheated;

        // PORTED_RVA: 0x584224c
        public OverheatAttackButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _attackContainer = (AttackContainer)Container;
            _characterModel = (CharacterModel)locationObject;
            _hasTargetState = _characterModel.States["has_target"];
            _overheatStack = _characterModel.WeaponStack as OverheatInventoryStack;
            _maxTemperature = GetMaxTemperature(_overheatStack);
            UpdateIcon();
            ResetOverheatView();
            UpdateByTarget(_characterModel.EnemyTarget.Item);
            Attach();
            AttachOverheatStack();
        }

        // PORTED_RVA: 0x58428fc
        private void Attach()
        {
            _characterModel.WeaponCell.StackAdded += OnStackAdded;
            _characterModel.WeaponCell.StackRemoved += OnStackRemoved;
            _characterModel.EnemyTarget.Selected += OnEnemySelected;
        }

        // PORTED_RVA: 0x5842c20
        private void Detach()
        {
            _characterModel.WeaponCell.StackAdded -= OnStackAdded;
            _characterModel.WeaponCell.StackRemoved -= OnStackRemoved;
            _characterModel.EnemyTarget.Selected -= OnEnemySelected;
        }

        // PORTED_RVA: 0x5842b24
        private void AttachOverheatStack()
        {
            if (_overheatStack == null)
            {
                return;
            }

            _overheatStack.TemperatureChanged += WeaponTemperatureChanged;
            _overheatStack.HeatingStateChanged += OnOverheatStateChanged;
        }

        // PORTED_RVA: 0x5842e48
        private void DetachOverheatStack()
        {
            if (_overheatStack == null)
            {
                return;
            }

            _overheatStack.TemperatureChanged -= WeaponTemperatureChanged;
            _overheatStack.HeatingStateChanged -= OnOverheatStateChanged;
        }

        // PORTED_RVA: 0x5842608
        private double GetMaxTemperature(OverheatInventoryStack overheatStack)
        {
            return overheatStack == null ? 1.0 : overheatStack.OverheatDescription.OverheatTime;
        }

        // PORTED_RVA: 0x5842f44
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            DetachOverheatStack();
            if (!(_characterModel.WeaponStack is OverheatInventoryStack overheatStack))
            {
                return;
            }

            _overheatStack = overheatStack;
            _maxTemperature = GetMaxTemperature(_overheatStack);
            UpdateIcon();
            ResetOverheatView();
            AttachOverheatStack();
        }

        // PORTED_RVA: 0x5843028
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            DetachOverheatStack();
            ResetOverheatView();
            _overheatStack = null;
        }

        // PORTED_RVA: 0x5843054
        private void WeaponTemperatureChanged(double newTemperature)
        {
            UpdateOverheatView(newTemperature);
        }

        // PORTED_RVA: 0x584308c
        private void OnOverheatStateChanged(bool state)
        {
            UpdateAttackAvailable();
        }

        // PORTED_RVA: 0x584262c
        private void UpdateIcon()
        {
            if (_overheatStack == null)
            {
                return;
            }

            InventoryStackView view = Context.References.InventoryStackViews[_overheatStack.Id];
            _attackContainer.IconSprite.sprite = Context.ManagerModelView.LoadManager.GetSprite(view.Sprite);
            _attackContainer.IconSprite.SetNativeSize();
        }

        // PORTED_RVA: 0x5843058
        private void UpdateOverheatView(double newTemperature)
        {
            _attackContainer.DurabilitySprite.fillAmount = (float)(newTemperature / _maxTemperature);
        }

        // PORTED_RVA: 0x5842710
        private void ResetOverheatView()
        {
            UpdateOverheatView(0.0);
        }

        // PORTED_RVA: 0x58431b4
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5843260
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x58432ec
        protected override void OnUpdate()
        {
            if (_overheatStack == null || _overheatStack.ActiveState)
            {
                return;
            }

            _overheatStack.UpdateCurrentTemperature(Context.TsNow);
            if (_overheatStack.CheckTemperatureMin() && _overheatStack.IsOverheat)
            {
                _overheatStack.SetCurrentOverheatState(false);
            }
        }

        // PORTED_RVA: 0x5843358
        private void OnEnemySelected(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            UpdateByTarget(newitem);
        }

        // PORTED_RVA: 0x5842718
        private void UpdateByTarget(ILocationObject newitem)
        {
            UpdateAttackAvailable();
            if (_hasTargetState == null)
            {
                return;
            }

            if (newitem != null)
            {
                if (!_hasTargetState.Activated)
                {
                    _hasTargetState.Activate(_characterModel);
                }
            }
            else if (_hasTargetState.Activated)
            {
                _hasTargetState.Deactivate(_characterModel);
            }
        }

        // PORTED_RVA: 0x5843090
        private void UpdateAttackAvailable()
        {
            bool isOverheat = _overheatStack != null && _overheatStack.IsOverheat;
            _attackContainer.Group.blocksRaycasts = !isOverheat;
            if (isOverheat)
            {
                if (_isOverheated)
                {
                    return;
                }

                _isAvailable = false;
                _isOverheated = true;
                _attackContainer.Button.UnPress();
                Container.Animator.SetTrigger(_overheatTrigger);
            }
            else
            {
                bool hasTarget = _characterModel.EnemyTarget.Item != null;
                if (_isAvailable == hasTarget)
                {
                    return;
                }

                _isAvailable = hasTarget;
                _isOverheated = false;
                Container.Animator.SetTrigger(hasTarget ? _showTrigger : _defaultTrigger);
            }
        }

        // PORTED_RVA: 0x5843360
        protected override void OnDispose()
        {
            DetachOverheatStack();
            Detach();
        }
    }
}
