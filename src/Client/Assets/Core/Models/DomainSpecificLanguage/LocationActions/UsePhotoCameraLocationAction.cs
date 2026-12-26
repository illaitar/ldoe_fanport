// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UsePhotoCameraLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UsePhotoCameraLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public readonly CharacterModel Character;
        private BattleContext _context;

        public LocationObjectModel Target
        {
            // PORTED_RVA: 0x45c7548
            get;
        }

        // PORTED_RVA: 0x45c7550
        public UsePhotoCameraLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            Target = (LocationObjectModel)target;
        }

        // PORTED_RVA: 0x45c76b0
        protected override void OnInit()
        {
            Character.States.Activate("busy");
            Character.States.Activate("soft_lock");
            Character.States.Deactivate("default");
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45c7918
        protected override void OnStart()
        {
            Vector3 direction = Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - Character.Position;
            Character.SetRotation(direction.normalized.RotationVector());
        }

        // PORTED_RVA: 0x45c7b0c
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45c7b64
        protected override void Completed()
        {
            base.Completed();
            Character.States.Deactivate("busy");
            Character.States.Deactivate("soft_lock");
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x45c7d64
        public void ActionComplete()
        {
            Complete();
        }

        // PORTED_RVA: 0x45c7dac
        protected override void Disposed()
        {
        }
    }
}
