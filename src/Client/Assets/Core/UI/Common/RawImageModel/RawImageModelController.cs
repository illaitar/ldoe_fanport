using Assets.Core.Any;

namespace Assets.Core.UI.Common.RawImageModel
{
    public class RawImageModelController : BaseCoreController
    {
        private readonly RawImageModelContainer _container;

        // PORTED_RVA: 0x53ebcfc
        public RawImageModelController(RawImageModelContainer container)
        {
            _container = container;
        }

        // PORTED_RVA: 0x53ebd2c
        protected override void OnActivate()
        {
            _container.StartRender(true);
        }

        // PORTED_RVA: 0x53ebd48
        protected override void OnDeactivate()
        {
            _container.InterruptRender();
        }
    }
}
