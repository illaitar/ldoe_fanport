// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SiegeC4LocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SiegeC4LocationAction : LocationActionBase<SiegeC4LocationActionDescription>
    {
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly IBuilding _building;
        private readonly SiegeC4LocationActionDescription _description;
        private readonly WeaponDescription _weaponDescription;
        private readonly float _buildingDamageDelay;
        private readonly float _charactersDamageDelay;
        private readonly int _toolDamage;
        private double _currentTime;
        private bool _buildingDamage;
        private bool _charactersDamage;
        private Arguments.Arguments _arguments;
        private int _hitState;

        // PORTED_RVA: 0x45a0160
        // PORTED_RVA: 0x45a0210
        public event Action<bool> OnBeforeHit;

        public Vector3 Position
        {
            // PORTED_RVA: 0x45a02c0
            get;
            // PORTED_RVA: 0x45a02cc
            private set;
        }

        public CharacterModel Owner
        {
            // PORTED_RVA: 0x45a02d8
            get;
            // PORTED_RVA: 0x45a02e0
            private set;
        }

        public IBuilding Building
        {
            // PORTED_RVA: 0x45a02e8
            get => _building;
        }

        public float ExplosionDelay
        {
            // PORTED_RVA: 0x45a20a0
            get => _buildingDamageDelay + _charactersDamageDelay;
        }

        // PORTED_RVA: 0x45a02f0
        public SiegeC4LocationAction(SiegeC4LocationActionDescription description, Player player, LocationModel location, CharacterModel owner, IBuilding building, int toolDamage)
            : base(description, player.Context.BattleContext, owner, building)
        {
            _player = player;
            _location = location;
            _building = building;
            _toolDamage = toolDamage;
            _description = description;
            Owner = owner;
            Position = _location.GetWorldPosition(_building);
            _buildingDamageDelay = description.BuildingDamageDelay;
            _charactersDamageDelay = description.CharactersDamageDelay;
            _weaponDescription = _player.References.Weapons[description.WeaponId];
            _arguments = new Arguments.Arguments();
            ResourceCollection resources = _player.Get<ResourceCollection>("resources");
            _arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", _location);
            _hitState = _weaponDescription.HitStates.HitStates[_weaponDescription.HitStates.GetCurrentHitState()];
        }

        // PORTED_RVA: 0x45a06b8
        protected override void OnInit()
        {
            _currentTime = 0d;
            _buildingDamage = true;
            Owner.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45a078c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45a0790
        private void DamageFurnitureNearWall()
        {
            (int x1, int y1) = _location.BuilderModel.WallToFurnitureCoords(_building.X, _building.Y, 0);
            (int x2, int y2) = _location.BuilderModel.WallToFurnitureCoords(_building.X, _building.Y, 1);
            IBuilding furniture1 = GetFurnitureItem(x1, y1);
            if (furniture1 != null)
            {
                furniture1.DamageBuilding(_player, _location, _toolDamage, Owner == _player.Character, string.Empty, _weaponDescription.Id);
            }
            IBuilding furniture2 = GetFurnitureItem(x2, y2);
            if (furniture2 != null)
            {
                furniture2.DamageBuilding(_player, _location, _toolDamage, Owner == _player.Character, string.Empty, _weaponDescription.Id);
            }
        }

        // PORTED_RVA: 0x45a0c54
        private IBuilding GetFurnitureItem(int x, int y)
        {
            foreach (IFurnitureBuilding item in _location.BuilderModel.Furnitures)
            {
                if (item.X == x && item.Y == y)
                {
                    return item;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x45a1080
        public override void Update(double deltaTime)
        {
            if (_buildingDamage)
            {
                _currentTime += deltaTime;
                if (_currentTime > _buildingDamageDelay)
                {
                    if (OnBeforeHit != null)
                    {
                        OnBeforeHit.Invoke(_building.GetHealth(_location) <= _toolDamage);
                    }
                    _currentTime = 0d;
                    _buildingDamage = false;
                    _charactersDamage = true;
                    _description.MakeReward.Award(_location);
                    bool isWall = _location.BuilderModel.Walls.ContainsBuilding(_building);
                    _building.DamageBuilding(_player, _location, _toolDamage, Owner == _player.Character, string.Empty, _weaponDescription.Id);
                    if (isWall)
                    {
                        DamageFurnitureNearWall();
                    }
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
                    List<CharacterModel> enemies = FindEnemies(Position);
                    foreach (CharacterModel enemy in enemies)
                    {
                        if (enemy.IsDead)
                        {
                            return;
                        }
                        int damage = CalculateDamage(enemy);
                        IElementalAttackDescription attackType = _player.References.ElementalDamageRules.GetAttackType(_weaponDescription, null);
                        arguments.Set("damage", damage);
                        arguments.Set("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_player));
                        _weaponDescription.TargetReward.Award(enemy, arguments);
                        enemy.AvatarDescription.TakeDamageReward.Award(enemy, arguments);
                        enemy.Hit(damage, Position, attackType, _weaponDescription, _hitState, Owner, HitSource.Occasionally);
                    }
                    arguments.Release();
                }
            }
        }

        // PORTED_RVA: 0x45a191c
        private List<CharacterModel> FindEnemies(Vector3 sourcePosition)
        {
            List<CharacterModel> result = new List<CharacterModel>();
            float radius = GetDamageRadius();
            float sqrRadius = radius * radius;
            CharacterModel playerCharacter = _player.Character;
            if (CheckAlive(playerCharacter) && CheckDistance(playerCharacter.Position, sourcePosition, sqrRadius))
            {
                result.Add(playerCharacter);
            }
            foreach (CharacterModel character in _location.Characters)
            {
                if (CheckAlive(character) && CheckDistance(character.Position, sourcePosition, sqrRadius))
                {
                    result.Add(character);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x45a1d80
        private int CalculateDamage(CharacterModel target)
        {
            float baseDamage = _player.References.WeaponStatAmounts["damage"].Generate(_player, _weaponDescription, null);
            int reducedDamage = AttackHelper.ApplyArmorReduction(baseDamage, target, _weaponDescription);
            float modifiedDamage = StatsCalculatorHelper.GetWeaponDamageWithModifier(Owner, _weaponDescription, reducedDamage, _arguments);
            return (int)Math.Round(modifiedDamage);
        }

        // PORTED_RVA: 0x45a1f94
        public float GetDamageRadius()
        {
            return _player.References.WeaponStatAmounts["attack_range"].Generate(_player, _weaponDescription, null);
        }

        // PORTED_RVA: 0x45a20ac
        private bool CheckAlive(CharacterModel character)
        {
            return !character.IsDead;
        }

        // PORTED_RVA: 0x45a20e0
        private bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius)
        {
            return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
        }

        // PORTED_RVA: 0x45a210c
        protected override void Disposed()
        {
            _buildingDamage = false;
            _charactersDamage = false;
        }
    }
}
