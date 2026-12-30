// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterFreeWeaponAttackLocationAction`1
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterFreeWeaponAttackLocationAction<TDescription> : LocationActionBase<TDescription> where TDescription : CharacterFreeWeaponAttackLocationActionDescription
    {
        private readonly BattleContext _context;
        private double _elapsedTime;
        private float _attackDamageTime;
        private float _attackEndingTime;
        private float _weaponDamage;
        private readonly WeaponDescription _weaponDescription;
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly Arguments.Arguments WeaponAttackArguments;

        // PORTED_RVA: 0x813e284
        public WeaponDescription Weapon => _weaponDescription;

        public int HitState
        {
            // PORTED_RVA: 0x813e28c
            get;
            // PORTED_RVA: 0x813e294
            private set;
        }

        public int CurrentIndexState
        {
            // PORTED_RVA: 0x813e29c
            get;
            // PORTED_RVA: 0x813e2a4
            protected set;
        }

        public CharacterModel Target
        {
            // PORTED_RVA: 0x813e2ac
            get;
            // PORTED_RVA: 0x813e2b4
            protected set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x813e2bc
            get;
        }

        public bool CastCompleted
        {
            // PORTED_RVA: 0x813e2c4
            get;
            // PORTED_RVA: 0x813e2cc
            private set;
        }

        // PORTED_RVA: 0x813e2d4
        protected CharacterFreeWeaponAttackLocationAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _player = _context.Player;
            _location = _context.LocationModel;
            Target = target as CharacterModel;
            Character = (CharacterModel)owner;
            CastCompleted = false;
            _weaponDescription = _context.References.Weapons[description.WeaponId];
            WeaponAttackArguments = StatsCalculatorHelper.GetWeaponAttackArguments(Character, Target);
            WeaponAttackArguments.Set("danger_level", _weaponDescription.Danger.Generate(_player, WeaponAttackArguments));
        }

        // PORTED_RVA: 0x813e518
        protected override void OnInit()
        {
            CurrentIndexState = _weaponDescription.HitStates.GetCurrentHitState();
            HitState = _weaponDescription.HitStates.HitStates[CurrentIndexState];
            float attackSpeedModifier = StatsCalculatorHelper.GetAttackSpeedModifier(Character, _weaponDescription, null, WeaponAttackArguments);
            _attackDamageTime = _weaponDescription.AttackDamageTime / attackSpeedModifier;
            _attackEndingTime = _weaponDescription.AttackEndingTime / attackSpeedModifier;
        }

        // PORTED_RVA: 0x813e5f8
        protected float GetAttackEndingTime()
        {
            return _weaponDescription.AttackEndingTime;
        }

        // PORTED_RVA: 0x813e610
        protected float GetAttackDamageTime()
        {
            return _weaponDescription.AttackDamageTime;
        }

        // PORTED_RVA: 0x813e628
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x813e62c
        protected virtual float GetWeaponDamage(WeaponDescription weapon)
        {
            return _player.Context.References.WeaponStatAmounts["damage"].Generate(_player, weapon, null, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x813e644
        public float GetAttackSpeedModifier()
        {
            float speed = Character.Context.References.WeaponStatAmounts["attack_speed"].Generate(Character.Context.Player, _weaponDescription, null, WeaponAttackArguments);
            return (float)(Character.Stats["attack_speed_modifier"].GetAmount() * speed);
        }

        // PORTED_RVA: 0x813e660
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!CastCompleted && _elapsedTime >= _attackDamageTime)
            {
                ProcessAttackCast();
                CastCompleted = true;
            }

            if (CastCompleted && _elapsedTime >= _attackEndingTime)
            {
                ProcessAttackEnding();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x813e734
        private void ProcessAttackEnding()
        {
            _elapsedTime -= _attackEndingTime;
            Complete();
        }

        // PORTED_RVA: 0x813e758
        private void ProcessAttackCast()
        {
            MakeHit();
            _elapsedTime -= _attackDamageTime;
        }

        // PORTED_RVA: 0x813e78c
        private void MakeHit()
        {
            if (!HasTarget())
            {
                return;
            }

            if (CheckWalls(GetTargetPosition(), Character.Position))
            {
                return;
            }

            if (CheckHitTheTarget())
            {
                ProcessHit();
            }
            else
            {
                ProcessMiss();
            }

            WeaponsFatigue();
        }

        // PORTED_RVA: 0x813e8a4
        private void ProcessHit()
        {
            bool critical = HasCritical();
            HitBehavior(Character.Position, _weaponDescription, HitState, critical);
            DecreaseDurability();
        }

        // PORTED_RVA: 0x813e928
        private void ProcessMiss()
        {
            DecreaseDurability();
        }

        // PORTED_RVA: 0x813e94c
        public virtual Vector3 GetTargetPosition()
        {
            return Target.Position;
        }

        // PORTED_RVA: 0x813e96c
        protected virtual bool HasCritical()
        {
            return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments)
                && _weaponDescription.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x813eabc
        protected virtual bool HasTarget()
        {
            if (Target == null)
            {
                return false;
            }

            if (Target.Stats["health"].GetAmount() <= 0.0)
            {
                return false;
            }

            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x813ec28
        protected virtual void DecreaseDurability()
        {
        }

        // PORTED_RVA: 0x813ec2c
        protected void WeaponsFatigue()
        {
            _weaponDescription.WeaponFatigueReward.Award(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x813ece8
        protected virtual bool CheckHitTheTarget()
        {
            return _weaponDescription.AttackRequirement.Check(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x813eda0
        protected virtual void HitBehavior(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            HitTargetBehavior(Target, sourcePosition, weaponDescription, hitState, critical);
        }

        // PORTED_RVA: 0x813edc4
        protected virtual bool CheckWalls(Vector3 targetPosition, Vector3 sourcePosition)
        {
            Vector3 direction = (targetPosition - sourcePosition).normalized;
            float distance = Vector3.Distance(sourcePosition, targetPosition);
            int mask = LayerMask.GetMask("AttackCollider");
            return Physics.Raycast(sourcePosition + Vector3.up * 0.6f, direction.normalized, out RaycastHit hit, distance, mask)
                && hit.distance <= distance;
        }

        // PORTED_RVA: 0x813f0fc
        protected void HitTargetBehavior(CharacterModel target, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            WeaponAttackArguments.Set("target", target);
            WeaponAttackArguments.Set("cleanliness_penalty", weaponDescription.CleanlinessPenalty.Generate(_player));
            int damage = CalculateDamage(weaponDescription, target, critical);
            WeaponAttackArguments.Set("damage", damage);
            weaponDescription.TargetReward.Award(target, WeaponAttackArguments);
            target.AvatarDescription.TakeDamageReward.Award(target, WeaponAttackArguments);
            IElementalAttackDescription attackType = GetAttackType();
            HitSource hitSource = Character == _context.Player.Character ? HitSource.Player : HitSource.Enemy;
            int realDamage = target.Hit(damage, sourcePosition, attackType, weaponDescription, hitState, Character, hitSource, critical);
            WeaponAttackArguments.Set("real_damage", realDamage);
            OnTargetHit(target, realDamage);
            target.ChangeArmorDurability(-(int)weaponDescription.TargetDurabilityPrice.Generate(_context.Player, WeaponAttackArguments));
        }

        // PORTED_RVA: 0x813f5c8
        protected virtual void OnTargetHit(CharacterModel target, int delta)
        {
        }

        // PORTED_RVA: 0x813f5cc
        protected IElementalAttackDescription GetAttackType()
        {
            return _context.References.ElementalDamageRules.GetAttackType(_weaponDescription, null);
        }

        // PORTED_RVA: 0x813f604
        protected virtual int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            _weaponDamage = GetWeaponDamage(weapon);
            double armorPenetration = weapon.ArmorPenetrationModifier.Generate(target);
            float armor = (1f - (float)armorPenetration) * GetTargetArmor(target);
            float reducedDamage = _weaponDamage * (1f - GetDamageModifier(armor, _weaponDamage));
            float modifiedDamage = StatsCalculatorHelper.GetWeaponDamageWithModifier(Character, weapon, reducedDamage, WeaponAttackArguments);
            if (critical)
            {
                modifiedDamage *= (float)weapon.CriticalModifier.Generate(Character, WeaponAttackArguments);
            }

            return (int)Math.Round(modifiedDamage);
        }

        // PORTED_RVA: 0x813f888
        private float GetDamageModifier(float targetArmor, float weaponDamage)
        {
            return targetArmor / (weaponDamage * 5f + targetArmor);
        }

        // PORTED_RVA: 0x813f89c
        protected virtual float GetTargetArmor(CharacterModel target)
        {
            return (float)target.Stats["armor"].GetAmount();
        }

        // PORTED_RVA: 0x813f9dc
        protected override void Completed()
        {
        }

        // PORTED_RVA: 0x813f9e0
        protected override void Disposed()
        {
            WeaponAttackArguments.Release();
        }
    }
}
