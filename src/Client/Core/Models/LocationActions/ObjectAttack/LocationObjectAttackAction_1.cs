// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.LocationObjectAttackAction`1
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Core.Models.LocationActions.ObjectAttack
{
    public abstract class LocationObjectAttackAction<TDescription> : LocationObjectAction<TDescription>
        where TDescription : LocationObjectAttackActionDescription
    {
        protected readonly WeaponDescription _weaponDescription;
        protected readonly CharacterModel _ownerCharacterModel;
        protected readonly IEntity _targetEntity;
        protected double _elapsedTime;
        protected bool _damaged;
        protected float _weaponDamage;
        private readonly Arguments _arguments;
        private readonly IPrimitiveProperty<Vector3> _positionProperty;

        // PORTED_RVA: 0x7458c24
        public Vector3 Position => _positionProperty.Value;

        // PORTED_RVA: 0x7458cc4
        // PORTED_RVA: 0x7458ccc
        public int HitState { get; private set; }

        // PORTED_RVA: 0x7458cd4
        // PORTED_RVA: 0x7458cdc
        public int CurrentIndexState { get; private set; }

        // PORTED_RVA: 0x7458ce4
        protected LocationObjectAttackAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
            _weaponDescription = context.References.Weapons[description.Weapon];
            _ownerCharacterModel = (CharacterModel)owner;
            _targetEntity = (IEntity)target;
            _arguments = new Arguments();

            if (_context.Player != null)
            {
                _arguments.AddDouble(
                    "fist_weapon_default_modifier_ts",
                    _context.Player.Get<ResourceCollection>("resources").Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
                _arguments.AddDouble(
                    "melee_weapon_default_modifier_ts",
                    _context.Player.Get<ResourceCollection>("resources").Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
                _arguments.AddDouble(
                    "range_weapon_default_modifier_ts",
                    _context.Player.Get<ResourceCollection>("resources").Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
                _arguments.AddEntity("player", _context.Player);
                _arguments.AddEntity("location", _context.LocationModel);
            }

            double dangerLevel = _weaponDescription.Danger.Generate(_context.Player, _arguments);
            _arguments.AddEntity("character", _ownerCharacterModel);
            _arguments.AddEntity("target", _targetEntity);
            _arguments.AddDouble("danger_level", dangerLevel);

            _positionProperty = description.IsTargetAttacks
                ? target.GetProperty<IPrimitiveProperty<Vector3>>("position")
                : owner.GetProperty<IPrimitiveProperty<Vector3>>("position");
        }

        // PORTED_RVA: 0x745933c
        protected override void OnStart()
        {
            _damaged = false;
            int currentStateIndex = _weaponDescription.HitStates.GetCurrentHitState();
            HitState = _weaponDescription.HitStates.HitStates[currentStateIndex];
            CurrentIndexState = currentStateIndex;
        }

        // PORTED_RVA: 0x74593cc
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_damaged)
            {
                if (_elapsedTime >= _weaponDescription.AttackDamageTime)
                {
                    if (HasTarget())
                    {
                        if (CheckMissRound())
                        {
                            HitBehaviour(Position, HasCritical());
                        }

                        WeaponsFatigue();
                    }

                    _ownerCharacterModel.AvatarDescription.AttackReward.Award(_ownerCharacterModel, _arguments);
                    _damaged = true;
                    _elapsedTime -= _weaponDescription.AttackDamageTime;
                }

                if (!_damaged)
                {
                    return;
                }
            }

            if (_elapsedTime >= _weaponDescription.AttackEndingTime)
            {
                Complete();
            }
        }

        protected abstract bool HasTarget();

        // PORTED_RVA: 0x745961c
        private bool HasCritical()
        {
            return _weaponDescription.CriticalCharacterRequirement.Check(_ownerCharacterModel, _arguments)
                && _weaponDescription.CriticalTargetRequirement.Check(_targetEntity, _arguments);
        }

        // PORTED_RVA: 0x745976c
        protected virtual void HitBehaviour(Vector3 sourcePosition, bool critical)
        {
            HitTargetBehaviour((CharacterModel)_target, sourcePosition, critical);
        }

        // PORTED_RVA: 0x745981c
        protected void HitTargetBehaviour(CharacterModel target, Vector3 sourcePosition, bool critical)
        {
            _arguments.Set("target", target);
            _arguments.Set("player", _context.Player);
            _arguments.Set("location", _context.LocationModel);
            _arguments.Set("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_context.Player));

            int damage = CalculateDamage(_weaponDescription, target, critical);
            TrackLocationObjectDamage();

            _arguments.Set("damage", damage);
            _weaponDescription.TargetReward.Award(target);
            target.AvatarDescription.TakeDamageReward.Award(target, _arguments);

            int realDamage = target.Hit(
                damage,
                sourcePosition,
                _context.References.ElementalDamageRules.GetAttackType(_weaponDescription, null),
                _weaponDescription,
                HitState,
                _ownerCharacterModel,
                HitSource.Occasionally);

            _arguments.Set("real_damage", realDamage);
            target.ChangeArmorDurability(-(int)_weaponDescription.TargetDurabilityPrice.Generate(_context.Player, _arguments), true);
            HitAttackSelfReward(_arguments);
        }

        // PORTED_RVA: 0x7459dc4
        private void TrackLocationObjectDamage()
        {
            if (_owner != _context.Player.Character || _weaponDamage <= 0f)
            {
                return;
            }

            if (!_context.References.InventoryStacks.TryGetValue(_weaponDescription.Id, out InventoryStackDescription stackDescription))
            {
                return;
            }

            if (this is MineLocationObjectRadiusAttackAction)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.TrackPlayerCustomDamageAndDealDamage(
                    "land_mine_weapon",
                    (int)Math.Round(_weaponDamage));
            }

            if (stackDescription.ThrowData != null)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.TrackPlayerCustomDamageAndDealDamage(
                    "throwing_weapon",
                    (int)Math.Round(_weaponDamage));
            }
        }

        // PORTED_RVA: 0x745a0c4
        protected virtual void HitAttackSelfReward(Arguments arguments)
        {
            _weaponDescription.SelfReward.Award(_ownerCharacterModel, arguments);
        }

        // PORTED_RVA: 0x745a180
        private int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            _weaponDamage = _context.References.WeaponStatAmounts["damage"].Generate(_context.Player, weapon, null);
            int reducedDamage = AttackHelper.ApplyArmorReduction(_weaponDamage, target, _weaponDescription);
            float modifiedDamage = StatsCalculatorHelper.GetWeaponDamageWithModifier(_ownerCharacterModel, weapon, reducedDamage, _arguments);
            if (critical)
            {
                modifiedDamage *= (float)weapon.CriticalModifier.Generate(_ownerCharacterModel, _arguments);
            }

            return (int)Math.Round(modifiedDamage);
        }

        // PORTED_RVA: 0x745a430
        private void WeaponsFatigue()
        {
            _weaponDescription.WeaponFatigueReward.Award(_ownerCharacterModel, _arguments);
        }

        // PORTED_RVA: 0x745a4ec
        private bool CheckMissRound()
        {
            return _weaponDescription.WeaponRoundRequirement.Check(_ownerCharacterModel, _arguments);
        }

        // PORTED_RVA: 0x745a5a4
        protected bool CheckWalls(Vector3 targetPosition, Vector3 sourcePosition)
        {
            Vector3 direction = (targetPosition - sourcePosition).normalized;
            float distance = Vector3.Distance(sourcePosition, targetPosition);
            Ray ray = new Ray(sourcePosition + Vector3.up * 0.6f, direction);
            return Physics.Raycast(ray, out RaycastHit hitInfo, distance, LayerMask.GetMask("AttackCollider"))
                && hitInfo.distance <= distance;
        }

        // PORTED_RVA: 0x745a8dc
        protected override void Disposed()
        {
        }
    }
}
