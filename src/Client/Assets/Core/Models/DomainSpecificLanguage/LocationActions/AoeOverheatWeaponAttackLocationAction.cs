// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AoeOverheatWeaponAttackLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class AoeOverheatWeaponAttackLocationAction : OverheatWeaponLocationAction<AoeOverheatWeaponAttackLocationActionDescription>
    {
        private readonly IList<CharacterModel> _enemies;

        // PORTED_RVA: 0x451ab50
        public AoeOverheatWeaponAttackLocationAction(
            AoeOverheatWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _enemies = new List<CharacterModel>();
        }

        // PORTED_RVA: 0x451ac1c
        protected override bool CheckActionCancel()
        {
            float sqrDist = 0f;
            if (HasAnyTarget)
            {
                sqrDist = (GetTargetPosition() - Character.Position).sqrMagnitude;
            }

            bool notPressed = _isPlayer && !_autoState.Activated && !_attackPressedState.Activated;
            bool invalidState = Character.IsDead
                || sqrDist > _sqrRangeWeapon
                || HitState == 1
                || _overheatStack == null
                || _defecate.GetAmount() >= _defecate.Maximum;

            if (invalidState || notPressed)
            {
                return true;
            }

            if (_autoState.Activated)
            {
                return _initHasTarget != _hasTargetState.Activated;
            }

            return false;
        }

        // PORTED_RVA: 0x451af5c
        protected override void Shoot(double deltaTime)
        {
            _localElapsedTime += deltaTime;
            if (IsCanHit())
            {
                TryHit();
                FinalHit();
            }

            if (HitState != 1)
            {
                _overheatStack.AddHeat(deltaTime);
            }
        }

        // PORTED_RVA: 0x451b0d0
        private void FindEnemies(Vector3 sourcePosition)
        {
            float sqrRadius = Description.Radius * Description.Radius;
            float halfAngle = Description.Angle * 0.5f;

            CharacterModel playerCharacter = Character.Context.Player.Character;
            if (CheckTarget(playerCharacter, sourcePosition, sqrRadius, halfAngle))
            {
                _enemies.Add(playerCharacter);
            }

            if (!Description.AllCharacter)
            {
                return;
            }

            foreach (CharacterModel character in _location.Characters)
            {
                if (CheckTarget(character, sourcePosition, sqrRadius, halfAngle))
                {
                    _enemies.Add(character);
                }
            }
        }

        // PORTED_RVA: 0x451b4f0
        private bool CheckTarget(CharacterModel target, Vector3 sourcePosition, float sqrRadius, float halfAngle)
        {
            if (CheckEnemy(target)
                && CheckDistance(target.Position, sourcePosition, sqrRadius)
                && CheckAngle(target, halfAngle))
            {
                return !CheckWalls(target.Position, sourcePosition);
            }

            return false;
        }

        // PORTED_RVA: 0x451b67c
        private bool CheckAngle(CharacterModel target, float halfAngle)
        {
            Vector3 forward = Quaternion.Euler(Character.Rotation) * Vector3.forward;
            Vector3 toTarget = target.Position - Character.Position;
            float angle = Vector3.Angle(forward, toTarget);
            return Mathf.Abs(angle) <= halfAngle;
        }

        // PORTED_RVA: 0x451b028
        private void TryHit()
        {
            if (_weaponStack != null)
            {
                DecreaseDurability();
            }

            if (!CheckHitTheTarget())
            {
                CallMissRound();
            }
            else
            {
                MakeHit();
            }

            Weapon.WeaponFatigueReward.Award(Character, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x451b8c8
        private void MakeHit()
        {
            FindEnemies(Character.Position);
            foreach (CharacterModel enemy in _enemies)
            {
                bool critical = HasCriticalForCurrentTarget(enemy);
                HitTargetBehaviour(enemy, Character.Position, Weapon, HitState, critical);
            }

            AcceptHit(false, _enemies.Count == 0);
            _enemies.Clear();
        }

        // PORTED_RVA: 0x451b5dc
        private bool CheckEnemy(CharacterModel character)
        {
            return Character != character && !character.IsDead;
        }

        // PORTED_RVA: 0x451be80
        private bool CheckAlive(CharacterModel character)
        {
            return !character.IsDead;
        }

        // PORTED_RVA: 0x451b650
        private bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius)
        {
            return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
        }

        // PORTED_RVA: 0x451bd18
        private bool HasCriticalForCurrentTarget(CharacterModel target)
        {
            if (!Weapon.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments))
            {
                return false;
            }

            return Weapon.CriticalTargetRequirement.Check(target, WeaponAttackArguments);
        }
    }
}
