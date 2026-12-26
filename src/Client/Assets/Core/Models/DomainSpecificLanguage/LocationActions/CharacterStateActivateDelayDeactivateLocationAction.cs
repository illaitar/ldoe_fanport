// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterStateActivateDelayDeactivateLocationAction
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterStateActivateDelayDeactivateLocationAction : LocationActionBase<ChracterActivateDelayDeactivateLocationActionDescription>
    {
        private double _timer;
        private readonly ILocationObject _owner;
        private readonly IState _state;
        private readonly double _delay;

        // PORTED_RVA: 0x4537470
        public CharacterStateActivateDelayDeactivateLocationAction(
            ChracterActivateDelayDeactivateLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _state = _owner.GetProperty<IStates>("states")[Description.State];
            _delay = context.References.Amounts[Description.DelayAmount].Amount.Generate((IEntity)owner);
        }

        // PORTED_RVA: 0x45377c4
        public CharacterStateActivateDelayDeactivateLocationAction(
            ChracterActivateDelayDeactivateLocationActionDescription description,
            BattleContext context,
            IDictionary<string, object> initNode)
            : base(description, initNode)
        {
            string ownerId = initNode.GetString("owner_id", string.Empty);
            _owner = ownerId == "-1" ? (ILocationObject)context.Player.Character : context.LocationModel.Characters.GetItem(ownerId);
            _state = _owner.GetProperty<IStates>("states")[Description.State];
            _delay = context.References.Amounts[Description.DelayAmount].Amount.Generate((IEntity)_owner);
        }

        // PORTED_RVA: 0x4537bc0
        protected override void Disposed()
        {
            _state.Changed -= StateOnChanged;
            _state.Deactivate((IEntity)_owner);
        }

        // PORTED_RVA: 0x4537d64
        protected override void OnInit()
        {
            _state.Activate((IEntity)_owner);
            _state.Changed += StateOnChanged;
        }

        // PORTED_RVA: 0x4537f0c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4537f10
        private void StateOnChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4537f58
        public override void Update(double deltaTime)
        {
            if (_delay < 0.0)
            {
                return;
            }

            _timer += deltaTime;
            if (_timer >= _delay)
            {
                Complete();
            }
        }
    }
}
