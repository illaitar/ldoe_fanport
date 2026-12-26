// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.ActivatedLocationViewBehaviourControllerBase`2
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public abstract class ActivatedLocationViewBehaviourControllerBase<TBehaviourDescription, TContext> : ILocationViewBehaviourController
        where TBehaviourDescription : class, ILocationBehaviourViewDescription
        where TContext : class, IBehaviourViewContext
    {
        private bool _inited;
        private bool _activated;
        private List<ILocationBehaviourActivationRule> _activateRules;
        private BehaviourRuleActivator _activator;

        // PORTED_RVA: 0x86b4e94
        protected TBehaviourDescription BehaviourDescription { get; }

        // PORTED_RVA: 0x86b4e9c
        protected TContext BehaviourContext { get; }

        // PORTED_RVA: 0x86b4ea4
        protected ActivatedLocationViewBehaviourControllerBase(TBehaviourDescription behaviourDescription, TContext context)
        {
            BehaviourDescription = behaviourDescription;
            BehaviourContext = context;
        }

        // PORTED_RVA: 0x86b4ee8
        public void Init()
        {
            if (_inited)
            {
                return;
            }
            _inited = true;
            OnInit();
            _activator = new BehaviourRuleActivator(GetRules());
            _activator.Init();
            _activator.OnActivate += Activate;
            _activator.OnDeactivate += Deactivate;
            if (_activator.Check())
            {
                Activate();
            }
        }

        // PORTED_RVA: 0x86b5094
        private void Activate()
        {
            if (!_activated)
            {
                _activated = true;
                OnActivated();
                OnActivateAttach();
            }
        }

        // PORTED_RVA: 0x86b50d0
        private void Deactivate()
        {
            if (_activated)
            {
                _activated = false;
                OnDeactivateDetach();
                OnDeactivated();
            }
        }

        // PORTED_RVA: 0x86b5108
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            _activator.OnActivate -= Activate;
            _activator.OnDeactivate -= Deactivate;
            _activator.Dispose();
            Deactivate();
            OnDispose();
        }

        protected abstract void OnInit();
        protected abstract void OnActivated();
        protected abstract void OnActivateAttach();
        protected abstract void OnDeactivateDetach();
        protected abstract void OnDeactivated();
        protected abstract IEnumerable<ILocationBehaviourActivationRule> GetRules();
        protected abstract void OnDispose();
    }
}
