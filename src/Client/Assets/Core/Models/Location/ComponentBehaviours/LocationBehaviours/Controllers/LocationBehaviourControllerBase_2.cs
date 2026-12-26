// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.LocationBehaviourControllerBase`2
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public abstract class LocationBehaviourControllerBase<TBehaviour, TContext> : ILocationBehaviourController
        where TBehaviour : class, ILocationBehaviourDescription
        where TContext : class, IBehaviourContext
    {
        private bool _inited;

        // PORTED_RVA: 0x7457390
        protected TBehaviour BehaviourDescription { get; private set; }

        // PORTED_RVA: 0x74573a0
        protected TContext BehaviourContext { get; private set; }

        // PORTED_RVA: 0x74573b0
        protected LocationBehaviourControllerBase(TBehaviour behaviourDescription, TContext behaviourContext)
        {
            BehaviourDescription = behaviourDescription;
            BehaviourContext = behaviourContext;
        }

        // PORTED_RVA: 0x7457420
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

        // PORTED_RVA: 0x745746c
        public void Dispose()
        {
            Detach();
            OnDisposeBehaviour();
            OnDispose();
            BehaviourDescription = null;
            BehaviourContext = null;
            _inited = false;
        }

        // PORTED_RVA: 0x74574d0
        public void Update()
        {
            OnUpdate();
        }

        // PORTED_RVA: 0x74574dc
        protected virtual void OnUpdate()
        {
        }

        protected abstract void OnInit();

        protected abstract void OnBehaviourInit();

        protected abstract void Attach();

        protected abstract void Detach();

        protected abstract void OnDisposeBehaviour();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x74574e0
        private void Print(string message)
        {
        }
    }
}
