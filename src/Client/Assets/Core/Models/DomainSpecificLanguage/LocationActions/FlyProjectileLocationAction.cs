// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FlyProjectileLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FlyProjectileLocationAction : LocationActionBase<FlyProjectileLocationActionDescription>
    {
        public readonly LyingObjectModel LyingObjectModel;
        private readonly LocationModel _location;
        public readonly CharacterModel Target;
        private readonly BattleContext _context;
        private readonly Vector3Property _position;

        public int PartIndex
        {
            // PORTED_RVA: 0x455b6c4
            get;
            // PORTED_RVA: 0x455b6cc
            private set;
        }

        public Vector3 TargetPosition
        {
            // PORTED_RVA: 0x455b6d4
            get;
            // PORTED_RVA: 0x455b6e0
            private set;
        }

        public Vector3 CurrentPosition
        {
            // PORTED_RVA: 0x455b6ec
            get;
            // PORTED_RVA: 0x455b6f8
            private set;
        }

        // PORTED_RVA: 0x455b704
        public FlyProjectileLocationAction(FlyProjectileLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _location = context.LocationModel;
            LyingObjectModel = (LyingObjectModel)owner;
            Target = (CharacterModel)target;
            _position = LyingObjectModel.GetProperty<Vector3Property>("position");
        }

        // PORTED_RVA: 0x455b8d0
        protected override void OnInit()
        {
            CurrentPosition = LyingObjectModel.Position;
            var bodyParts = _context.References.AvatarsView[Target.AvatarDescription.Id].TargetBodyParts;
            if (bodyParts.Count > 1)
            {
                PartIndex = bodyParts[Random.Range(1, bodyParts.Count)];
            }
            TargetPosition = Target.PartPosition.GetValue(PartIndex);
        }

        // PORTED_RVA: 0x455ba04
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x455ba08
        public override void Update(double deltaTime)
        {
            TargetPosition = Target.PartPosition.GetValue(PartIndex);
            CurrentPosition = Vector3.MoveTowards(CurrentPosition, TargetPosition, (float)(Description.FlySpeed * deltaTime));
            _position.Value = CurrentPosition;
            CallOnUpdate(deltaTime);
            if ((TargetPosition - CurrentPosition).sqrMagnitude <= 0.01f)
            {
                DamageTarget();
                Complete();
            }
        }

        // PORTED_RVA: 0x455bc5c
        private void DamageTarget()
        {
            LocationActionDescriptionBase descr = _context.References.LocationActions[Description.DamageAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, _context, LyingObjectModel, Target);
            _location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x455be70
        protected override void Disposed()
        {
        }
    }
}
