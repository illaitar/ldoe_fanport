// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.JumpWeaponAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class JumpWeaponAttackLocationAction : RadiusWeaponAttackLocationAction
    {
        private Vector3 _startPosition;
        private Vector3 _finishPosition;
        private float _jumpDuration;
        private float _jumpHeight;
        private bool _isReadyToComplete;
        private double _prepareTime;
        private readonly NonSerializableProperty<bool> _jumpInProcessProperty = new NonSerializableProperty<bool>(true);

        public Vector3 AttackFinishPosition
        {
            // PORTED_RVA: 0x456cb40
            get;
            // PORTED_RVA: 0x456cb50
            private set;
        }

        public bool JumpStarted
        {
            // PORTED_RVA: 0x456cb70
            get => _elapsedTime >= _prepareTime;
        }

        public double ElapsedTime
        {
            // PORTED_RVA: 0x456cb84
            get => _elapsedTime;
        }

        public double PrepareTime
        {
            // PORTED_RVA: 0x456cb8c
            get => _prepareTime;
        }

        public double JumpDuration
        {
            // PORTED_RVA: 0x456cb94
            get => _jumpDuration;
        }

        public bool JumpIsSuccessful
        {
            // PORTED_RVA: 0x456cba0
            get;
            // PORTED_RVA: 0x456cba8
            private set;
        }

        public JumpWeaponAttackLocationActionDescription JumpDescription
        {
            // PORTED_RVA: 0x456cbb0
            get;
        }

        public float JumpProgress
        {
            // PORTED_RVA: 0x456cbb8
            get;
            // PORTED_RVA: 0x456cbc0
            private set;
        }

        // PORTED_RVA: 0x456cb60
        public override Vector3 GetTargetPosition()
        {
            return _finishPosition;
        }

        // PORTED_RVA: 0x456cbc8
        public JumpWeaponAttackLocationAction(JumpWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            JumpDescription = description;
        }

        // PORTED_RVA: 0x456cc94
        protected override void OnInit()
        {
            _startPosition = JumpAttackFeasibilityHelper.CalcStart(JumpDescription, Character);
            _finishPosition = JumpAttackFeasibilityHelper.CalcFinish(JumpDescription, _context.Player, _context.LocationModel, Character);
            _jumpHeight = JumpAttackFeasibilityHelper.CalcHeight(JumpDescription, _context.Player, _startPosition, _finishPosition);
            _jumpDuration = CalcJumpDuration(_jumpHeight);
            _prepareTime = JumpDescription.PrepareTime.Generate(_context.Player, _context.StandardArguments);
            float shiftX = (float)Description.ShiftX.Generate(Character, Character.Context.Arguments);
            float shiftZ = (float)Description.ShiftZ.Generate(Character, Character.Context.Arguments);
            AttackFinishPosition = _finishPosition + Quaternion.Euler(Character.Rotation) * new Vector3(shiftX, 0f, shiftZ);
            base.OnInit();
        }

        // PORTED_RVA: 0x456d0b4
        protected override void OnStart()
        {
            base.OnStart();
            if (JumpAttackFeasibilityHelper.CancelByDistance(JumpDescription, _context.Player, _startPosition, _finishPosition))
            {
                JumpDescription.CanceledByDistanceReward.Award(Character, _context.StandardArguments);
                Complete();
                return;
            }

            if (JumpAttackFeasibilityHelper.CancelByObstacle(JumpDescription, _context.LocationModel, _startPosition, _finishPosition, _jumpHeight))
            {
                JumpDescription.CanceledByObstacleReward.Award(Character, _context.StandardArguments);
                Complete();
                return;
            }

            JumpIsSuccessful = true;
            Character.SetProperty("jump_in_process", _jumpInProcessProperty);
        }

        // PORTED_RVA: 0x456d2f0
        public override void Update(double deltaTime)
        {
            if (_isReadyToComplete)
            {
                if (JumpDescription.NeedAttack.Check(_context.Player, _context.StandardArguments))
                {
                    HitBehaviour(Character.Position, _weaponDescription, HitState, false);
                    CallHit(false, false);
                }

                Complete();
            }
            else
            {
                _elapsedTime += deltaTime;
                UpdatePosition();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x456d544
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription _, int __)
        {
            float sqrRadius = Description.Radius * Description.Radius;
            foreach (CharacterModel character in AttackHelper.GetAllCharacters(_context.LocationModel))
            {
                if (CheckEnemy(character) && CheckDistance(character.Position, sourcePosition, sqrRadius, character))
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x456d5f8
        protected override void Completed()
        {
            base.Completed();
            _jumpInProcessProperty.Value = false;
        }

        // PORTED_RVA: 0x456d4ac
        private void UpdatePosition()
        {
            Vector3 nextPosition = GetNextFramePosition();
            _isReadyToComplete = GetReadyToComplete(nextPosition);
            Character.SetPosition(nextPosition, sendEvent: true, strictConfirm: true, adjustYPosition: false);
        }

        // PORTED_RVA: 0x456d65c
        private Vector3 GetNextFramePosition()
        {
            float normalizedTime = Mathf.Clamp01((float)(_elapsedTime - _prepareTime) / _jumpDuration);
            JumpProgress = normalizedTime;
            if (_elapsedTime - _prepareTime < _jumpDuration)
            {
                float parabola = JumpAttackFeasibilityHelper.CalcYOnNormalizedParabola(normalizedTime);
                return Vector3.Lerp(_startPosition, _finishPosition, normalizedTime) + Vector3.up * (_jumpHeight * parabola);
            }

            return _finishPosition;
        }

        // PORTED_RVA: 0x456d788
        private bool GetReadyToComplete(Vector3 position)
        {
            return (_finishPosition - position).sqrMagnitude < Mathf.Epsilon;
        }

        // PORTED_RVA: 0x456cfbc
        private float CalcJumpDuration(float height)
        {
            float baseDuration = Mathf.Sqrt((height + height) / 9.81f) * 2f;
            double speedCoeff = JumpDescription.SpeedCoeff.Generate(_context.Player, _context.StandardArguments);
            return baseDuration * (float)speedCoeff;
        }
    }
}
