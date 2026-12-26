// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TerminalAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TerminalAttackLocationAction : RectangleWeaponAttackLocationAction<TerminalWeaponAttackLocationActionDescription>
    {
        private Vector3 _pointA;
        private Vector3 _pointB;
        private Vector3 _pointC;
        private Vector3 _pointD;

        // PORTED_RVA: 0x45b65b4
        public TerminalAttackLocationAction(TerminalWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b662c
        protected override void OnStart()
        {
            base.OnStart();
            CalculateRectanglePoints();
        }

        // PORTED_RVA: 0x45b6904
        protected override float GetRadius()
        {
            return Description.Radius;
        }

        // PORTED_RVA: 0x45b694c
        protected override Vector3 GetNextFramePosition(double deltaTime)
        {
            return Character.Position;
        }

        // PORTED_RVA: 0x45b699c
        protected override void ProcessComplete()
        {
            if (CurrentStatus == LocationActionStatus.Complete)
            {
                return;
            }

            Character.States.Activate("stun");
            Complete();
        }

        // PORTED_RVA: 0x45b6ab4
        protected override bool CheckEnemyTargetToAttack(CharacterModel character)
        {
            if (!Description.Avatars.Contains(character.AvatarDescription.Id))
            {
                return false;
            }

            if (_damagedCharacters.Contains(character))
            {
                return false;
            }

            return CheckEnemy(character) && CheckPointInsideRectangle(character.Position);
        }

        // PORTED_RVA: 0x45b6c5c
        protected override Vector3 GetAttackDirection()
        {
            if (Description.FollowTimeDuration <= 0f)
            {
                return Description.DefaultAttackDirection;
            }

            return (Target.Position - Character.Position).normalized;
        }

        // PORTED_RVA: 0x45b6de4
        protected override bool GetReadyToComplete(Vector3 position)
        {
            return _elapsedTime >= _weaponDescription.AttackEndingTime;
        }

        // PORTED_RVA: 0x45b6e0c
        protected override void OnAttackUpdate()
        {
            if (Description.FollowTimeDuration - _elapsedTime < 0.0)
            {
                return;
            }

            _direction = (Target.Position - Character.Position).normalized;
            CalculateRectanglePoints();
            FollowRotation();
        }

        // PORTED_RVA: 0x45b6bb0
        private bool CheckPointInsideRectangle(Vector3 targetPosition)
        {
            float d1 = (targetPosition.x - _pointC.x) * (_pointD.z - _pointC.z) - (targetPosition.z - _pointC.z) * (_pointD.x - _pointC.x);
            float d2 = (targetPosition.x - _pointA.x) * (_pointC.z - _pointA.z) - (targetPosition.z - _pointA.z) * (_pointC.x - _pointA.x);
            float d3 = (targetPosition.x - _pointB.x) * (_pointA.z - _pointB.z) - (targetPosition.z - _pointB.z) * (_pointA.x - _pointB.x);
            float d4 = (_pointB.z - _pointD.z) * (targetPosition.x - _pointD.x) - (targetPosition.z - _pointD.z) * (_pointB.x - _pointD.x);
            return d1 >= 0f && d2 >= 0f && d3 >= 0f && d4 >= 0f;
        }

        // PORTED_RVA: 0x45b667c
        private void CalculateRectanglePoints()
        {
            float angle = MathHelper.ToRadians(Character.Rotation.y);
            float sin = (float)Math.Sin(angle);
            float cos = (float)Math.Cos(angle);
            float r = Description.Radius;
            float d = Description.Distance;

            Vector3 posA = Character.Position;
            _pointA = new Vector3(posA.x - r * cos, 0f, posA.z + r * sin);
            Vector3 posB = Character.Position;
            _pointB = new Vector3(posB.x + r * cos, 0f, posB.z - r * sin);
            Vector3 posC = Character.Position;
            _pointC = new Vector3(posC.x - r * cos + d * sin, 0f, posC.z + r * sin + d * cos);
            Vector3 posD = Character.Position;
            _pointD = new Vector3(posD.x + r * cos + d * sin, 0f, posD.z - r * sin + d * cos);
        }
    }
}
