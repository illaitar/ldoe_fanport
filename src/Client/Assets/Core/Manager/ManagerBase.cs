using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager
{
    public abstract class ManagerBase : IManager
    {
        protected GameManager Manager { get; private set; }

        public IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            Manager = manager;
            return OnInit(Manager, data);
        }

        public abstract void Dispose();
        protected abstract void OnUpdate();
        protected abstract IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data);

        public void Update()
        {
            OnUpdate();
        }

        protected ManagerBase()
        {
        }
    }
}
