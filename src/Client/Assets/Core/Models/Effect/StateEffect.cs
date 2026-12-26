// PORTED_CLASS: Assets.Core.Models.Effect.StateEffect
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.State;
using Assets.Core.Models.States;

namespace Assets.Core.Models.Effect
{
    public class StateEffect : TickEffect
    {
        private readonly string _stateId;
        private IState _state;

        // PORTED_RVA: 0x5df430c
        public StateEffect(IEntity entity, StateEffectDescription description)
            : base(entity, description)
        {
            _stateId = description.StateId;
        }

        // PORTED_RVA: 0x5df44cc
        public StateEffect(IEntity entity, StateEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _stateId = description.StateId;
        }

        // PORTED_RVA: 0x5df45b0
        public override void Init()
        {
            _state = _entity.Get<IStates>("states")[_stateId];
        }

        // PORTED_RVA: 0x5df4720
        protected override bool GetOverState()
        {
            return !_state.Activated;
        }
    }
}
