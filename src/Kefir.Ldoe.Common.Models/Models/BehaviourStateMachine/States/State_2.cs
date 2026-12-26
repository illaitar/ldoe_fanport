// PORTED_CLASS: Models.BehaviourStateMachine.States.State`2
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;

namespace Models.BehaviourStateMachine.States
{
    public class State<TState, TContext> : IState<TState, TContext>
    {
        private readonly List<(TState, Func<IState<TState, TContext>, TContext, bool>)> _conditions = new List<(TState, Func<IState<TState, TContext>, TContext, bool>)>();
        private readonly List<IStateBehaviour<TContext>> _behaviours = new List<IStateBehaviour<TContext>>();
        private readonly List<Action> _startActions = new List<Action>();
        private readonly List<Action> _completeActions = new List<Action>();

        // PORTED_RVA: 0x7b81d00
        public TState Id { get; }

        // PORTED_RVA: 0x7b81d08
        public State()
        {
        }

        // PORTED_RVA: 0x7b81e40
        public State(TState id)
            : this()
        {
            Id = id;
        }

        // PORTED_RVA: 0x62bc840
        public TBehaviour GetBehaviour<TBehaviour>() where TBehaviour : class, IStateBehaviour<TContext>
        {
            for (int i = 0; i < _behaviours.Count; i++)
            {
                if (_behaviours[i] is TBehaviour behaviour)
                {
                    return behaviour;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x7b81e70
        public IState<TState, TContext> AddCondition(TState newState, Func<IState<TState, TContext>, TContext, bool> condition)
        {
            _conditions.Add((newState, condition));
            return this;
        }

        // PORTED_RVA: 0x7b81f24
        public IState<TState, TContext> AddBehaviour(IStateBehaviour<TContext> behaviour)
        {
            _behaviours.Add(behaviour);
            return this;
        }

        // PORTED_RVA: 0x7b81fa0
        public IState<TState, TContext> Start(TContext context, INow now)
        {
            for (int i = 0; i < _startActions.Count; i++)
            {
                _startActions[i]();
            }
            for (int j = 0; j < _behaviours.Count; j++)
            {
                _behaviours[j].Start(context, now);
            }
            return this;
        }

        // PORTED_RVA: 0x7b8211c
        public IState<TState, TContext> Complete(TContext context, INow now)
        {
            for (int i = 0; i < _completeActions.Count; i++)
            {
                _completeActions[i]();
            }
            for (int j = 0; j < _behaviours.Count; j++)
            {
                _behaviours[j].Complete(context, now);
            }
            return this;
        }

        // PORTED_RVA: 0x7b8229c
        public IState<TState, TContext> AddStartAction(Action action)
        {
            _startActions.Add(action);
            return this;
        }

        // PORTED_RVA: 0x7b8234c
        public IState<TState, TContext> AddCompleteAction(Action action)
        {
            _completeActions.Add(action);
            return this;
        }

        // PORTED_RVA: 0x7b823fc
        public TState Update(TContext context, INow now)
        {
            for (int i = 0; i < _behaviours.Count; i++)
            {
                _behaviours[i].Update(context, now);
            }
            foreach (var (newState, condition) in _conditions)
            {
                if (condition(this, context))
                {
                    return newState;
                }
            }
            return Id;
        }
    }
}
