// PORTED_CLASS: Assets.Core.Game.UI.State.StateElement`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateElement<TTarget, TStateInfo> : StateElementBase
        where TTarget : UnityEngine.Object
        where TStateInfo : StateInfo<TTarget>
    {
        [SerializeField]
        private TTarget _target;

        [SerializeField]
        private List<TStateInfo> _states = new List<TStateInfo>();

        // PORTED_RVA: 0x7b6e998
        // PORTED_RVA: 0x7b6e9a0
        public TTarget Target
        {
            get => _target;
            set => _target = value;
        }

        // PORTED_RVA: 0x7b6e9a8
        // PORTED_RVA: 0x7b6e9bc
        public override int State
        {
            get => base.State;
            set
            {
                int clamped = value >= MaxState ? MaxState : value;
                if (value < 0)
                {
                    clamped = 0;
                }

                _states[clamped].Apply(_target);
                base.State = clamped;
            }
        }

        // PORTED_RVA: 0x7b6ea40
        public override string StateName => _states.Count > 0 ? _states[State].Name : string.Empty;

        // PORTED_RVA: 0x7b6eab4
        public override int MaxState => _states.Count > 0 ? _states.Count - 1 : 0;

        // PORTED_RVA: 0x7b6eaf8
        public List<TStateInfo> States => _states;

        // PORTED_RVA: 0x7b6eb00
        public TStateInfo Current => _states[State];

        // PORTED_RVA: 0x7b6ead8
        public override bool IsStatesExists()
        {
            return _states != null && _states.Count > 0;
        }

        // PORTED_RVA: 0x7b6eb48
        protected virtual void OnDestroy()
        {
            _states.Clear();
            _states = null;
        }

        // PORTED_RVA: 0x7b6eb94
        public override void SetState(string stateName)
        {
            int index = GetStateIndex(stateName);
            if (index >= 0)
            {
                State = index;
            }
        }

        // PORTED_RVA: 0x7b6ebd4
        public TStateInfo GetState(string stateName)
        {
            int index = GetStateIndex(stateName);
            return index >= 0 ? _states[index] : null;
        }

        // PORTED_RVA: 0x7b6ec30
        public override int GetStateIndex(string stateName)
        {
            for (int i = 0; i < _states.Count; i++)
            {
                if (_states[i].Name == stateName)
                {
                    return i;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x7b6ecb4
        public override void ApplyStateToTarget(int index)
        {
            if (_target != null)
            {
                _states[index].Apply(_target);
            }
        }

        // PORTED_RVA: 0x7b6ed6c
        public override void ApplyStateToTarget(string stateName)
        {
            if (_target != null)
            {
                ApplyStateToTarget(stateName, _target);
            }
        }

        // PORTED_RVA: 0x7b6ee0c
        public void ApplyStateToTarget(string stateName, TTarget target)
        {
            int index = GetStateIndex(stateName);
            _states[index].Apply(target);
        }

        // PORTED_RVA: 0x7b6ee70
        public override void TakeTargetToState(int index)
        {
            if (_target != null)
            {
                _states[index].Take(_target);
            }
        }

        // PORTED_RVA: 0x7b6ef28
        public override void TakeTargetToState(string stateName)
        {
            TakeTargetToState(stateName, _target);
        }

        // PORTED_RVA: 0x7b6ef3c
        public void TakeTargetToState(string stateName, TTarget target)
        {
            int index = GetStateIndex(stateName);
            _states[index].Take(target);
        }

        // PORTED_RVA: 0x7b6efa0
        protected StateElement()
        {
        }
    }
}
