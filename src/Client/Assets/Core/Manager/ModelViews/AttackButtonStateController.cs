// PORTED_CLASS: Assets.Core.Manager.ModelViews.AttackButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public sealed class AttackButtonStateController : ButtonStateController<ButtonModelState>
    {
        private readonly AttackContainer _attackContainer;
        private readonly IInventoryCell _weaponCell;
        private readonly CharacterModel _characterModel;
        private readonly IState _hasTargetState;
        private readonly int _showTrigger = Animator.StringToHash("Show");
        private readonly int _hideTrigger = Animator.StringToHash("Hide");
        private bool _isAvailable;
        private IDurabilityInventoryStack _weaponStack;
        private int _nextAnimatorState;
        private int _currentAnimatorState;

        // PORTED_RVA: 0x583421c
        public AttackButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _attackContainer = (AttackContainer)Container;
            _characterModel = (CharacterModel)locationObject;
            _weaponCell = _characterModel.TaggedEquip["weapon"];
            _hasTargetState = _characterModel.States["has_target"];
        }

        // PORTED_RVA: 0x58344f0
        protected override void OnInit()
        {
            base.OnInit();
            UpdateView();
            UpdateByTarget(_characterModel.EnemyTarget.Item);
            SetAnimatorState();
            OnUpdate();
            _characterModel.EnemyTarget.Selected += OnEnemySelected;
        }

        // PORTED_RVA: 0x5834970
        private void OnEnemySelected(Selection<ILocationObject> self, ILocationObject oldItem, ILocationObject newItem)
        {
            UpdateByTarget(newItem);
        }

        // PORTED_RVA: 0x5834744
        private void UpdateByTarget(ILocationObject newItem)
        {
            Available(newItem != null);
            if (_hasTargetState == null)
            {
                return;
            }

            if (newItem != null)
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

        // PORTED_RVA: 0x58349a8
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5834a54
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5834ae0
        protected override void OnUpdate()
        {
            if (_currentAnimatorState != _nextAnimatorState)
            {
                ApplyAnimationTrigger(_nextAnimatorState);
            }
        }

        // PORTED_RVA: 0x5834af4
        private void ApplyAnimationTrigger(int nextAnimatorState)
        {
            _currentAnimatorState = nextAnimatorState;
            Container.Animator.SetTrigger(nextAnimatorState);
        }

        // PORTED_RVA: 0x5834b50
        private void UpdateByWeapon(IInventoryStack stack)
        {
            DetachWeapon();
            ResetIcon();
            ResetDurabilityView();
            if (!(stack is IDurabilityInventoryStack durabilityStack))
            {
                return;
            }

            _weaponStack = durabilityStack;
            _weaponStack.DurabilityChanged += OnWeaponDurabilityChanged;
            UpdateDurabilityView(_weaponStack);
            if (_weaponStack.Durability > 0 || !_weaponStack.DurabilityStackDescription.Brokeable)
            {
                SetIcon(_weaponStack);
            }
        }

        // PORTED_RVA: 0x5834d90
        private void DetachWeapon()
        {
            if (_weaponStack == null)
            {
                return;
            }

            _weaponStack.DurabilityChanged -= OnWeaponDurabilityChanged;
            _weaponStack = null;
        }

        // PORTED_RVA: 0x5835260
        private void OnWeaponDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            if (_attackContainer == null)
            {
                return;
            }

            if (stack.Durability != 0)
            {
                UpdateDurabilityView(stack);
                return;
            }

            if (stack.DurabilityStackDescription.Brokeable)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x5834614
        private void UpdateView()
        {
            UpdateByWeapon(_weaponCell.IsEmpty() ? null : _weaponCell.Stack);
        }

        // PORTED_RVA: 0x5834f78
        private void UpdateDurabilityView(IDurabilityInventoryStack stack)
        {
            var durability = stack.Durability;
            var decreasedMaxDurability = stack.GetDecreasedMaximumDurability();
            var availableDurability = GetAvailableDurability(stack);
            _attackContainer.BrokenDurabilitySprite.fillAmount = 1f - availableDurability;
            _attackContainer.MaxDurabilitySprite.fillAmount = availableDurability;
            _attackContainer.DurabilitySprite.fillAmount = availableDurability * ((float)durability / decreasedMaxDurability);
        }

        // PORTED_RVA: 0x58353e4
        private static float GetAvailableDurability(IDurabilityInventoryStack stack)
        {
            return stack.DurabilityStackDescription.MaxRechargeableCount == 0
                ? 1f
                : (float)stack.GetDecreasedMaximumDurability() / stack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x5835100
        private void SetIcon(IInventoryStack stack)
        {
            var stackView = Context.References.InventoryStackViews[stack.Id];
            var iconSprite = _attackContainer.IconSprite;
            iconSprite.sprite = GameManager.Instance.LoadManager.GetSprite(stackView.Sprite);
            iconSprite.SetNativeSize();
        }

        // PORTED_RVA: 0x5834ea4
        private void ResetIcon()
        {
            var iconSprite = _attackContainer.IconSprite;
            iconSprite.sprite = _attackContainer.DefaultIconSprite;
            iconSprite.color = _attackContainer.DefaultColor;
            iconSprite.SetNativeSize();
        }

        // PORTED_RVA: 0x5834f14
        private void ResetDurabilityView()
        {
            _attackContainer.DurabilitySprite.fillAmount = 0f;
            _attackContainer.MaxDurabilitySprite.fillAmount = 1f;
            _attackContainer.BrokenDurabilitySprite.fillAmount = 0f;
        }

        // PORTED_RVA: 0x5834978
        private void Available(bool state)
        {
            if (_isAvailable != state)
            {
                _isAvailable = state;
                SetAnimatorState(GetAnimationState());
            }
        }

        // PORTED_RVA: 0x5835564
        protected override void OnSelfEnable()
        {
            SetAnimatorState();
        }

        // PORTED_RVA: 0x5834950
        private void SetAnimatorState()
        {
            SetAnimatorState(GetAnimationState());
        }

        // PORTED_RVA: 0x5835584
        private int GetAnimationState()
        {
            return _isAvailable ? _showTrigger : _hideTrigger;
        }

        // PORTED_RVA: 0x58355a0
        private void SetAnimatorState(int animatorState)
        {
            _nextAnimatorState = animatorState;
        }

        // PORTED_RVA: 0x58355a8
        protected override void OnDispose()
        {
            UpdateByWeapon(null);
            _characterModel.EnemyTarget.Selected -= OnEnemySelected;
        }
    }
}
