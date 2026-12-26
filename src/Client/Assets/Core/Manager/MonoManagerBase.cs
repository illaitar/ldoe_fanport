using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Manager
{
    public abstract class MonoManagerBase : MonoBehaviour, IManager
    {
        public abstract IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null);
        public abstract void Dispose();

        protected virtual void OnUpdate()
        {
        }

        protected virtual void OnAwake()
        {
        }

        private void Awake()
        {
            OnAwake();
        }

        private void Update()
        {
            OnUpdate();
        }

        protected MonoManagerBase()
        {
        }
    }
}
