// PORTED_CLASS: Assets.Core.Manager.ModelViews.TimeStackAttackButtonStateController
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
    public class TimeStackAttackButtonStateController : ButtonStateController<ButtonModelState>
    {
        private readonly AttackContainer _attackContainer;
        private readonly IInventoryCell _weaponCell;
        private readonly CharacterModel _characterModel;
        private readonly IState _hasTargetState;
        private readonly int _showTrigger = Animator.StringToHash("Show");
        private readonly int _hideTrigger = Animator.StringToHash("Hide");
        private bool _isAvailable;
        private double _oldTs;

        // PORTED_RVA: 0x5850120
        public TimeStackAttackButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _attackContainer = (AttackContainer)Container;
            _characterModel = (CharacterModel)locationObject;
            _characterModel.EnemyTarget.Selected += OnEnemySelected;
            _weaponCell = _characterModel.TaggedEquip["weapon"];
            _weaponCell.StackAdded += OnStackAdded;
            _weaponCell.StackRemoved += OnStackRemoved;
            _hasTargetState = _characterModel.States["has_target"];
            if (!_weaponCell.IsEmpty())
            {
                OnStackAdded(_weaponCell, _weaponCell.Stack);
            }
            else
            {
                _attackContainer.DurabilitySprite.fillAmount = 0f;
            }

            UpdateByTarget(_characterModel.EnemyTarget.Item);
        }

        // PORTED_RVA: 0x58509e0
        private void OnEnemySelected(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            UpdateByTarget(newitem);
        }

        // PORTED_RVA: 0x58507e4
        private void UpdateByTarget(ILocationObject newitem)
        {
            Available(newitem != null);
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

        // PORTED_RVA: 0x5850a04
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5850ab0
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5850b3c
        protected override void OnUpdate()
        {
            UpdateStack();
        }

        // PORTED_RVA: 0x5850b40
        private void UpdateStack()
        {
            if (_weaponCell.IsEmpty())
            {
                return;
            }

            if (Context.TsNow.Now - _oldTs < 1.0)
            {
                return;
            }

            if (_weaponCell.Stack is WeaponTimeInventoryStack weaponTimeStack)
            {
                _oldTs = Context.TsNow.Now;
                _attackContainer.DurabilitySprite.fillAmount = (float)((weaponTimeStack.Time - Context.TsNow.Now) / weaponTimeStack.WeaponTimeDescription.Time);
            }
        }

        // PORTED_RVA: 0x5850700
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                UpdateStack();
                if (durabilityStack.Durability > 0)
                {
                    SetIcon(durabilityStack);
                }
            }
        }

        // PORTED_RVA: 0x5850fcc
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            ResetIcon();
        }

        // PORTED_RVA: 0x5850e6c
        private void SetIcon(IInventoryStack stack)
        {
            InventoryStackView stackView = Context.References.InventoryStackViews[stack.Id];
            _attackContainer.IconSprite.sprite = GameManager.Instance.LoadManager.GetSprite(stackView.Sprite);
            _attackContainer.IconSprite.SetNativeSize();
        }

        // PORTED_RVA: 0x5850fd0
        private void ResetIcon()
        {
            _attackContainer.IconSprite.sprite = _attackContainer.DefaultIconSprite;
            _attackContainer.IconSprite.color = _attackContainer.DefaultColor;
            _attackContainer.IconSprite.SetNativeSize();
            _attackContainer.DurabilitySprite.fillAmount = 0f;
        }

        // PORTED_RVA: 0x58509e8
        private void Available(bool state)
        {
            if (_isAvailable == state)
            {
                return;
            }

            _isAvailable = state;
            SetAnimatorState();
        }

        // PORTED_RVA: 0x58510c4
        protected override void OnSelfEnable()
        {
            SetAnimatorState();
        }

        // PORTED_RVA: 0x585105c
        private void SetAnimatorState()
        {
            Container.Animator.SetTrigger(_isAvailable ? _showTrigger : _hideTrigger);
        }

        // PORTED_RVA: 0x58510c8
        protected override void OnDispose()
        {
            _characterModel.EnemyTarget.Selected -= OnEnemySelected;
            _weaponCell.StackAdded -= OnStackAdded;
            _weaponCell.StackRemoved -= OnStackRemoved;
        }
    }
}
