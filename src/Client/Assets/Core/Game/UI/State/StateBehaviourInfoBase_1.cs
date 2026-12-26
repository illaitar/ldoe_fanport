// PORTED_CLASS: Assets.Core.Game.UI.State.StateBehaviourInfoBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateBehaviourInfoBase<TBehaviour> : StateInfo<TBehaviour> where TBehaviour : Behaviour
    {
        [SerializeField]
        private bool _enable;

        // PORTED_RVA: 0x7b6e934
        // PORTED_RVA: 0x7b6e93c
        public bool Enable
        {
            get => _enable;
            set => _enable = value;
        }

        // PORTED_RVA: 0x7b6e944
        public override void Apply(TBehaviour target)
        {
            target.enabled = _enable;
        }

        // PORTED_RVA: 0x7b6e964
        public override void Take(TBehaviour target)
        {
            _enable = target.enabled;
        }

        // PORTED_RVA: 0x7b6e990
        protected StateBehaviourInfoBase()
        {
        }
    }
}
