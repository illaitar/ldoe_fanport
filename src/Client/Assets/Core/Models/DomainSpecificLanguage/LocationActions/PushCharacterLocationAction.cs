// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PushCharacterLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PushCharacterLocationAction : LocationActionBase<PushCharacterLocationActionDescription>
    {
        private readonly ILocationObject _owner;
        private readonly double _duration;
        private readonly float _distanceMultiplier;
        private readonly AnimationCurve _curve;
        private readonly BattleContext _context;
        private double _elapsedTime;
        private readonly Vector3 _direction;
        private readonly Vector3 _startPosition;

        public CharacterModel Target
        {
            // PORTED_RVA: 0x4592e48
            get;
            // PORTED_RVA: 0x4592e50
            private set;
        }

        public Vector3 Shift
        {
            // PORTED_RVA: 0x4592e58
            get;
            // PORTED_RVA: 0x4592e64
            private set;
        }

        // PORTED_RVA: 0x4592e70
        public PushCharacterLocationAction(
            PushCharacterLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            Target = (CharacterModel)target;
            _curve = context.References.CurveReferences.GetByKey(description.CurveName);
            _context = context;
            _duration = Description.Duration;
            _distanceMultiplier = (float)Description.DistanceMultiplier;
            _direction = (Target.Position - owner.GetProperty<Vector3Property>("position").Value).normalized;
            _startPosition = Target.Position;
        }

        // PORTED_RVA: 0x4593184
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4593188
        protected override void OnStart()
        {
            if (!Target.CanBeStunned())
            {
                Complete();
                return;
            }

            Target.SetRotation((-_direction).RotationVector(), true);
            LocationActionDescriptionBase stunActionDescription = _context.References.LocationActions[Description.StunActionId];
            ILocationAction stunAction = FactoryManager.Factory.Build<ILocationAction>(
                stunActionDescription.Type,
                new object[] { stunActionDescription, _context, _owner, Target });
            _context.LocationModel.Actions.AddAction(stunAction);
            Target.Died += OnCharacterDied;
        }

        // PORTED_RVA: 0x4593474
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            float speed = GetSpeed();
            Shift = _startPosition + _direction * speed * _distanceMultiplier - Target.Position;
            CallOnUpdate(deltaTime);

            if (_elapsedTime >= _duration || Target.IsDead)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45935c0
        private float GetSpeed()
        {
            return _curve.Evaluate((float)(_elapsedTime / _duration));
        }

        // PORTED_RVA: 0x45935ec
        private void OnCharacterDied(CharacterModel character)
        {
            Complete();
        }

        // PORTED_RVA: 0x4593634
        protected override void Disposed()
        {
            Target.Died -= OnCharacterDied;
        }
    }
}
