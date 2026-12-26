// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SimpleCharacterLocationActionBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SimpleCharacterLocationActionBase<TDescription> : LocationActionBase<TDescription> where TDescription : LocationActionDescriptionBase
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private CharacterModel _ownerCharacter;

        public BattleContext Context
        {
            // PORTED_RVA: 0x7a95c04
            get => _context;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x7a95c0c
            get => _target;
        }

        public CharacterModel OwnerCharacter
        {
            // PORTED_RVA: 0x7a95c14
            get => _ownerCharacter;
        }

        // PORTED_RVA: 0x7a95c1c
        public SimpleCharacterLocationActionBase(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _ownerCharacter = (CharacterModel)owner;
            _target = target;
        }

        // PORTED_RVA: 0x7a95d00
        protected override void OnInit()
        {
            _ownerCharacter.States.Deactivate("default");
            _ownerCharacter.States.Activate("busy");
            Vector3 direction = (GetTargetPosition(_target) - _ownerCharacter.Position).normalized;
            _ownerCharacter.SetRotation(direction.RotationVector(), true);
            _ownerCharacter.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x7a96000
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x7a9601c
        private Vector3 GetTargetPosition(ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x7a96160
        protected override void Completed()
        {
            base.Completed();
            _ownerCharacter.States.Activate("default");
            _ownerCharacter.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x7a962d4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x7a962d8
        protected override void Disposed()
        {
        }
    }
}
