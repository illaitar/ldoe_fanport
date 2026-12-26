// PORTED_CLASS: Assets.Core.Game.UI.State.EmptyStateElement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class EmptyStateElement : StateElementBase
    {
        private static EmptyStateElement _element;

        [SerializeField]
        private GameObject _target;

        // PORTED_RVA: 0x47fea00
        public static EmptyStateElement Element
        {
            get
            {
                if (_element == null)
                {
                    GameObject go = new GameObject("EmptyStateElement");
                    _element = go.AddComponent<EmptyStateElement>();
                    DontDestroyOnLoad(_element);
                    _element._target = _element.gameObject;
                }

                return _element;
            }
        }

        // PORTED_RVA: 0x47feb64
        public override string StateName => string.Empty;

        // PORTED_RVA: 0x47feb7c
        public override int MaxState => 0;

        // PORTED_RVA: 0x47feb84
        public override void SetState(string stateName)
        {
        }

        // PORTED_RVA: 0x47feb88
        public override bool IsStatesExists()
        {
            return false;
        }

        // PORTED_RVA: 0x47feb90
        public override int GetStateIndex(string stateName)
        {
            return -1;
        }

        // PORTED_RVA: 0x47feb98
        public override void ApplyStateToTarget(int index)
        {
        }

        // PORTED_RVA: 0x47feb9c
        public override void ApplyStateToTarget(string stateName)
        {
        }

        // PORTED_RVA: 0x47feba0
        public override void TakeTargetToState(int index)
        {
        }

        // PORTED_RVA: 0x47feba4
        public override void TakeTargetToState(string stateName)
        {
        }

        // PORTED_RVA: 0x47feba8
        public EmptyStateElement()
        {
        }
    }
}
