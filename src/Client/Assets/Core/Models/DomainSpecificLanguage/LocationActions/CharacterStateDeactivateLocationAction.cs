// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterStateDeactivateLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterStateDeactivateLocationAction : LocationActionBase<CharacterStateChangeLocationActionDescription>
    {
        private ILocationObject _owner;
        private IStates _states;

        // PORTED_RVA: 0x453817c
        public CharacterStateDeactivateLocationAction(
            CharacterStateChangeLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _states = _owner.GetProperty<IStates>("states");
        }

        // PORTED_RVA: 0x45382c4
        protected override void OnInit()
        {
            if (_states.ContainsKey(Description.State))
            {
                _states.Deactivate(Description.State);
            }
        }

        // PORTED_RVA: 0x4538414
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x453845c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4538460
        protected override void Disposed()
        {
        }
    }
}
