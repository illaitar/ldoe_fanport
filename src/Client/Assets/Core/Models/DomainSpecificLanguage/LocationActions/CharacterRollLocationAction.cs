// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterRollLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterRollLocationAction : LocationActionBase<CharacterRollLocationActionDescription>
    {
        private float _timeNormalized;
        private float _characterSpeed;
        private BattleContext _battleContext;
        private AnimationCurve _curve;
        private Vector3 _curentDirection;
        private float _currentRotation;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4535c5c
            get;
            // PORTED_RVA: 0x4535c64
            private set;
        }

        public Vector3 Shift
        {
            // PORTED_RVA: 0x4535c6c
            get;
            // PORTED_RVA: 0x4535c78
            private set;
        }

        // PORTED_RVA: 0x4535c84
        public float CurrentRotation => _currentRotation;

        // PORTED_RVA: 0x4535c8c
        public CharacterRollLocationAction(
            CharacterRollLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            Character = (CharacterModel)owner;
            _curve = context.References.CurveReferences.GetByKey("CharacterRollMoveSpeed");
        }

        // PORTED_RVA: 0x4535d9c
        protected override void OnInit()
        {
            _characterSpeed = Character.AvatarDescription.MoveSpeed * (float)Character.SpeedModifier.GetAmount();
            _characterSpeed = Math.Max(_characterSpeed, 1f);
            Character.States["rolling"].Activate(Character);
            Character.States["busy"].Activate(Character);
            Character.States["auto"].Deactivate(Character);
            _curentDirection = Quaternion.Euler(Character.Rotation) * Vector3.forward;
            _currentRotation = Character.Rotation.y;
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x4536308
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453630c
        public override void Update(double deltaTime)
        {
            _timeNormalized += (float)(deltaTime / Description.Delay);
            Vector3 dpadDirection = _battleContext.ManagerModelView.DpadModelView.Direction;
            if (dpadDirection.sqrMagnitude >= 0.01f)
            {
                _curentDirection = dpadDirection;
                _currentRotation = _battleContext.ManagerModelView.DpadModelView.Rotation;
            }
            else
            {
                _curentDirection = Quaternion.Euler(Character.Rotation) * Vector3.forward;
                _currentRotation = Character.Rotation.y;
            }

            Shift = _curentDirection * GetSpeed();
            CallOnUpdate(deltaTime);
            if (_timeNormalized >= 1f)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4536524
        public float GetSpeed()
        {
            return _characterSpeed * _curve.Evaluate(_timeNormalized);
        }

        // PORTED_RVA: 0x4536558
        protected override void Completed()
        {
            if (_battleContext.ManagerModelView.DpadModelView.Direction.sqrMagnitude < 0.01f)
            {
                Character.SetDpadSpeed(0f);
            }

            Character.States["rolling"].Deactivate(Character);
            Character.States["busy"].Deactivate(Character);
            base.Completed();
        }

        // PORTED_RVA: 0x4536814
        protected override void Disposed()
        {
        }
    }
}
