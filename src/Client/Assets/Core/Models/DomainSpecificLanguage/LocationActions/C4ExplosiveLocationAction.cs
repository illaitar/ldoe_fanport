// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.C4ExplosiveLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class C4ExplosiveLocationAction : LocationActionBase<SiegeC4LocationActionDescription>
    {
        private readonly LocationModel _location;
        private readonly SiegeC4LocationActionDescription _description;
        private readonly WeaponDescription _weaponDescription;
        private readonly ObjectHealthComponentDescription _health;
        private readonly LocationObjectModel _target;
        private readonly ITriggerComponentDescription _objectTrigger;
        private readonly float _buildingDamageDelay;
        private readonly float _charactersDamageDelay;
        private double _currentTime;
        private bool _buildingDamage;
        private bool _charactersDamage;
        private Player _player;
        private Arguments.Arguments _arguments;
        private int _hitState;

        // PORTED_RVA: 0x452f84c
        // PORTED_RVA: 0x452f8fc
        public event Action<bool> OnBeforeHit;

        // PORTED_RVA: 0x452f9ac
        public CharacterModel Owner { get; }

        // PORTED_RVA: 0x452f9b4
        public Vector3 Position { get; }

        // PORTED_RVA: 0x452f9c0
        public float Rotation { get; }

        // PORTED_RVA: 0x452f9c8
        public C4ExplosiveLocationAction(
            SiegeC4LocationActionDescription description,
            BattleContext context,
            CharacterModel owner,
            LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _description = description;
            Owner = owner;
            _player = context.Player;
            _location = context.LocationModel;
            _target = target;
            _health = _target.Description.Components.Get<ObjectHealthComponentDescription>("object_health");
            _objectTrigger = _target.Description.Components.Get<ITriggerComponentDescription>("location_trigger");
            Position = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Rotation = _target.GetProperty<IPrimitiveProperty<Vector3>>("rotation").Value.y;
            _buildingDamageDelay = description.BuildingDamageDelay;
            _charactersDamageDelay = description.CharactersDamageDelay;
            _weaponDescription = _player.References.Weapons[description.WeaponId];
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", _location);
            _hitState = _weaponDescription.HitStates.HitStates[_weaponDescription.HitStates.GetCurrentHitState()];
        }

        // PORTED_RVA: 0x452fddc
        protected override void OnInit()
        {
            _currentTime = 0.0;
            _buildingDamage = true;
        }

        // PORTED_RVA: 0x452fdec
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x452fdf0
        public override void Update(double deltaTime)
        {
            if (_buildingDamage)
            {
                _currentTime += deltaTime;
                if (_currentTime > _buildingDamageDelay)
                {
                    int weaponDamage = (int)WeaponDamage();
                    if (OnBeforeHit != null)
                    {
                        OnBeforeHit.Invoke(_health.GetAmount(_location, _target) <= weaponDamage);
                    }

                    if (_health.Change(_location, _target, -weaponDamage, DamageSource.Other) <= 0)
                    {
                        _objectTrigger.SetTrigger(_location, _target, true);
                    }

                    _currentTime = 0.0;
                    _buildingDamage = false;
                    _charactersDamage = true;
                    _description.MakeReward.Award(_location);
                }
            }

            if (_charactersDamage)
            {
                _currentTime += deltaTime;
                if (_currentTime > _charactersDamageDelay)
                {
                    _charactersDamage = false;
                    Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
                    arguments.AddEntity("player", _player);
                    arguments.AddEntity("location", _location);
                    foreach (CharacterModel target in FindEnemies(Position))
                    {
                        if (target.IsDead)
                        {
                            return;
                        }

                        int damage = CalculateDamage(target);
                        IElementalAttackDescription attackType = _player.References.ElementalDamageRules.GetAttackType(_weaponDescription, null);
                        arguments.Set("damage", damage);
                        arguments.Set("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_player));
                        _weaponDescription.TargetReward.Award(target, _arguments);
                        target.AvatarDescription.TakeDamageReward.Award(target, arguments);
                        target.Hit(damage, Position, attackType, _weaponDescription, _hitState, Owner, HitSource.Occasionally);
                    }
                    arguments.Release();
                }
            }
        }

        // PORTED_RVA: 0x4530b80
        private int CalculateDamage(CharacterModel target)
        {
            int damage = AttackHelper.ApplyArmorReduction(WeaponDamage(), target, _weaponDescription);
            return (int)Math.Round(StatsCalculatorHelper.GetWeaponDamageWithModifier(Owner, _weaponDescription, damage, _arguments));
        }

        // PORTED_RVA: 0x4530538
        private float WeaponDamage()
        {
            return _player.Context.References.WeaponStatAmounts["damage"].Generate(_player, _weaponDescription, null, null);
        }

        // PORTED_RVA: 0x4530644
        private List<CharacterModel> FindEnemies(Vector3 sourcePosition)
        {
            List<CharacterModel> result = new List<CharacterModel>();
            float range = _player.Context.References.WeaponStatAmounts["attack_range"].Generate(_player, _weaponDescription, null, null);
            float sqrRange = range * range;
            CharacterModel playerCharacter = _player.Character;
            if (CheckAlive(playerCharacter) && CheckDistance(playerCharacter.Position, sourcePosition, sqrRange))
            {
                result.Add(playerCharacter);
            }

            foreach (CharacterModel character in _location.Characters)
            {
                if (CheckAlive(character) && CheckDistance(character.Position, sourcePosition, sqrRange))
                {
                    result.Add(character);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4530cc0
        private bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius)
        {
            return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
        }

        // PORTED_RVA: 0x4530c8c
        private bool CheckAlive(CharacterModel character)
        {
            return !character.IsDead;
        }

        // PORTED_RVA: 0x4530cec
        protected override void Disposed()
        {
            _buildingDamage = false;
            _charactersDamage = false;
        }
    }
}
