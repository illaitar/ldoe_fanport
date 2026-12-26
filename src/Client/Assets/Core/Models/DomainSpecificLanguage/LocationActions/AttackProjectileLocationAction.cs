// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackProjectileLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AttackProjectileLocationAction : LocationActionBase<AttackProjectileLocationActionDescription>
    {
        private BattleContext _context;
        private ILocationObject _owner;
        private ILocationObject _target;

        // PORTED_RVA: 0x451fdd8
        public CharacterModel OwnerCharacter { get; }

        // PORTED_RVA: 0x451fde0
        public CharacterModel TargetCharacter { get; }

        public int PartIndex
        {
            // PORTED_RVA: 0x451fde8
            get;
            // PORTED_RVA: 0x451fdf0
            private set;
        }

        public Vector3 TargetPosition
        {
            // PORTED_RVA: 0x451fdf8
            get;
            // PORTED_RVA: 0x451fe04
            private set;
        }

        public Vector3 CurrentPosition
        {
            // PORTED_RVA: 0x451fe10
            get;
            // PORTED_RVA: 0x451fe1c
            private set;
        }

        // PORTED_RVA: 0x451fe28
        public AttackProjectileLocationAction(
            AttackProjectileLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _owner = owner;
            _context = context;
            TargetCharacter = (CharacterModel)_target;
            OwnerCharacter = (CharacterModel)_owner;
        }

        // PORTED_RVA: 0x451ff68
        protected override void OnInit()
        {
            var avatarView = _context.References.AvatarsView[TargetCharacter.AvatarDescription.Id];
            if (avatarView.TargetBodyParts.Count > 1)
            {
                int index = UnityEngine.Random.Range(1, avatarView.TargetBodyParts.Count);
                PartIndex = avatarView.TargetBodyParts[index];
            }

            TargetPosition = TargetCharacter.PartPosition.GetValue(PartIndex);
            CurrentPosition = OwnerCharacter.Position;
        }

        // PORTED_RVA: 0x452009c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45200a0
        public override void Update(double deltaTime)
        {
            TargetPosition = TargetCharacter.PartPosition.GetValue(PartIndex);
            CurrentPosition = Vector3.MoveTowards(CurrentPosition, TargetPosition, (float)(Description.FlySpeed * deltaTime));
            CallOnUpdate(deltaTime);

            if ((TargetPosition - CurrentPosition).sqrMagnitude <= 0.01f)
            {
                DamageTarget();
                Complete();
            }
        }

        // PORTED_RVA: 0x45202a8
        private void DamageTarget()
        {
            LocationActionDescriptionBase description = _context.References.LocationActions[Description.DamageAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, _context, OwnerCharacter, TargetCharacter);
            _context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45204c4
        protected override void Disposed()
        {
        }
    }
}
