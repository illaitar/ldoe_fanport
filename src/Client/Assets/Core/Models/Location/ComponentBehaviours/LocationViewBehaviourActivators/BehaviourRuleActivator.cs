// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.BehaviourRuleActivator
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators
{
    public class BehaviourRuleActivator
    {
        private readonly List<ILocationBehaviourActivationRule> _rules;
        private bool _inited;

        // PORTED_RVA: 0x5d2b398
        // PORTED_RVA: 0x5d2b434
        public event Action OnActivate;

        // PORTED_RVA: 0x5d2b4d0
        // PORTED_RVA: 0x5d2b56c
        public event Action OnDeactivate;

        // PORTED_RVA: 0x5d2b608
        public BehaviourRuleActivator(IEnumerable<ILocationBehaviourActivationRule> rules)
        {
            _rules = new List<ILocationBehaviourActivationRule>(rules);
        }

        // PORTED_RVA: 0x5d2b698
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                AttachRules();
            }
        }

        // PORTED_RVA: 0x5d2b6b0
        private void AttachRules()
        {
            foreach (ILocationBehaviourActivationRule rule in _rules)
            {
                rule.Attach();
                rule.Changed += OnRuleChanged;
            }
        }

        // PORTED_RVA: 0x5d2b914
        private void OnRuleChanged(ILocationBehaviourActivationRule rule)
        {
            CheckRulesToActivate();
        }

        // PORTED_RVA: 0x5d2b954
        public bool Check()
        {
            foreach (ILocationBehaviourActivationRule rule in _rules)
            {
                if (!rule.Check())
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5d2b918
        private void CheckRulesToActivate()
        {
            if (Check())
            {
                OnActivate?.Invoke();
            }
            else
            {
                OnDeactivate?.Invoke();
            }
        }

        // PORTED_RVA: 0x5d2bb08
        private void DetachRules()
        {
            foreach (ILocationBehaviourActivationRule rule in _rules)
            {
                rule.Changed -= OnRuleChanged;
                rule.Detach();
            }
        }

        // PORTED_RVA: 0x5d2bd6c
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                DetachRules();
            }
        }
    }
}
