// PORTED_CLASS: Assets.Core.Game.UI.State.StateLoadPrefab
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateLoadPrefab : StateElement<Transform, StateLoadPrefabInfo>
    {
        // PORTED_RVA: 0x48017ac
        // PORTED_RVA: 0x48017f4
        public override int State
        {
            get => base.State;
            set
            {
                if (State != value)
                {
                    Current.Release();
                    base.State = value;
                }
            }
        }

        // PORTED_RVA: 0x4801a54
        protected override void OnDestroy()
        {
            foreach (StateLoadPrefabInfo state in States)
            {
                state.Release();
            }
        }

        // PORTED_RVA: 0x4801b8c
        private void Reset()
        {
            if (Target == null)
            {
                Target = transform;
            }
        }

        // PORTED_RVA: 0x4801c34
        public StateLoadPrefab()
        {
        }
    }
}
