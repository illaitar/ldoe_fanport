// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BikeWeaponAttackLocationAction
using System;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BikeWeaponAttackLocationAction : WeaponAttackLocationAction<BikeWeaponAttackLocationActionDescription>
    {
        private IState _attackPressedState;
        private ConsumableResource _defecate;
        private IResource _attackSpeedState;
        private IState _hasTargetState;
        private bool _attackPressed;
        private float _sqrRangeWeapon;
        private bool _initHasTarget;
        private IState _cancelAction;
        private double _localElapsedTime;
        private BattleContext _battleContext;

        // PORTED_RVA: 0x4523488
        // PORTED_RVA: 0x4523524
        public event Action OnShooting;

        // PORTED_RVA: 0x45235c0
        public BikeWeaponAttackLocationAction(
            BikeWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
        }

        // PORTED_RVA: 0x4523648
        protected override void OnInit()
        {
            _defecate = Character.Stats.Get<ConsumableResource>("defecate");
            _attackSpeedState = Character.Stats["attack_speed_modifier"];
            _hasTargetState = Character.States["has_target"];
            _attackPressedState = Character.States["attack_pressed"];
            _attackPressed = true;
            float range = GetAttackRange();
            _sqrRangeWeapon = (range + 0.5f) * (range + 0.5f);
            _initHasTarget = HasAnyTarget;
            _weaponStack = Character.WeaponStack as WeaponInventoryStack;

            float speedModifier = (float)_attackSpeedState.GetAmount() * GetAttackSpeedModifier();
            _attackDamageTime = GetAttackDamageTime() / speedModifier;
            _attackEndingTime = GetAttackEndingTime() / speedModifier;
            _isFollowTargetRotation = true;
            _cancelAction = Character.States["cancel_action"];
            Character.States.Deactivate("default");
            AttachAction();
        }

        // PORTED_RVA: 0x4523cec
        private void AttachAction()
        {
            _cancelAction.Changed += OnCancelStateChanged;
            Character.WeaponCell.StackAdded += WeaponCellOnStackAdded;
            Character.WeaponCell.StackRemoved += WeaponCellOnStackRemoved;
            _attackSpeedState.AmountChanged += OnAttackModifierAmountChanged;
            _attackPressedState.Changed += OnPressedChanged;
            Character.CurrentTarget.Selected += OnEnemyTargetChanged;
        }

        // PORTED_RVA: 0x452413c
        private void DetachAction()
        {
            _attackPressedState.Changed -= OnPressedChanged;
            _attackSpeedState.AmountChanged -= OnAttackModifierAmountChanged;
            Character.WeaponCell.StackAdded -= WeaponCellOnStackAdded;
            Character.WeaponCell.StackRemoved -= WeaponCellOnStackRemoved;
            _cancelAction.Changed -= OnCancelStateChanged;
            Character.CurrentTarget.Selected -= OnEnemyTargetChanged;
        }

        // PORTED_RVA: 0x4524590
        private void OnEnemyTargetChanged(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            Target = (CharacterModel)Character.CurrentTarget.Item;
        }

        // PORTED_RVA: 0x4524634
        private void OnCancelStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x452467c
        private void OnAttackModifierAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            float speedModifier = (float)resource.GetAmount() * GetAttackSpeedModifier();
            _attackDamageTime = GetAttackDamageTime() / speedModifier;
            _attackEndingTime = GetAttackEndingTime() / speedModifier;
        }

        // PORTED_RVA: 0x45247b0
        private void WeaponCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x45247f8
        private void WeaponCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x4524840
        private void OnPressedChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4524888
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            CallOnUpdate(deltaTime);

            if (CheckActionCancel())
            {
                Complete();
                return;
            }

            if (_elapsedTime > _attackDamageTime + _attackEndingTime)
            {
                Shooting(deltaTime);
                if (HitState == 1)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x4524b08
        private void Shooting(double deltaTime)
        {
            _localElapsedTime += deltaTime;
            if (!IsCanHit())
            {
                return;
            }

            CallShooting();
            bool critical = false;
            bool blankShot = false;
            CheckHitFlags(ref critical, ref blankShot);
            AcceptHit(critical, blankShot);
            FinalHit();
        }

        // PORTED_RVA: 0x4524ba8
        public void CallShooting()
        {
            OnShooting?.Invoke();
        }

        // PORTED_RVA: 0x4524b8c
        private bool IsCanHit()
        {
            return _localElapsedTime >= _attackDamageTime + _attackEndingTime;
        }

        // PORTED_RVA: 0x4524f60
        private void FinalHit()
        {
            _localElapsedTime = 0.0;
        }

        // PORTED_RVA: 0x4524bc4
        private void CheckHitFlags(ref bool critical, ref bool blankShot)
        {
            bool hasValidTarget = false;
            if (HasAnyTarget)
            {
                bool isDead = IsObjectTarget ? DamageableTarget.IsDead : Target.IsDead;
                if (!isDead)
                {
                    hasValidTarget = !CheckWalls(Character.Position, GetTargetPosition());
                }
            }

            if (!CheckHitTheTarget() && hasValidTarget)
            {
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                WeaponsFatigue();
                CallMissRound();
            }
            else if (hasValidTarget)
            {
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                critical = MakeHit();
                WeaponsFatigue();
                _isFollowTargetRotation = false;
                return;
            }

            blankShot = true;
        }

        // PORTED_RVA: 0x4524e58
        private void AcceptHit(bool critical, bool blankShot)
        {
            _avatarDescription.AttackReward.Award(Character, WeaponAttackArguments);
            CallHit(critical, blankShot);
        }

        // PORTED_RVA: 0x4524f68
        private bool MakeHit()
        {
            bool critical;
            if (IsObjectTarget)
            {
                critical = HasCritical();
                HitObjectBehaviour(Character.Position, Weapon, critical);
            }
            else
            {
                critical = Weapon.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments)
                    && Weapon.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
                HitTargetBehaviour(Target, Character.Position, Weapon, HitState, critical);
            }

            return critical;
        }

        // PORTED_RVA: 0x452497c
        private bool CheckActionCancel()
        {
            float sqrDist = 0f;
            if (HasAnyTarget)
            {
                sqrDist = (GetTargetPosition() - Character.Position).sqrMagnitude;
            }

            if (Character.IsDead || sqrDist > _sqrRangeWeapon || HitState == 1)
            {
                return true;
            }

            if (_defecate.GetAmount() >= _defecate.Maximum)
            {
                return true;
            }

            if (!_attackPressed)
            {
                return true;
            }

            return _initHasTarget != _hasTargetState.Activated;
        }

        // PORTED_RVA: 0x452518c
        protected override void Completed()
        {
            base.Completed();
            LocationActionDescriptionBase hideDesc = _battleContext.References.LocationActions["on_bike_hide_weapon_delay"];
            ILocationAction hideAction = FactoryManager.Factory.Build<ILocationAction>("on_bike_hide_weapon_delay", hideDesc, _battleContext, Character);
            _battleContext.LocationModel.Actions.AddAction(hideAction);
        }

        // PORTED_RVA: 0x452539c
        protected override void Disposed()
        {
            DetachAction();
        }
    }
}
