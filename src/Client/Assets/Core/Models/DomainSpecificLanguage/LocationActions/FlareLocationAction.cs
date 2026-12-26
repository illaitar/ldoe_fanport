// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FlareLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FlareLocationAction : LocationActionBase<FlareLocationActionDescription>
    {
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly WeaponDescription _weaponDescription;
        private readonly Vector3 _sourcePosition;
        private readonly Vector3 _missPosition;
        private readonly int _partIndex;
        private readonly bool _blankShot;
        private bool _isFly;
        private Arguments.Arguments _arguments;
        private int _hitState;
        private readonly bool _critical;
        private float _flySpeed;
        private double _currentTime;
        private int _countDamaged;
        private IState _leaveState;
        private IInventoryStack _ownerWeaponStack;

        // PORTED_RVA: 0x45599b4
        // PORTED_RVA: 0x4559a64
        public event Action<Vector3> OnChangePosition;

        // PORTED_RVA: 0x4559b14
        // PORTED_RVA: 0x4559bc4
        public event Action<bool, bool> OnHit;

        public CharacterModel Owner
        {
            // PORTED_RVA: 0x4559c74
            get;
            // PORTED_RVA: 0x4559c7c
            private set;
        }

        public CharacterModel Target
        {
            // PORTED_RVA: 0x4559c84
            get;
            // PORTED_RVA: 0x4559c8c
            private set;
        }

        public Vector3 CurrentPosition
        {
            // PORTED_RVA: 0x4559c94
            get;
            // PORTED_RVA: 0x4559ca0
            private set;
        }

        // PORTED_RVA: 0x4559cac
        public FlareLocationAction(FlareLocationActionDescription description, Player player, LocationModel location, CharacterModel owner, CharacterModel target, WeaponDescription weaponDescription, Vector3 sourcePosition, int hitState, bool critical)
            : base(description, player.Context.BattleContext, owner, target)
        {
            Owner = owner;
            Target = target;
            _player = player;
            _location = location;
            _weaponDescription = weaponDescription;
            _sourcePosition = sourcePosition;
            _hitState = hitState;
            _critical = critical;
            _flySpeed = Description.FlySpeed;
            _ownerWeaponStack = Owner.WeaponStack;
            _blankShot = Target == null;
            CurrentPosition = Owner.PartPosition.GetValue(-3);
            if (Target != null)
            {
                _leaveState = Target.States["leave_location"];
                _leaveState.Changed += LeaveStateOnChanged;
            }
            if (_blankShot)
            {
                Vector3 forward = Quaternion.Euler(Owner.Rotation) * Vector3.forward;
                _missPosition = CurrentPosition + forward * Description.MissDistance;
            }
            else
            {
                var bodyParts = _player.Context.References.AvatarsView[Target.AvatarDescription.Id].TargetBodyParts;
                if (bodyParts.Count > 1)
                {
                    _partIndex = bodyParts[UnityEngine.Random.Range(1, bodyParts.Count)];
                }
                _arguments = new Arguments.Arguments();
                _arguments.AddEntity("location", _location);
                _arguments.AddEntity("target", Target);
                ResourceCollection resources = player.Get<ResourceCollection>("resources");
                _arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
                _arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
                _arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
                _arguments.Set("player", player);
            }
        }

        // PORTED_RVA: 0x455a394
        private void LeaveStateOnChanged(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x455a468
        protected override void OnInit()
        {
            _isFly = true;
        }

        // PORTED_RVA: 0x455a474
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x455a478
        public override void Update(double deltaTime)
        {
            if (_isFly)
            {
                Vector3 targetPosition = TargetPosition();
                CurrentPosition = Vector3.MoveTowards(CurrentPosition, targetPosition, _flySpeed * (float)deltaTime);
                OnChangePosition?.Invoke(CurrentPosition);
                if ((targetPosition - CurrentPosition).sqrMagnitude <= 0.01f)
                {
                    _isFly = false;
                    if (!_blankShot)
                    {
                        HitTarget(CalculateDamage(Target, _critical));
                    }
                    OnHit?.Invoke(_critical, _blankShot);
                }
                return;
            }
            if (_currentTime > Description.PeriodTime)
            {
                _currentTime = 0.0;
                if (_countDamaged >= Description.Count)
                {
                    Complete();
                    return;
                }
                _countDamaged++;
                if (!_blankShot)
                {
                    HitTarget((int)ResultDamage(Target, Description.Damage));
                }
            }
            _currentTime += deltaTime;
            CurrentPosition = TargetPosition();
            OnChangePosition?.Invoke(CurrentPosition);
        }

        // PORTED_RVA: 0x455a78c
        public Vector3 TargetPosition()
        {
            return _blankShot ? _missPosition : Target.PartPosition.GetValue(_partIndex);
        }

        // PORTED_RVA: 0x455aacc
        private void HitTarget(int damage)
        {
            IElementalAttackDescription attackType = _player.Context.References.ElementalDamageRules.GetAttackType(_weaponDescription, _ownerWeaponStack);
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddDouble("damage", damage);
            arguments.AddEntity("player", _player);
            arguments.AddEntity("target", Target);
            arguments.AddEntity("location", _location);
            arguments.AddDouble("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_player));
            _weaponDescription.TargetReward.Award(Target, _arguments);
            Target.AvatarDescription.TakeDamageReward.Award(Target, arguments);
            int realDamage = Target.Hit(damage, _sourcePosition, attackType, _weaponDescription, _hitState, Owner);
            arguments.AddDouble("real_damage", realDamage);
            _weaponDescription.TargetDurabilityPrice.Generate(_player, arguments);
            Target.ChangeArmorDurability(-(int)_weaponDescription.TargetDurabilityPrice.Generate(_player, arguments));
            _weaponDescription.SelfReward.Award(Owner, arguments);
        }

        // PORTED_RVA: 0x455a800
        private int CalculateDamage(CharacterModel target, bool critical)
        {
            int weaponDamage = (int)_player.Context.References.WeaponStatAmounts["damage"].Generate(_player, _weaponDescription, _ownerWeaponStack);
            float damage = StatsCalculatorHelper.GetWeaponDamageWithModifier(Owner, _weaponDescription, ResultDamage(target, weaponDamage), _arguments);
            if (critical)
            {
                damage *= (float)_weaponDescription.CriticalModifier.Generate(Owner, _arguments);
            }
            return (int)Math.Round(damage);
        }

        // PORTED_RVA: 0x455af50
        private float ResultDamage(CharacterModel target, int weaponDamage)
        {
            float armor = (float)target.Stats["armor"].GetAmount() * Description.Modifier;
            return (1f - armor / (armor + 1f)) * weaponDamage;
        }

        // PORTED_RVA: 0x455b0d4
        protected override void Disposed()
        {
            if (_leaveState != null)
            {
                _leaveState.Changed -= LeaveStateOnChanged;
            }
            _isFly = false;
        }
    }
}
