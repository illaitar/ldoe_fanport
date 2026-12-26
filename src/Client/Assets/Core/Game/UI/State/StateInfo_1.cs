// PORTED_CLASS: Assets.Core.Game.UI.State.StateInfo`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateInfo<T>
    {
        [SerializeField]
        private string _name;

        // PORTED_RVA: 0x7b6f158
        // PORTED_RVA: 0x7b6f160
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public abstract void Apply(T target);
        public abstract void Take(T target);

        // PORTED_RVA: 0x7b6f168
        protected StateInfo()
        {
        }
    }
}
