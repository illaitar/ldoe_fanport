// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponAttackLocationAction`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;
using AvatarDescription = Assets.Core.Models.Avatar.AvatarDescription;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponAttackLocationAction<TDescription> : LocationActionBase<TDescription>, IWeaponAttackLocationAction, ILocationAction, ISerializableObject
        where TDescription : WeaponAttackLocationActionDescription
    {
        private const string RangeWeaponTag = "range";
        private const string MeleeWeaponTag = "melee";
        protected readonly BattleContext _context;
        protected double _elapsedTime;
        protected float _attackDamageTime;
        protected float _attackEndingTime;
        protected float _weaponDamage;
        protected bool _isFollowTargetRotation;
        protected readonly AvatarDescription _avatarDescription;
        protected readonly WeaponDescription _weaponDescription;
        protected WeaponInventoryStack _weaponStack;
        private const double FRAME_DURATION = 0.033d;
        protected readonly Player _player;
        protected readonly LocationModel _location;
        protected readonly bool _isPlayer;
        protected readonly Arguments.Arguments WeaponAttackArguments;
        private readonly IState _cancelState;
        private readonly WeaponItemDescription _weaponItem;
        private readonly bool _isWeaponOverrided;

        // PORTED_RVA: 0x7f46cc8
        // PORTED_RVA: 0x7f46d64
        public event Action OnCancelled;

        // PORTED_RVA: 0x7f46e00
        // PORTED_RVA: 0x7f46e9c
        public event Action OnMissRound;

        // PORTED_RVA: 0x7f46f38
        // PORTED_RVA: 0x7f46fd4
        public event Action OnBreakWeapon;

        // PORTED_RVA: 0x7f47070
        // PORTED_RVA: 0x7f4710c
        public event WeaponAttackActionHandler OnHit;

        public WeaponDescription Weapon
        {
            // PORTED_RVA: 0x7f471a8
            get => _weaponDescription;
        }

        public WeaponInventoryStack WeaponStack
        {
            // PORTED_RVA: 0x7f471b0
            get => _weaponStack;
        }

        public float AttackDamageTime
        {
            // PORTED_RVA: 0x7f471b8
            get => _attackDamageTime;
        }

        public float AttackEndingTime
        {
            // PORTED_RVA: 0x7f471c0
            get => _attackEndingTime;
        }

        // PORTED_RVA: 0x7f471c8
        // PORTED_RVA: 0x7f471d0
        public int HitState { get; private set; }

        // PORTED_RVA: 0x7f471d8
        // PORTED_RVA: 0x7f471e0
        public int CurrentIndexState { get; protected set; }

        // PORTED_RVA: 0x7f471e8
        // PORTED_RVA: 0x7f471f0
        public CharacterModel Target { get; protected set; }

        // PORTED_RVA: 0x7f471f8
        public CharacterModel Character { get; }

        // PORTED_RVA: 0x7f47200
        // PORTED_RVA: 0x7f47208
        public WeaponState WeaponSwitchedState { get; protected set; }

        // PORTED_RVA: 0x7f47210
        public IDamageableTarget DamageableTarget { get; }

        public bool IsObjectTarget
        {
            // PORTED_RVA: 0x7f47218
            get => DamageableTarget != null;
        }

        public bool HasAnyTarget
        {
            // PORTED_RVA: 0x7f47228
            get => Target != null || DamageableTarget != null;
        }

        // PORTED_RVA: 0x7f47248
        // PORTED_RVA: 0x7f47250
        public bool CastCompleted { get; protected set; }

        // PORTED_RVA: 0x7f47258
        protected WeaponAttackLocationAction(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _player = context.Player;
            _location = context.LocationModel;
            Target = target as CharacterModel;
            Character = (CharacterModel)owner;
            if (Target == null && target is IDamageableTarget damageableTarget)
            {
                DamageableTarget = damageableTarget;
            }

            CastCompleted = false;
            _isWeaponOverrided = !string.IsNullOrEmpty(description.OverrideWeaponId);
            _weaponDescription = _isWeaponOverrided
                ? context.References.Weapons[description.OverrideWeaponId]
                : Character.Weapon;
            _weaponItem = Character.GetCurrentWeaponItemDescription();
            _isPlayer = Character == _player.Character;
            _avatarDescription = Character.AvatarDescription;
            _weaponStack = Character.WeaponStack as WeaponInventoryStack;
            WeaponAttackArguments = StatsCalculatorHelper.GetWeaponAttackArguments(Character, Target);
            WeaponAttackArguments.AddDouble("danger_level", _weaponDescription.Danger.Generate(_player, WeaponAttackArguments));
            _cancelState = Character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x7f47780
        private void OnCancelChanged(IState state)
        {
            OnCancelled?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x7f477c4
        protected override void OnInit()
        {
            CurrentIndexState = _weaponDescription.HitStates.GetCurrentHitState();
            HitState = _weaponDescription.HitStates.HitStates[CurrentIndexState];
            Character.States.Deactivate("default");
            Character.States.Activate("attacking");
            float attackSpeedModifier = StatsCalculatorHelper.GetAttackSpeedModifier(Character, _weaponDescription, _weaponStack, WeaponAttackArguments);
            _attackDamageTime = GetAttackDamageTime() / attackSpeedModifier;
            _attackEndingTime = GetAttackEndingTime() / attackSpeedModifier;
            double prevNextAttackTs = Character.NextAttackTs;
            Character.SetNextAttackTs(_context.TsNow.Now + (_attackDamageTime + _attackEndingTime));
            _isFollowTargetRotation = true;
            Character.WeaponCell.StackAdded += OnWeaponCellChanged;
            Character.WeaponCell.StackRemoved += OnWeaponCellChanged;
            double delta = Math.Max(0.0, _context.TsNow.Now - prevNextAttackTs);
            if (delta <= FRAME_DURATION * 2.0)
            {
                Character.SetNextAttackTs(Character.NextAttackTs - delta);
                Update(delta);
            }
        }

        // PORTED_RVA: 0x7f47cd0
        protected float GetAttackEndingTime()
        {
            if (Description.OverrideAttackEndingTime > 0.0)
            {
                return (float)Description.OverrideAttackEndingTime;
            }

            return _weaponDescription.AttackEndingTime;
        }

        // PORTED_RVA: 0x7f47d24
        protected float GetAttackDamageTime()
        {
            if (Description.OverrideAttackDamageTime > 0.0)
            {
                return (float)Description.OverrideAttackDamageTime;
            }

            return _weaponDescription.AttackDamageTime;
        }

        // PORTED_RVA: 0x7f47d7c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x7f47d80
        protected float GetAttackRange()
        {
            return StatsCalculatorHelper.GetAttackRange(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f47d94
        protected virtual float GetWeaponDamage(WeaponDescription weapon)
        {
            return StatsCalculatorHelper.GetWeaponDamage(_player, weapon, _weaponStack, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f47da8
        public float GetAttackSpeedModifier()
        {
            return StatsCalculatorHelper.GetAttackSpeedModifier(Character, _weaponDescription, _weaponStack, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f47dc0
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            LookAtTarget();
            if (!CastCompleted)
            {
                if (_elapsedTime < _attackDamageTime)
                {
                    CallOnUpdate(deltaTime);
                    return;
                }

                ProcessAttackCast();
                CastCompleted = true;
            }

            if (_elapsedTime >= _attackEndingTime)
            {
                ProcessAttackEnding();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x7f47e78
        private void ProcessAttackEnding()
        {
            _elapsedTime -= _attackEndingTime;
            Character.SetNextAttackTs(Character.NextAttackTs - _elapsedTime);
            Complete();
        }

        // PORTED_RVA: 0x7f47ed4
        private void ProcessAttackCast()
        {
            MakeHit();
            _weaponDescription.SelfReward.Award(Character, WeaponAttackArguments);
            _elapsedTime -= _attackDamageTime;
        }

        // PORTED_RVA: 0x7f47fc8
        private void MakeHit()
        {
            if (HasTarget() && !CheckWalls(GetTargetPosition(), Character.Position))
            {
                if (!CheckHitTheTarget())
                {
                    DecreaseDurability();
                    WeaponsFatigue();
                    OnMissRound?.Invoke();
                    OnHit?.Invoke(false, true);
                    MissShot();
                    return;
                }

                ProcessHit();
                return;
            }

            OnHit?.Invoke(false, true);
            MissShot();
        }

        // PORTED_RVA: 0x7f480f4
        protected virtual void ProcessHit()
        {
            bool critical = HasCritical();
            OnHit?.Invoke(critical, false);
            if (DamageableTarget == null)
            {
                HitBehaviour(Character.Position, _weaponDescription, HitState, critical);
            }
            else
            {
                HitObjectBehaviour(Character.Position, _weaponDescription, critical);
            }

            DecreaseDurability();
            WeaponsFatigue();
            _isFollowTargetRotation = false;
        }

        // PORTED_RVA: 0x7f481d8
        private void ProcessMiss()
        {
            DecreaseDurability();
            WeaponsFatigue();
            OnMissRound?.Invoke();
            OnHit?.Invoke(false, true);
            MissShot();
        }

        // PORTED_RVA: 0x7f48248
        private void OnWeaponCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            OnWeaponSwitched();
        }

        // PORTED_RVA: 0x7f4827c
        protected void OnWeaponSwitched()
        {
            if (WeaponSwitchedState != WeaponState.Broken)
            {
                WeaponSwitchedState = WeaponState.Switched;
                Complete();
            }
        }

        // PORTED_RVA: 0x7f482a4
        public virtual Vector3 GetTargetPosition()
        {
            if (DamageableTarget == null)
            {
                return Target.Position;
            }

            if (DamageableTarget is LocationObjectModel locationObject &&
                locationObject.TryGetProperty("follow_target_transform", out IPrimitiveProperty<Transform> followTransform))
            {
                return followTransform.Value.position;
            }

            return DamageableTarget.Position;
        }

        // PORTED_RVA: 0x7f48478
        protected virtual bool HasCritical()
        {
            if (DamageableTarget != null)
            {
                return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments);
            }

            return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments) &&
                   _weaponDescription.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f48618
        protected virtual bool HasTarget()
        {
            if (DamageableTarget == null)
            {
                if (Target == null || Target.Stats["health"].GetAmount() <= 0.0)
                {
                    return false;
                }
            }
            else if (DamageableTarget.IsDead)
            {
                return false;
            }

            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x7f48800
        protected virtual void DecreaseDurability()
        {
            if (_weaponStack == null)
            {
                return;
            }

            int durabilityPrice = _weaponDescription.GetDurabilityPrice(_player);
            _weaponStack.ChangeDurability(-durabilityPrice);
            if (_weaponStack.Durability < 1 && _weaponStack.Description.Brokeable)
            {
                WeaponSwitchedState = WeaponState.Broken;
                MakeWeaponBreak();
            }
        }

        // PORTED_RVA: 0x7f488e8
        protected void MakeWeaponBreak()
        {
            OnBreakWeapon?.Invoke();
        }

        // PORTED_RVA: 0x7f48904
        private void CheckAndSwitchWeapon()
        {
            if (_weaponItem != null && _weaponItem.SwitchWeaponAfterHitRequirement.Check(Character, Character.Context.Arguments))
            {
                Character.TryToSwitchWeapon();
            }
        }

        // PORTED_RVA: 0x7f489f8
        protected virtual void LookAtTarget()
        {
            Character.ClearDpadSpeed();
            if (!_isFollowTargetRotation || !_weaponDescription.LookAtTarget || (Target == null && DamageableTarget == null))
            {
                return;
            }

            Vector3 direction = (GetTargetPosition() - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x7f48b8c
        protected void WeaponsFatigue()
        {
            _weaponDescription.WeaponFatigueReward.Award(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f48c48
        protected virtual void MissShot()
        {
        }

        // PORTED_RVA: 0x7f48c4c
        protected virtual bool CheckHitTheTarget()
        {
            return _weaponDescription.WeaponRoundRequirement.Check(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x7f48d04
        protected void CallHit(bool critical, bool blankShot)
        {
            OnHit?.Invoke(critical, blankShot);
        }

        // PORTED_RVA: 0x7f48d28
        protected void CallMissRound()
        {
            OnMissRound?.Invoke();
        }

        // PORTED_RVA: 0x7f48d44
        protected virtual void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            HitTargetBehaviour(Target, sourcePosition, weaponDescription, hitState, critical);
        }

        // PORTED_RVA: 0x7f48d6c
        protected virtual void HitObjectBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, bool critical)
        {
            float weaponDamage = GetWeaponDamage(weaponDescription);
            if (critical)
            {
                weaponDamage *= (float)weaponDescription.CriticalModifier.Generate(Character, WeaponAttackArguments);
            }

            DamageableTarget.ApplyDamage((int)Math.Round(weaponDamage));
        }

        // PORTED_RVA: 0x7f48f98
        protected virtual bool CheckWalls(Vector3 targetPosition, Vector3 sourcePosition)
        {
            if (!Description.CheckWalls)
            {
                return false;
            }

            Vector3 direction = (targetPosition - sourcePosition).normalized;
            float distance = Vector3.Distance(targetPosition, sourcePosition);
            Ray ray = new Ray(sourcePosition + Vector3.up * 0.6f, direction);
            int mask = LayerMask.GetMask("AttackCollider");
            if (Physics.Raycast(ray, out RaycastHit hit, distance, mask) && hit.distance <= distance)
            {
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x7f492e8
        protected int HitTargetBehaviour(CharacterModel target, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical, bool needSelfReward = true)
        {
            WeaponAttackArguments.Set("target", target);
            WeaponAttackArguments.Set("cleanliness_penalty", weaponDescription.CleanlinessPenalty.Generate(_player));
            int damage = CalculateDamage(weaponDescription, target, critical);
            WeaponAttackArguments.Set("damage", damage);
            weaponDescription.TargetReward.Award(target, WeaponAttackArguments);
            target.AvatarDescription.TakeDamageReward.Award(target, WeaponAttackArguments);
            IElementalAttackDescription attackType = GetAttackType(weaponDescription);
            HitSource hitSource = Character == _context.Player.Character ? HitSource.Player : HitSource.Enemy;
            int realDamage = target.Hit(damage, sourcePosition, attackType, weaponDescription, hitState, Character, hitSource, critical);
            TrackPlayerWeaponGetDamage(target.Id, realDamage);
            TrackPlayerWeaponDealDamage();
            WeaponAttackArguments.Set("real_damage", realDamage);
            int armorDurability = (int)weaponDescription.TargetDurabilityPrice.Generate(_context.Player, WeaponAttackArguments);
            target.ChangeArmorDurability(-armorDurability);
            if (needSelfReward)
            {
                HitAttackSelfReward(weaponDescription, damage, WeaponAttackArguments);
            }

            return realDamage;
        }

        // PORTED_RVA: 0x7f497ec
        private void TrackPlayerWeaponGetDamage(string targetId, int delta)
        {
            if (targetId == _context.Player.Character.Id)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("damage_get", delta);
            }
        }

        // PORTED_RVA: 0x7f498b8
        private void TrackPlayerWeaponDealDamage()
        {
            if (_weaponStack == null || Character.Id != _context.Player.Character.Id || _weaponDamage <= 0f)
            {
                return;
            }

            int roundedDamage = (int)Math.Round(_weaponDamage);
            _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("damage_deal", roundedDamage);
            if (_weaponStack.Description.Tags.Contains(MeleeWeaponTag))
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("melee_weapon", roundedDamage);
            }

            if (_weaponStack.Description.Tags.Contains(RangeWeaponTag))
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("range_weapon", roundedDamage);
            }
        }

        // PORTED_RVA: 0x7f49b8c
        protected IElementalAttackDescription GetAttackType(WeaponDescription weaponDescription)
        {
            if (!_isWeaponOverrided)
            {
                return Character.ElementalAttack;
            }

            return _player.Context.References.ElementalDamageRules.GetAttackType(weaponDescription, null);
        }

        // PORTED_RVA: 0x7f49bd8
        protected virtual void HitAttackSelfReward(WeaponDescription weaponDescription, int damage, Arguments.Arguments arguments)
        {
            weaponDescription.SelfReward.Award(Character, arguments);
        }

        // PORTED_RVA: 0x7f49c9c
        protected virtual int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            _weaponDamage = GetWeaponDamage(weapon);
            float armorPenetration = (float)weapon.ArmorPenetrationModifier.Generate(target);
            float targetArmor = GetTargetArmor(target);
            float damageModifier = GetDamageModifier(0.06f, (1f - armorPenetration) * targetArmor, _weaponDamage);
            float damage = StatsCalculatorHelper.GetWeaponDamageWithModifier(Character, weapon, _weaponDamage * (1f - damageModifier), WeaponAttackArguments);
            if (critical)
            {
                damage *= (float)weapon.CriticalModifier.Generate(Character, WeaponAttackArguments);
            }

            if (Description.UseMercenaryFormula && Description.MinDamageRequirement.Check(Character, WeaponAttackArguments) && damage < 1f)
            {
                damage = 1f;
            }

            return (int)Math.Round(damage);
        }

        // PORTED_RVA: 0x7f49fc8
        private float GetDamageModifier(float modifier, float targetArmor, float weaponDamage)
        {
            if (!Description.UseMercenaryFormula)
            {
                return modifier * targetArmor / (modifier * targetArmor + 1f);
            }

            return targetArmor / (weaponDamage * 5f + targetArmor);
        }

        // PORTED_RVA: 0x7f4a010
        protected virtual float GetTargetArmor(CharacterModel target)
        {
            return (float)target.Stats["armor"].GetAmount();
        }

        // PORTED_RVA: 0x7f4a150
        protected override void Completed()
        {
            CheckAndSwitchWeapon();
            Character.WeaponCell.StackAdded -= OnWeaponCellChanged;
            Character.WeaponCell.StackRemoved -= OnWeaponCellChanged;
            _cancelState.Changed -= OnCancelChanged;
            Character.States.Deactivate("attacking");
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x7f4a4d4
        protected override void Disposed()
        {
            WeaponAttackArguments.Release();
        }

        // PORTED_RVA: 0x7f4a4f4
        private void DebugDrawRaycast(Vector3 sourcePosition, Vector3 direction)
        {
            float range = _player.Context.References.WeaponStatAmounts["attack_range"].Generate(_player, _weaponDescription, _weaponStack);
            Debug.DrawLine(sourcePosition + Vector3.up * 0.6f, sourcePosition + direction * range);
        }
    }
}
