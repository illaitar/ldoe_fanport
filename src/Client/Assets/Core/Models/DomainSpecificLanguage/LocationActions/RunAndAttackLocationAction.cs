// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RunAndAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RunAndAttackLocationAction : AttackInMovementLocationActionBase<RunAndAttackLocationActionDescription>
    {
        private AttackWhileRunningDescription _nextAttackDescription;
        private int _nextAttackIndex;
        private double _fullMovementTime;
        private double _currentAttackCompleteTime;
        private bool _currentAttackInProgress;
        private bool _attacksAreOver;

        // PORTED_RVA: 0x45988b0
        // PORTED_RVA: 0x459894c
        public event Action StartPrepareToAttack;

        public Vector3 CurrentAttackStartPosition
        {
            // PORTED_RVA: 0x45989e8
            get;
            // PORTED_RVA: 0x45989f8
            private set;
        }

        public AttackWhileRunningDescription CurrentAttackDescription
        {
            // PORTED_RVA: 0x4598a08
            get;
            // PORTED_RVA: 0x4598a10
            private set;
        }

        // PORTED_RVA: 0x4598a20
        public RunAndAttackLocationAction(
            RunAndAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _nextAttackDescription = Description.AttacksWhileRunning[_nextAttackIndex];
        }

        // PORTED_RVA: 0x4598ae8
        protected override void OnInit()
        {
            base.OnInit();
            _fullMovementTime = AttackHelper.CalcMovementTime(Description.Acceleration, Description.Speed, Description.Distance);
        }

        // PORTED_RVA: 0x4598b6c
        public override void Update(double deltaTime)
        {
            if (_isReadyToComplete)
            {
                ProcessComplete();
                return;
            }

            _elapsedTime += deltaTime;
            if (_elapsedTime >= _weaponDescription.AttackDamageTime)
            {
                UpdateDpadSpeed();
                UpdatePositionAndComplete(deltaTime);
                TryStartNextAttack();
                TryCompleteCurrentAttack();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4598c54
        private void UpdateDpadSpeed()
        {
            Character.SetDpadSpeed((float)_currentSpeed);
        }

        // PORTED_RVA: 0x4598ca4
        private void TryStartNextAttack()
        {
            if (_currentAttackInProgress || _attacksAreOver)
            {
                return;
            }

            if (CalcTimeAttackProgress() < _nextAttackDescription.TimeProgressValueForStart)
            {
                return;
            }

            CurrentAttackDescription = _nextAttackDescription;
            _damagedCharacters.Clear();
            float shiftX = (float)CurrentAttackDescription.ShiftX.Generate(Character, Character.Context.Arguments);
            float shiftZ = (float)CurrentAttackDescription.ShiftZ.Generate(Character, Character.Context.Arguments);
            CurrentAttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * new Vector3(shiftX, 0f, shiftZ);

            _nextAttackIndex++;
            _currentAttackCompleteTime = _elapsedTime + CurrentAttackDescription.PrepareAttackTime;
            if (_nextAttackIndex < Description.AttacksWhileRunning.Count)
            {
                _nextAttackDescription = Description.AttacksWhileRunning[_nextAttackIndex];
            }
            else
            {
                _attacksAreOver = true;
            }

            _currentAttackInProgress = true;
            StartPrepareToAttack?.Invoke();
        }

        // PORTED_RVA: 0x4598fec
        private void TryCompleteCurrentAttack()
        {
            if (!_currentAttackInProgress || _elapsedTime < _currentAttackCompleteTime)
            {
                return;
            }

            _currentAttackInProgress = false;
            HitBehaviour(CurrentAttackStartPosition, Weapon, CurrentAttackDescription.HitState, false);
            CallHit(false, false);
        }

        // PORTED_RVA: 0x459909c
        private double CalcTimeAttackProgress()
        {
            return (_elapsedTime - _weaponDescription.AttackDamageTime) / _fullMovementTime;
        }

        // PORTED_RVA: 0x45990dc
        protected override bool CheckEnemyTargetToAttack(CharacterModel target)
        {
            if (!Description.Avatars.Contains(target.AvatarDescription.Id))
            {
                return false;
            }

            if (_damagedCharacters.Contains(target))
            {
                return false;
            }

            if (!CheckEnemy(target))
            {
                return false;
            }

            return CheckDistance(target.Position, CurrentAttackStartPosition, CurrentAttackDescription.Radius * CurrentAttackDescription.Radius, target);
        }

        // PORTED_RVA: 0x4599210
        protected override Vector3 GetSourcePositionForHitResourceObjects()
        {
            return CurrentAttackStartPosition;
        }

        // PORTED_RVA: 0x4599220
        protected override float GetRadius()
        {
            return CurrentAttackDescription.Radius;
        }
    }
}
