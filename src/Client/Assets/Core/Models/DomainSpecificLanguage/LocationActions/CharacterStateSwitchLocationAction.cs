// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterStateSwitchLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterStateSwitchLocationAction : LocationActionBase<CharacterStateChangeLocationActionDescription>
    {
        private ILocationObject _owner;
        private IState _state;

        // PORTED_RVA: 0x4538464
        public CharacterStateSwitchLocationAction(
            CharacterStateChangeLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _state = _owner.GetProperty<IStates>("states")[Description.State];
        }

        // PORTED_RVA: 0x4538640
        protected override void OnInit()
        {
            if (_state.Activated)
            {
                _state.Deactivate((IEntity)_owner);
            }
            else
            {
                _state.Activate((IEntity)_owner);
            }
        }

        // PORTED_RVA: 0x4538818
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4538860
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4538864
        protected override void Disposed()
        {
        }
    }
}
