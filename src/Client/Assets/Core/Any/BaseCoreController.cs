// PORTED_CLASS: Assets.Core.Any.BaseCoreController
using Common.ReactCore;

namespace Assets.Core.Any
{
    public abstract class BaseCoreController : IController
    {
        // PORTED_RVA: 0x5317098
        protected bool _inited { get; private set; }

        // PORTED_RVA: 0x53170a0
        public void Activate()
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            OnActivate();
        }

        // PORTED_RVA: 0x53170c0
        public void Deactivate()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            OnDeactivate();
        }

        protected abstract void OnActivate();
        protected abstract void OnDeactivate();

        // PORTED_RVA: 0x53170dc
        protected BaseCoreController()
        {
        }
    }
}
