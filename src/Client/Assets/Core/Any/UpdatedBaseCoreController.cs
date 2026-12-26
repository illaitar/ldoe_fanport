// PORTED_CLASS: Assets.Core.Any.UpdatedBaseCoreController
using Client.Models.Common;

namespace Assets.Core.Any
{
    public abstract class UpdatedBaseCoreController : BaseCoreController, IUpdated
    {
        // PORTED_RVA: 0x53173e0
        public void Update(double deltaTime)
        {
            OnUpdate(deltaTime);
        }

        protected abstract void OnUpdate(double deltaTime);

        // PORTED_RVA: 0x5317144
        protected UpdatedBaseCoreController()
        {
        }
    }
}
