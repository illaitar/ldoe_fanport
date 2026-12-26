// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AoeWeaponAttackLocationAction`1
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Core.Models.LocationActions.ObjectAttack;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class AoeWeaponAttackLocationAction<TDescription> : WeaponAttackLocationAction<TDescription>
        where TDescription : WeaponAttackLocationActionDescription
    {
        protected LocationObjectAoeInteractor LocationObjectAoeInteractor;
        protected BuildingAoeInteractor BuildingAoeInteractor;
        protected HashSet<CharacterModel> _targets;
        protected int _realDamageDealt;

        // PORTED_RVA: 0x876a6b0
        protected AoeWeaponAttackLocationAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _targets = new HashSet<CharacterModel>();
            LocationObjectAoeInteractor = new LocationObjectAoeInteractor(context);
            BuildingAoeInteractor = new BuildingAoeInteractor(context);
        }

        // PORTED_RVA: 0x876a7f4
        protected override void OnInit()
        {
            base.OnInit();
            LookAtTarget();
            FollowRotation();
        }

        // PORTED_RVA: 0x876a840
        protected override void HitBehaviour(
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            bool critical)
        {
            _realDamageDealt = 0;
            _targets = GetTargetsForHit(sourcePosition, weaponDescription, hitState);
            HashSet<CharacterModel> filtered = new HashSet<CharacterModel>(weaponDescription.SelfRewardFilter.GetFilteredOutCharacters(_targets));

            foreach (CharacterModel target in _targets)
            {
                bool hasCritical = HasCriticalForCurrentTarget(target);
                bool needSelfReward = filtered.Contains(target);
                _realDamageDealt += HitTargetBehaviour(target, sourcePosition, weaponDescription, hitState, hasCritical, needSelfReward);
            }

            if (Description.DestroyResourceObjects)
            {
                HitResourceObjects();
            }

            int damage = (int)Math.Round(GetWeaponDamage(weaponDescription));
            LocationObjectAoeInteractor.Interact(sourcePosition, weaponDescription, damage);

            if (Description.DamageBuildings)
            {
                int wallDamage = _context.References.AvatarsView[Character.AvatarDescription.Id].WallDamage;
                float radius = GetRadius();
                BuildingAoeInteractor.Interact(Character, sourcePosition, radius * radius, wallDamage);
            }
        }

        // PORTED_RVA: 0x876ad10
        protected override void ProcessHit()
        {
            bool critical = HasCritical();
            if (!IsObjectTarget)
            {
                HitBehaviour(Character.Position, Weapon, HitState, critical);
            }
            else
            {
                HitObjectBehaviour(Character.Position, Weapon, critical);
            }

            CallHit(critical, CheckBlankHit());
            DecreaseDurability();
            WeaponsFatigue();
            _isFollowTargetRotation = false;
        }

        // PORTED_RVA: 0x876ae2c
        protected virtual bool CheckBlankHit()
        {
            if (IsObjectTarget)
            {
                return false;
            }

            return _targets.Count < 1;
        }

        // PORTED_RVA: 0x876ae6c
        protected void HitResourceObjects()
        {
            Vector3 sourcePosition = GetSourcePositionForHitResourceObjects();
            float radius = GetRadius();
            float sqrRadius = radius * radius;

            foreach (ResourceObjectModel resourceObject in _context.LocationModel.ResourceObjects)
            {
                if (!Description.CheckResource(resourceObject.Description.Id))
                {
                    continue;
                }

                if ((resourceObject.Position - sourcePosition).sqrMagnitude <= sqrRadius)
                {
                    float rawDamage = _context.References.WeaponStatAmounts["damage"].Generate(_player, Weapon, null, _context.StandardArguments);
                    int damage = (int)Math.Round(rawDamage);
                    resourceObject.Amount = -damage;
                }
            }
        }

        // PORTED_RVA: 0x876b2ec
        protected virtual Vector3 GetSourcePositionForHitResourceObjects()
        {
            return GetTargetPosition();
        }

        protected abstract float GetRadius();

        // PORTED_RVA: 0x876b308
        protected virtual void FollowRotation()
        {
            _isFollowTargetRotation = false;
        }

        // PORTED_RVA: 0x876b310
        private bool HasCriticalForCurrentTarget(CharacterModel target)
        {
            if (!Weapon.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments))
            {
                return false;
            }

            return Weapon.CriticalTargetRequirement.Check(target, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x876b46c
        protected bool CheckEnemy(CharacterModel character)
        {
            if (Character == character)
            {
                return false;
            }

            return !character.IsDead;
        }

        // PORTED_RVA: 0x876b4b8
        private bool CheckAlive(CharacterModel character)
        {
            return !character.IsDead;
        }

        // PORTED_RVA: 0x876b4ec
        protected bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius, CharacterModel character = null)
        {
            if (character == null || character.Transport == null)
            {
                return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
            }

            TransportModel transport = character.Transport;
            if (transport.Driver == null)
            {
                return false;
            }

            float sqrDist;
            if (!transport.TransportDescription.UseExtents)
            {
                sqrDist = (transport.Driver.Position - sourcePosition).sqrMagnitude;
            }
            else
            {
                Vector3 localPos = Quaternion.Inverse(transport.Rotation) * (sourcePosition - transport.Position);
                Vector3 extents = transport.TransportDescription.Extents;
                float clampedX = Mathf.Clamp(localPos.x, -extents.x, extents.x);
                float clampedZ = Mathf.Clamp(localPos.z, -extents.z, extents.z);
                float dx = localPos.x - clampedX;
                float dz = localPos.z - clampedZ;
                sqrDist = localPos.y * localPos.y + dx * dx + dz * dz;
            }

            return sqrDist <= sqrRadius;
        }

        // PORTED_RVA: 0x876b53c
        protected HashSet<CharacterModel> GetTargetsForHit(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState)
        {
            IEnumerable<CharacterModel> enemies = FindEnemies(sourcePosition, weaponDescription, hitState);
            return new HashSet<CharacterModel>(weaponDescription.TargetRewardFilter.GetFilteredOutCharacters(enemies));
        }

        protected abstract IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState);

        // PORTED_RVA: 0x876b690
        protected bool CheckTarget(CharacterModel character, Vector3 point, float sqrRadius)
        {
            if (!character.IsDead && CheckDistance(character.Position, point, sqrRadius, character))
            {
                return !CheckWalls(character.Position, point);
            }

            return false;
        }
    }
}
