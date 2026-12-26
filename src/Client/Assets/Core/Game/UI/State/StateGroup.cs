// PORTED_CLASS: Assets.Core.Game.UI.State.StateGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateGroup : StateElementBase
    {
        [SerializeField]
        private List<StateElementBase> _elements = new List<StateElementBase>();

        // PORTED_RVA: 0x4800298
        // PORTED_RVA: 0x48002a0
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

                for (int i = 0; i < _elements.Count; i++)
                {
                    GetElement(i).State = clamped;
                }

                base.State = clamped;
            }
        }

        // PORTED_RVA: 0x4800424
        public override string StateName => _elements.Count > 0 ? GetElement(0).StateName : string.Empty;

        // PORTED_RVA: 0x48004ac
        public override int MaxState => GetMaxState();

        // PORTED_RVA: 0x4800588
        public List<StateElementBase> Elements => _elements;

        // PORTED_RVA: 0x4800590
        private void OnValidate()
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                _elements[i].ParentStateGroup = this;
            }
        }

        // PORTED_RVA: 0x4800378
        private StateElementBase GetElement(int i)
        {
            StateElementBase element = _elements[i];
            return element != this ? element : EmptyStateElement.Element;
        }

        // PORTED_RVA: 0x4800620
        public override void SetState(string stateName)
        {
            SetElementsState(stateName);
        }

        // PORTED_RVA: 0x48006a8
        public bool AreAllElementsHasSameEditorName()
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                StateElementBase element = GetElement(i);
                if (element != null && element.EditorName != EditorName)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x480077c
        public void SetSameEditorNameForElements()
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                StateElementBase element = GetElement(i);
                if (element != null)
                {
                    element.EditorName = EditorName;
                    if (element is StateGroup group)
                    {
                        group.SetSameEditorNameForElements();
                    }
                }
            }
        }

        // PORTED_RVA: 0x480088c
        public override bool IsStatesExists()
        {
            bool exists = true;
            for (int i = 0; i < _elements.Count; i++)
            {
                exists &= GetElement(i).IsStatesExists();
            }

            return exists;
        }

        // PORTED_RVA: 0x4800914
        public override int GetStateIndex(string stateName)
        {
            return -1;
        }

        // PORTED_RVA: 0x480091c
        public override void ApplyStateToTarget(int index)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).ApplyStateToTarget(index);
            }
        }

        // PORTED_RVA: 0x48009a0
        public override void ApplyStateToTarget(string stateName)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).ApplyStateToTarget(stateName);
            }
        }

        // PORTED_RVA: 0x4800a28
        public override void TakeTargetToState(int index)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).TakeTargetToState(index);
            }
        }

        // PORTED_RVA: 0x4800ab0
        public override void TakeTargetToState(string stateName)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).TakeTargetToState(stateName);
            }
        }

        // PORTED_RVA: 0x4800624
        private void SetElementsState(string stateName)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).SetState(stateName);
            }
        }

        // PORTED_RVA: 0x4800b38
        public void CallResetAllChildElements()
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                GetElement(i).Reset();
            }
        }

        // PORTED_RVA: 0x48004b0
        private int GetMaxState()
        {
            int maxState = 0;
            for (int i = 0; i < _elements.Count; i++)
            {
                StateElementBase element = GetElement(i);
                if (element != null && element.MaxState > maxState)
                {
                    maxState = element.MaxState;
                }
            }

            return maxState;
        }

        // PORTED_RVA: 0x4800bb4
        public StateGroup()
        {
        }
    }
}
