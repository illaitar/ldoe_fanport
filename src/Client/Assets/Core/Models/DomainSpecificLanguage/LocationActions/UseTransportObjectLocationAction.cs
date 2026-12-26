// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTransportObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTransportObjectLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        protected readonly CharacterModel _character;
        protected readonly ILocationObject _target;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45cb5bc
            get => _target;
        }

        // PORTED_RVA: 0x45cb5c4
        public UseTransportObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
            _target = target;
        }

        // PORTED_RVA: 0x45cb6a0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45cb6a4
        protected override void OnStart()
        {
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            _character.States.Deactivate("player_stealth");
            Complete();
        }

        // PORTED_RVA: 0x45cb9c8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45cb9cc
        protected override void Disposed()
        {
        }
    }
}
