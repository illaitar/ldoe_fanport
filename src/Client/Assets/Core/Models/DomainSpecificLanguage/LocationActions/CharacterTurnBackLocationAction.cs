// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterTurnBackLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterTurnBackLocationAction : LocationActionBase<CharacterTurnBackLocationActionDescription>
    {
        private readonly HysteresisZoneLocationObject _hysteresisLocationObject;
        private readonly BattleContext _context;
        private readonly ActionSequenceExecutor _actionSequenceExecutor;
        private float _initialCharacterSpeed;
        private float _initialCharacterRotation;
        private Vector3 _initialCharacterDirection;
        private double _elapsedTime;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4538b20
            get;
        }

        public Vector3 Velocity
        {
            // PORTED_RVA: 0x4538b28
            get;
            // PORTED_RVA: 0x4538b34
            private set;
        }

        // PORTED_RVA: 0x4538b40
        public float SpeedProgress => Velocity.magnitude / _initialCharacterSpeed;

        public float Rotation
        {
            // PORTED_RVA: 0x4538bc0
            get;
            // PORTED_RVA: 0x4538bc8
            private set;
        }

        public bool IsDpadCleared
        {
            // PORTED_RVA: 0x4538bd0
            get;
            // PORTED_RVA: 0x4538bd8
            private set;
        }

        // PORTED_RVA: 0x4538be0
        private float InertiaProgress => 1f - Mathf.Clamp01((float)_elapsedTime / Description.InertiaDuration);

        // PORTED_RVA: 0x4538c4c
        public CharacterTurnBackLocationAction(
            CharacterTurnBackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            _hysteresisLocationObject = (HysteresisZoneLocationObject)target;
            _context = context;
            List<Func<bool>> sequence = new List<Func<bool>>
            {
                UpdateInertiaMovement,
                FinishInertiaMovement,
                StartTurnBackMovement,
                FinishTurnBackMovement
            };
            _actionSequenceExecutor = new ActionSequenceExecutor(sequence);
        }

        // PORTED_RVA: 0x4539088
        protected override void OnInit()
        {
            _initialCharacterSpeed = Character.AvatarDescription.MoveSpeed * (float)Character.SpeedModifier.GetAmount();
            _initialCharacterDirection = Quaternion.Euler(Character.Rotation) * Vector3.forward;
            _initialCharacterRotation = Character.Rotation.y;
            Character.States.Deactivate("player_stealth");
            Character.States.Activate("cancel_action");
            Character.States.Activate("busy");
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4539464
        protected override void OnStart()
        {
            Velocity = _initialCharacterDirection * _initialCharacterSpeed;
            Rotation = _initialCharacterRotation;
        }

        // PORTED_RVA: 0x4539488
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _actionSequenceExecutor.Execute();
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4539500
        private bool UpdateInertiaMovement()
        {
            Velocity = _initialCharacterDirection * (InertiaProgress * _initialCharacterSpeed);
            return _elapsedTime > Description.InertiaDuration;
        }

        // PORTED_RVA: 0x4539580
        private bool FinishInertiaMovement()
        {
            if (_elapsedTime >= Description.InertiaDuration)
            {
                Velocity = Vector3.zero;
                Description.TurnBackReward.Award(_context.Player, _context.StandardArguments);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x45396c8
        private bool StartTurnBackMovement()
        {
            double startTime = Description.InertiaDuration + Description.WaitDuration;
            if (_elapsedTime >= startTime)
            {
                Vector3 closestPoint = _hysteresisLocationObject.GetClosestPointOnBorder(Character.Position);
                Velocity = (closestPoint - Character.Position).normalized * _initialCharacterSpeed;
                Rotation = Velocity.RotationVector().y;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4539880
        private bool FinishTurnBackMovement()
        {
            bool contains = _hysteresisLocationObject.Contains(Character);
            if (!contains)
            {
                Complete();
            }

            return !contains;
        }

        // PORTED_RVA: 0x45398f4
        protected override void Completed()
        {
            IsDpadCleared = _context.ManagerModelView.DpadModelView.Direction.sqrMagnitude < 0.01f;
            Velocity = Vector3.zero;
            Character.States.Deactivate("busy");
            Character.States.Activate("default");
            base.Completed();
        }

        // PORTED_RVA: 0x4539af4
        protected override void Disposed()
        {
        }
    }
}
