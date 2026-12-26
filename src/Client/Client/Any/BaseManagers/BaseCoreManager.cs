// PORTED_CLASS: Client.Any.BaseManagers.BaseCoreManager
namespace Client.Any.BaseManagers
{
    public abstract class BaseCoreManager : global::Client.Any.IBaseCoreManager, global::System.IDisposable
    {
        // PORTED_RVA: 0x53c5d14
        protected bool _inited { get; private set; }

        // PORTED_RVA: 0x53c5d1c
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> Init()
        {
            if (_inited)
            {
                return global::Models.Unit.Unit.unit;
            }

            _inited = true;
            return await OnInit();
        }

        protected abstract global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> OnInit();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x53c5de4
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            OnDispose();
        }

        // PORTED_RVA: 0x53c5e00
        protected BaseCoreManager()
        {
        }
    }
}
