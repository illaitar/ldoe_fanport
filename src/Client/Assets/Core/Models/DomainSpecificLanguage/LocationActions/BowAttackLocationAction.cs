// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BowAttackLocationAction
using System;
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BowAttackLocationAction : WeaponAttackLocationAction<BowWeaponAttackLocationActionDescription>
    {
        private IResource _attackSpeedModifier;
        private bool _missShoot;
        private IState _autoState;
        private IState _attackPressedState;
        protected double _localElapsedTime;
        private double _sqrRangeWeapon;
        private ConsumableResource _defecate;
        private bool _attackPressed;
        private bool _overchargeStarted;
        private IState _cancelAction;

        // PORTED_RVA: 0x4527328
        // PORTED_RVA: 0x45273c4
        public event Action OnOverchargeStarted;

        // PORTED_RVA: 0x4527460
        // PORTED_RVA: 0x45274fc
        public event ArrowLaunchHandler OnArrowLaunched;

        // PORTED_RVA: 0x4527310
        public double ElapsedTime => _localElapsedTime;

        public bool ShotComplete
        {
            // PORTED_RVA: 0x4527318
            get;
            // PORTED_RVA: 0x4527320
            private set;
        }

        // PORTED_RVA: 0x4527598
        public BowAttackLocationAction(
            BowWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4527610
        protected override void OnInit()
        {
            _localElapsedTime = 0.0;
            _attackPressed = true;
            ShotComplete = false;
            _isFollowTargetRotation = true;
            _weaponStack = Character.WeaponStack as WeaponInventoryStack;

            _attackSpeedModifier = Character.Stats["attack_speed_modifier"];
            _attackSpeedModifier.AmountChanged += OnAttackModifierAmountChanged;
            _missShoot = false;

            _autoState = Character.States["auto"];
            _autoState.Changed += AutoStateChanged;

            _attackPressedState = Character.States["attack_pressed"];
            _attackPressedState.Changed += OnAttackPressedChanged;

            float attackRange = _context.References.WeaponStatAmounts["attack_range"].Generate(
                _player,
                Character.Weapon,
                _weaponStack);
            _sqrRangeWeapon = (attackRange + 0.5) * (attackRange + 0.5);

            _defecate = Character.Stats.Get<ConsumableResource>("defecate");
            _cancelAction = Character.States["cancel_action"];
            _cancelAction.Changed += OnCancelStateChanged;

            Character.WeaponCell.StackAdded += OnWeaponCellChanged;
            Character.WeaponCell.StackRemoved += OnWeaponCellChanged;
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4527ff8
        private void OnWeaponCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            OnWeaponSwitched();
        }

        // PORTED_RVA: 0x4528040
        private void OnCancelStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4528088
        private void OnAttackPressedChanged(IState state)
        {
            _attackPressed = state.Activated;
            if (!_attackPressed && !ShotComplete)
            {
                TryShoot();
            }
            else if (HitState != 1)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4528364
        private void AutoStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45283ac
        public override void Update(double deltaTime)
        {
            _localElapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            LookAtTarget();

            if (CheckActionCancel())
            {
                Complete();
            }

            if (_localElapsedTime >= Description.MissOverchargeTime + Description.MinChargeTime)
            {
                _missShoot = true;
                CallOvercharged();
            }

            if ((_autoState.Activated || !_attackPressed) && !ShotComplete)
            {
                TryShoot();
            }

            if (_localElapsedTime >= Weapon.AttackEndingTime && ShotComplete)
            {
                Complete();
                if (_autoState.Activated)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x45287e4
        private void CallOvercharged()
        {
            if (OnOverchargeStarted != null && !_overchargeStarted)
            {
                _overchargeStarted = true;
                OnOverchargeStarted.Invoke();
            }
        }

        // PORTED_RVA: 0x4528614
        private bool CheckActionCancel()
        {
            if (Target != null && (Target.IsDead || Character.IsDead))
            {
                return true;
            }

            if (HitState == 1)
            {
                return true;
            }

            if (_defecate.GetAmount() >= _defecate.Maximum)
            {
                return true;
            }

            return !_attackPressedState.Activated && !_autoState.Activated;
        }

        // PORTED_RVA: 0x4528814
        private bool TargetIsOutOfRange()
        {
            double sqrDist = 0.0;
            if (Target != null)
            {
                sqrDist = (Target.Position - Character.Position).sqrMagnitude;
            }

            return sqrDist > _sqrRangeWeapon;
        }

        // PORTED_RVA: 0x45288e0
        private void CallLaunch(ArrowLocationAction arrow)
        {
            OnArrowLaunched?.Invoke(arrow);
        }

        // PORTED_RVA: 0x4528194
        protected void TryShoot()
        {
            if (Target == null)
            {
                if (!CanShot())
                {
                    if (!_autoState.Activated)
                    {
                        Complete();
                    }

                    return;
                }
            }
            else
            {
                bool blocked = CheckWalls(Target.Position, Character.Position);
                if (!CanShot())
                {
                    if (!_autoState.Activated)
                    {
                        Complete();
                    }

                    return;
                }

                if (blocked)
                {
                    Complete();
                    return;
                }
            }

            LaunchArrow();
        }

        // PORTED_RVA: 0x4528954
        private void LaunchArrow()
        {
            _missShoot = _missShoot || TargetIsOutOfRange();

            ArrowLocationAction arrowAction;
            if (Target == null || _missShoot)
            {
                ArrowLocationActionDescription missDesc = _context.References.LocationActions.Get<ArrowLocationActionDescription>("arrow_miss");
                arrowAction = new MissArrowLocationAction(missDesc, _player, _location, Character, Description.ArrowSpeed);
                if (_missShoot && Target != null)
                {
                    CallMissRound();
                }
            }
            else
            {
                bool critical = HasCritical();
                int baseDamage = CalculateDamage(Weapon, Target, critical);
                float chargeRatio = Mathf.Clamp01((float)((_localElapsedTime - Description.MinChargeTime) / Description.MissOverchargeTime));
                int damage = (int)Math.Round(baseDamage * ((Description.MaxChargeDamageMultiplier - 1f) * chargeRatio + 1f));
                ArrowLocationActionDescription hitDesc = _context.References.LocationActions.Get<ArrowLocationActionDescription>("arrow_hit");
                arrowAction = new HitArrowLocationAction(
                    hitDesc,
                    _player,
                    _location,
                    Character,
                    Target,
                    Description.ArrowSpeed,
                    damage,
                    HitState,
                    _isPlayer,
                    Weapon,
                    _weaponStack,
                    _context.AnalyticsManager);
                DecreaseDurability();
            }

            _location.Actions.AddAction(arrowAction);
            CallLaunch(arrowAction);
            _localElapsedTime = 0.0;
            ShotComplete = true;
        }

        // PORTED_RVA: 0x45288fc
        private bool CanShot()
        {
            return _localElapsedTime >= Description.MinChargeTime;
        }

        // PORTED_RVA: 0x4528d40
        private void OnAttackModifierAmountChanged(IResource resource, double oldValue, double newValue)
        {
            float baseSpeed = _context.References.WeaponStatAmounts["attack_speed"].Generate(
                _player,
                Weapon,
                Character.WeaponStack);
            double speedModifier = resource.GetAmount() * baseSpeed;
            _attackDamageTime = (float)(GetAttackDamageTime() / speedModifier);
            _attackEndingTime = (float)(GetAttackEndingTime() / speedModifier);
        }

        // PORTED_RVA: 0x4528f64
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
            Character.WeaponCell.StackAdded -= OnWeaponCellChanged;
            Character.WeaponCell.StackRemoved -= OnWeaponCellChanged;
            _cancelAction.Changed -= OnCancelStateChanged;
            _autoState.Changed -= AutoStateChanged;
            _attackPressedState.Changed -= OnAttackPressedChanged;
            _attackSpeedModifier.AmountChanged -= OnAttackModifierAmountChanged;
        }
    }
}
