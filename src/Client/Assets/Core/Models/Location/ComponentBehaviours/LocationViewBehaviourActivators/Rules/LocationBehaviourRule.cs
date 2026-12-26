// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules.LocationBehaviourRule
using System;
using Assets.Core.Game.Battle;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules
{
    public abstract class LocationBehaviourRule : ILocationBehaviourActivationRule
    {
        private bool _attached;

        // PORTED_RVA: 0x5d2c248
        // PORTED_RVA: 0x5d2c2f8
        public event Action<ILocationBehaviourActivationRule> Changed;

        // PORTED_RVA: 0x5d2c3a8
        public BattleController BattleController { get; }

        // PORTED_RVA: 0x5d2bd80
        protected LocationBehaviourRule(BattleController battleController)
        {
            BattleController = battleController;
        }

        // PORTED_RVA: 0x5d2bfb8
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5d2c3b0
        public void Attach()
        {
            if (!_attached)
            {
                _attached = true;
                OnAttach();
            }
        }

        protected abstract void OnAttach();
        protected abstract void OnDetach();

        // PORTED_RVA: 0x5d2c3d0
        public void Detach()
        {
            if (_attached)
            {
                _attached = false;
                OnDetach();
            }
        }

        public abstract bool Check();
    }
}
