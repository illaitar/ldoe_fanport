// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LocationViewBehaviourControllerBase`2
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public abstract class LocationViewBehaviourControllerBase<TBehaviourDescription, TContext> : ILocationViewBehaviourController
        where TBehaviourDescription : class, ILocationBehaviourViewDescription
        where TContext : class, IBehaviourViewContext
    {
        private bool _inited;

        // PORTED_RVA: 0x745a9c4
        protected TBehaviourDescription BehaviourDescription { get; }

        // PORTED_RVA: 0x745a9cc
        protected TContext BehaviourContext { get; }

        // PORTED_RVA: 0x745a9d4
        protected LocationViewBehaviourControllerBase(TBehaviourDescription behaviourDescription, TContext context)
        {
            BehaviourDescription = behaviourDescription;
            BehaviourContext = context;
        }

        // PORTED_RVA: 0x745aa18
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                OnInit();
                OnBehaviourInit();
                Attach();
            }
        }

        // PORTED_RVA: 0x745aa64
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            Detach();
            OnDisposeBehaviour();
            OnDispose();
        }

        protected abstract void OnInit();
        protected abstract void OnBehaviourInit();
        protected abstract void Attach();
        protected abstract void Detach();
        protected abstract void OnDisposeBehaviour();
        protected abstract void OnDispose();
    }
}
