// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ConveyorLocationAction
using Assets.Core.Models.Characters;
using Extensions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ConveyorLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly CharacterModel _character;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4543450
            get => _character;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x4543458
            get => _target;
        }

        // PORTED_RVA: 0x4543460
        public ConveyorLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4543548
        protected override void OnInit()
        {
            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x454384c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4543894
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4543898
        protected override void Disposed()
        {
        }
    }
}
