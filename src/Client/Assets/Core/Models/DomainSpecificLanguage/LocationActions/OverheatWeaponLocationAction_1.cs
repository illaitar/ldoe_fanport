// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OverheatWeaponLocationAction`1
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class OverheatWeaponLocationAction<TDescription> : WeaponAttackLocationAction<TDescription>
        where TDescription : WeaponAttackLocationActionDescription
    {
        protected OverheatInventoryStack _overheatStack;
        protected double _localElapsedTime;
        protected bool _overheated;
        protected ConsumableResource _defecate;
        protected IResource _attackSpeedState;
        protected IState _autoState;
        protected float _sqrRangeWeapon;
        protected IState _attackPressedState;
        protected IState _hasTargetState;
        protected bool _initHasTarget;
        protected IState _cancelAction;

        // PORTED_RVA: 0x76e78d4, 0x76e7970
        public event Action Overheated;

        // PORTED_RVA: 0x76e7a0c, 0x76e7aa8
        public event Action Shooting;

        public OverheatInventoryStack OverheatStack
        {
            // PORTED_RVA: 0x76e78cc
            get => _overheatStack;
        }

        // PORTED_RVA: 0x76e7b44
        protected OverheatWeaponLocationAction(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x76e7b54
        protected override void OnInit()
        {
            _overheatStack = (OverheatInventoryStack)Character.WeaponStack;
            _overheatStack.CallRotorRotationStarted();
            TimeMarkShift();
            _defecate = Character.Stats.Get<ConsumableResource>("defecate");
            _attackSpeedState = Character.Stats["attack_speed_modifier"];
            _autoState = Character.States["auto"];
            _hasTargetState = Character.States["has_target"];
            _attackPressedState = Character.States["attack_pressed"];
            float range = GetAttackRange();
            _sqrRangeWeapon = (range + 0.5f) * (range + 0.5f);
            _initHasTarget = HasAnyTarget;
            _weaponStack = (WeaponInventoryStack)Character.WeaponStack;
            double modifier = Character.Stats["attack_speed_modifier"].GetAmount();
            float speedMod = GetAttackSpeedModifier();
            _attackDamageTime = GetAttackDamageTime() / (speedMod * (float)modifier);
            _attackEndingTime = GetAttackEndingTime() / (speedMod * (float)modifier);
            _isFollowTargetRotation = true;
            _cancelAction = Character.States["cancel_action"];
            Character.States.Deactivate("default");
            Attach();
        }

        // PORTED_RVA: 0x76e82f4
        public override void Update(double deltaTime)
        {
            Character.ClearDpadSpeed();
            LookAtTarget();
            if (CheckActionCancel())
            {
                Complete();
                return;
            }

            if (!_overheatStack.CheckRotationMax())
            {
                Cooldown(deltaTime);
                _overheatStack.AddRotation(deltaTime);
                CallOnUpdate(deltaTime);
                return;
            }

            if (_overheatStack.IsOverheat)
            {
                Cooldown(deltaTime);
                Overheat();
                CallOnUpdate(deltaTime);
                return;
            }

            Shoot(deltaTime);
            if (WeaponSwitchedState == WeaponState.Broken)
            {
                return;
            }

            _overheatStack.SetShootingTime(_player.TimeNow);
            if (CheckOverheatCondition())
            {
                OverheatInventoryStack();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x76e848c
        private void OverheatInventoryStack()
        {
            _overheatStack.SetCurrentOverheatState(true);
            OnOverheatInventoryStack();
        }

        // PORTED_RVA: 0x76e84c4
        protected virtual bool CheckOverheatCondition()
        {
            return _overheatStack.Temperature + 0.01d >= _overheatStack.OverheatDescription.OverheatTime;
        }

        // PORTED_RVA: 0x76e84dc
        private void Cooldown(double deltaTime)
        {
            if (!_overheatStack.CheckTemperatureMin())
            {
                _overheatStack.AddHeat(-(deltaTime * _overheatStack.OverheatDescription.OverheatCooldownSpeedRatio));
                _overheatStack.SetRotationTime(_player.TimeNow);
                return;
            }

            if (_overheatStack.IsOverheat)
            {
                _overheatStack.SetCurrentOverheatState(false);
            }
        }

        // PORTED_RVA: 0x76e856c
        protected bool IsCanHit()
        {
            return _localElapsedTime >= _attackDamageTime + _attackEndingTime;
        }

        // PORTED_RVA: 0x76e8588
        private void Overheat()
        {
            if (_overheated)
            {
                return;
            }

            Overheated?.Invoke();
            _overheated = true;
        }

        // PORTED_RVA: 0x76e85c4
        protected virtual void OnOverheatInventoryStack()
        {
        }

        protected abstract bool CheckActionCancel();

        protected abstract void Shoot(double deltaTime);

        // PORTED_RVA: 0x76e85c8
        private void OnEnemyTargetChanged(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            Target = (CharacterModel)newitem;
        }

        // PORTED_RVA: 0x76e863c
        private void AutoStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x76e8658
        protected void FinalHit()
        {
            _localElapsedTime = 0.0;
        }

        // PORTED_RVA: 0x76e8660
        protected void AcceptHit(bool critical, bool blankShot)
        {
            _avatarDescription.AttackReward.Award(Character, WeaponAttackArguments);
            CallHit(critical, blankShot);
        }

        // PORTED_RVA: 0x76e8754
        private void OnAttackModifierAmountChanged(IResource resource, double oldValue, double newValue)
        {
            double modifier = resource.GetAmount();
            float speedMod = GetAttackSpeedModifier();
            _attackDamageTime = GetAttackDamageTime() / (speedMod * (float)modifier);
            _attackEndingTime = GetAttackEndingTime() / (speedMod * (float)modifier);
        }

        // PORTED_RVA: 0x76e886c
        private void WeaponCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            _overheatStack = null;
            OnWeaponSwitched();
            Complete();
        }

        // PORTED_RVA: 0x76e88a8
        private void WeaponCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            _overheatStack = null;
            OnWeaponSwitched();
            Complete();
        }

        // PORTED_RVA: 0x76e88e4
        private void OnCancelStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x76e8900
        protected void CallOverheat()
        {
            Overheated?.Invoke();
        }

        // PORTED_RVA: 0x76e891c
        protected void CallShooting()
        {
            Shooting?.Invoke();
        }

        // PORTED_RVA: 0x76e8938
        private void TimeMarkShift()
        {
            _overheatStack.SetRotationTime(_player.TimeNow);
            _overheatStack.SetShootingTime(_player.TimeNow);
            _overheatStack.ActiveState = true;
        }

        // PORTED_RVA: 0x76e89ac
        private void Attach()
        {
            _cancelAction.Changed += OnCancelStateChanged;
            Character.EnemyTarget.Selected += OnEnemyTargetChanged;
            _autoState.Changed += AutoStateChanged;
            _attackSpeedState.AmountChanged += OnAttackModifierAmountChanged;
            Character.WeaponCell.StackAdded += WeaponCellOnStackAdded;
            Character.WeaponCell.StackRemoved += WeaponCellOnStackRemoved;
        }

        // PORTED_RVA: 0x76e8da8
        private void Detach()
        {
            if (_cancelAction != null)
            {
                _cancelAction.Changed -= OnCancelStateChanged;
            }
            if (_autoState != null)
            {
                _autoState.Changed -= AutoStateChanged;
            }
            if (_attackSpeedState != null)
            {
                _attackSpeedState.AmountChanged -= OnAttackModifierAmountChanged;
            }
            if (Character?.EnemyTarget != null)
            {
                Character.EnemyTarget.Selected -= OnEnemyTargetChanged;
            }
            if (Character?.WeaponCell != null)
            {
                Character.WeaponCell.StackAdded -= WeaponCellOnStackAdded;
                Character.WeaponCell.StackRemoved -= WeaponCellOnStackRemoved;
            }
        }

        // PORTED_RVA: 0x76e91c4
        private void EndShooting()
        {
            _overheatStack.ActiveState = false;
            _overheatStack.SetShootingTime(_player.TimeNow);
        }

        // PORTED_RVA: 0x76e91f8
        protected override void Completed()
        {
            base.Completed();
            Detach();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x76e92f0
        protected override void Disposed()
        {
            Detach();
            if (_overheatStack != null)
            {
                EndShooting();
            }
        }
    }
}
