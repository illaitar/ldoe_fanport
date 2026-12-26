// PORTED_CLASS: Models.BehaviourStateMachine.StateMachine`2
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Utility.Logger;
using Framework.Legacy.Utility.LoggerLevel;
using Models.BehaviourStateMachine.States;

namespace Models.BehaviourStateMachine
{
    public class StateMachine<TStateId, TContext> : Dictionary<TStateId, IState<TStateId, TContext>>
    {
        private readonly ILogger _logger;
        private IState<TStateId, TContext> _state;

        // PORTED_RVA: 0x7b7dd20
        public string Id { get; }

        // PORTED_RVA: 0x7b7dd28
        public TStateId CurrentStateId => _state.Id;

        // PORTED_RVA: 0x7b7ddb4
        public IState<TStateId, TContext> AnyState { get; }

        // PORTED_RVA: 0x7b7ddbc
        public StateMachine(string id, ILogger logger)
        {
            Id = id;
            _logger = logger;
            AnyState = new State<TStateId, TContext>();
            _state = new State<TStateId, TContext>();
        }

        // PORTED_RVA: 0x7b7de9c
        public IState<TStateId, TContext> AddState(TStateId stateId)
        {
            State<TStateId, TContext> state = new State<TStateId, TContext>(stateId);
            Add(stateId, state);
            return state;
        }

        // PORTED_RVA: 0x7b7df3c
        public void SetInitialState(TStateId stateId, TContext context, INow now)
        {
            AnyState.Start(context, now);
            SwitchState(stateId, context, now);
        }

        // PORTED_RVA: 0x7b7e020
        public void SetState(TStateId stateId, TContext context, INow now)
        {
            SwitchState(stateId, context, now);
        }

        // PORTED_RVA: 0x7b7e030
        public void Update(TContext context, INow now)
        {
            if (!UpdateState(AnyState, context, now))
            {
                UpdateState(_state, context, now);
            }
        }

        // PORTED_RVA: 0x7b7e0ac
        private bool UpdateState(IState<TStateId, TContext> state, TContext context, INow now)
        {
            TStateId newStateId = state.Update(context, now);
            bool same = EqualityComparer<TStateId>.Default.Equals(newStateId, state.Id);
            if (!same)
            {
                SwitchState(newStateId, context, now);
            }
            return !same;
        }

        // PORTED_RVA: 0x7b7e250
        private void SwitchState(TStateId newStateId, TContext context, INow now)
        {
            if (TryGetValue(newStateId, out IState<TStateId, TContext> newState))
            {
                if (_logger.IsLogAllowed(LoggerLevel.Info))
                {
                    _logger.Info(string.Format("{0} SwitchState  {1} -> {2}", Id, _state.Id, newState.Id));
                }
                _state?.Complete(context, now);
                _state = newState;
                _state.Start(context, now);
            }
        }
    }
}
