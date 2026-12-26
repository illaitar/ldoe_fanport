// PORTED_CLASS: Assets.Core.Game.UI.State.StateElementBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateElementBase : MonoBehaviour
    {
        [SerializeField]
        private int _state;

        [SerializeField]
        private string _name;

        private StateGroup _lastParentStateGroup;

        // PORTED_RVA: 0x47ffc3c
        // PORTED_RVA: 0x47ffcd8
        public event StateElementHandler StateChanged;

        // PORTED_RVA: 0x47ffb34
        // PORTED_RVA: 0x47ffbec
        public StateGroup ParentStateGroup
        {
            get
            {
                if (_lastParentStateGroup != null && !_lastParentStateGroup.Elements.Contains(this))
                {
                    _lastParentStateGroup = null;
                }

                return _lastParentStateGroup;
            }
            set => _lastParentStateGroup = value;
        }

        // PORTED_RVA: 0x47ffbf4
        // PORTED_RVA: 0x47ffbfc
        public string EditorName
        {
            get => _name;
            set => _name = value;
        }

        // PORTED_RVA: 0x47ffc04
        // PORTED_RVA: 0x47ffc0c
        public virtual int State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    _state = value;
                    StateChanged?.Invoke(value);
                }
            }
        }

        public abstract string StateName { get; }
        public abstract int MaxState { get; }

        // PORTED_RVA: 0x47ffc38
        public virtual void Reset()
        {
        }

        public abstract void SetState(string stateName);
        public abstract bool IsStatesExists();
        public abstract int GetStateIndex(string stateName);
        public abstract void ApplyStateToTarget(int index);
        public abstract void ApplyStateToTarget(string stateName);
        public abstract void TakeTargetToState(int index);
        public abstract void TakeTargetToState(string stateName);

        // PORTED_RVA: 0x47febb0
        protected StateElementBase()
        {
        }
    }
}
