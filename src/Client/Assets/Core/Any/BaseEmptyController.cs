// PORTED_CLASS: Assets.Core.Any.BaseEmptyController

namespace Assets.Core.Any
{
    public class BaseEmptyController : UpdatedBaseCoreController
    {
        // PORTED_RVA: 0x53170e4
        public static BaseEmptyController Instance { get; }

        // PORTED_RVA: 0x5317158
        static BaseEmptyController()
        {
            Instance = new BaseEmptyController();
        }

        // PORTED_RVA: 0x531713c
        private BaseEmptyController()
        {
        }

        // PORTED_RVA: 0x531714c
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x5317150
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x5317154
        protected override void OnUpdate(double deltaTime)
        {
        }
    }
}
