// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SiegeByWeaponLocationAction
using System;
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SiegeByWeaponLocationAction : LocationActionBase<SiegeObjectByToolLocationActionDescription>
    {
        private readonly IState _cancelState;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private readonly LocationObjectModel _target;
        private readonly Arguments.Arguments _arguments;
        private readonly ObjectHealthComponentDescription _health;
        private readonly ITriggerComponentDescription _objectTrigger;
        private readonly ObjectDestructWeaponsComponentDescription _weapons;
        private readonly Player _player;
        private double _elapsedTime;
        private WeaponState _weaponSwitchedState;
        private float _attackDamageSpeed;
        private float _attackEndingSpeed;

        // PORTED_RVA: 0x459e4c0
        // PORTED_RVA: 0x459e55c
        public event ObjectOnDamaged OnDamaged;

        // PORTED_RVA: 0x459e5f8
        // PORTED_RVA: 0x459e694
        public event EventHandler OnBreakWeapon;

        // PORTED_RVA: 0x459e730
        // PORTED_RVA: 0x459e7cc
        public event Action OnCancelled;

        public int CurrentIndexState
        {
            // PORTED_RVA: 0x459e868
            get;
            // PORTED_RVA: 0x459e870
            private set;
        }

        public int HitState
        {
            // PORTED_RVA: 0x459e878
            get;
            // PORTED_RVA: 0x459e880
            private set;
        }

        public bool Damaged
        {
            // PORTED_RVA: 0x459e888
            get;
            // PORTED_RVA: 0x459e890
            private set;
        }

        public WeaponDescription Weapon
        {
            // PORTED_RVA: 0x459e898
            get;
        }

        public WeaponInventoryStack WeaponStack
        {
            // PORTED_RVA: 0x459e8a0
            get;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x459e8a8
            get => _character;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x459e8b0
            get => _target;
        }

        // PORTED_RVA: 0x459e8b8
        public SiegeByWeaponLocationAction(SiegeObjectByToolLocationActionDescription description, BattleContext context, ILocationObject owner, LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _context = context;
            _player = _context.Player;
            _target = target;
            _character = (CharacterModel)owner;
            Weapon = _character.Weapon;
            WeaponStack = (WeaponInventoryStack)_character.WeaponStack;
            _health = _target.Description.Components.Get<ObjectHealthComponentDescription>("object_health");
            _weapons = _target.Description.Components.Get<ObjectDestructWeaponsComponentDescription>("destruct_weapons");
            _objectTrigger = _target.Description.Components.Get<ITriggerComponentDescription>("location_trigger");
            _arguments = new Arguments.Arguments();
            _arguments.AddObject("location_object", _target);
            _arguments.AddEntity("character", _character);
            _arguments.AddEntity("location", _context.LocationModel);
            _arguments.Set<Entity.IEntity>("player", _context.Player);
            _cancelState = _character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x459eddc
        protected override void OnInit()
        {
            CurrentIndexState = Weapon.HitStates.GetCurrentHitState();
            HitState = Weapon.HitStates.HitStates[CurrentIndexState];
            float attackSpeedModifier = GetAttackSpeedModifier();
            _attackDamageSpeed = Weapon.AttackDamageTime / attackSpeedModifier;
            _attackEndingSpeed = Weapon.AttackEndingTime / attackSpeedModifier;
            _character.WeaponCell.StackAdded += OnWeaponCellChanged;
            _character.WeaponCell.StackRemoved += OnWeaponCellChanged;
            _elapsedTime = 0d;
        }

        // PORTED_RVA: 0x459f01c
        public float GetAttackSpeedModifier()
        {
            float attackSpeed = _player.References.WeaponStatAmounts["attack_speed"].Generate(_player, Weapon, WeaponStack);
            return (float)(_character.Stats["attack_speed_modifier"].GetAmount() * attackSpeed);
        }

        // PORTED_RVA: 0x459f25c
        protected override void OnStart()
        {
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x459f43c
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            LookAtTarget();
            if (!Damaged && _elapsedTime >= _attackDamageSpeed)
            {
                _elapsedTime = 0d;
                Damaged = true;
                int health = _health.Change(_context.LocationModel, _target, -(int)Math.Round(GetWeaponDamage()), DamageSource.Other);
                if (health <= 0)
                {
                    _objectTrigger.SetTrigger(_context.LocationModel, _target, true);
                    Description.DestroyReward.Award(_context.Player, _arguments);
                }
                if (WeaponStack != null)
                {
                    DecreaseDurability();
                }
                CallOnDamaged(health);
            }
            if (_elapsedTime >= _attackEndingSpeed && Damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x459f780
        private void LookAtTarget()
        {
            _character.ClearDpadSpeed();
            Vector3 direction = (_target.GetProperty<PrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x459f920
        private float GetWeaponDamage()
        {
            return _player.References.WeaponStatAmounts["damage"].Generate(_player, Weapon, _character.WeaponStack);
        }

        // PORTED_RVA: 0x459fa4c
        private void DecreaseDurability()
        {
            int modifier = _weapons.DestructWeapons.ContainsKey(WeaponStack.Id) ? _weapons.DestructWeapons[WeaponStack.Id].GetValue() : 1;
            WeaponStack.ChangeDurability(-(modifier * Weapon.GetDurabilityPrice(_player)));
            if (WeaponStack.Durability == 0 && WeaponStack.Description.Brokeable)
            {
                _weaponSwitchedState = WeaponState.Broken;
                _character.Inventories.RemoveStack(WeaponStack);
                CallBreakWeapon();
            }
        }

        // PORTED_RVA: 0x459fc34
        private void CallOnDamaged(int health)
        {
            OnDamaged?.Invoke(health <= 0);
        }

        // PORTED_RVA: 0x459fc58
        private void CallBreakWeapon()
        {
            OnBreakWeapon?.Invoke(this, new EventArgs());
        }

        // PORTED_RVA: 0x459fcd4
        private void OnWeaponCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            OnCancelled?.Invoke();
            if (!Damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x459fd48
        private void OnCancelChanged(IState state)
        {
            OnCancelled?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x459fda8
        protected override void Completed()
        {
            base.Completed();
            _cancelState.Changed -= OnCancelChanged;
            _character.WeaponCell.StackAdded -= OnWeaponCellChanged;
            _character.WeaponCell.StackRemoved -= OnWeaponCellChanged;
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
        }

        // PORTED_RVA: 0x45a0148
        protected override void Disposed()
        {
            _arguments.Clear();
        }
    }
}
