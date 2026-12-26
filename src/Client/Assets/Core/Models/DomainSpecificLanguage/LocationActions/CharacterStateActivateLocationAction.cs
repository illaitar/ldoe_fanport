// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterStateActivateLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterStateActivateLocationAction : LocationActionBase<CharacterStateChangeLocationActionDescription>
    {
        private IStates _states;

        // PORTED_RVA: 0x45337e8
        public CharacterStateActivateLocationAction(
            CharacterStateChangeLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _states = owner.GetProperty<IStates>("states");
        }

        // PORTED_RVA: 0x4537fdc
        protected override void OnInit()
        {
            if (_states.ContainsKey(Description.State))
            {
                _states.Activate(Description.State);
            }
        }

        // PORTED_RVA: 0x453812c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4538174
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4538178
        protected override void Disposed()
        {
        }
    }
}
