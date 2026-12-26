// PORTED_CLASS: Assets.Core.Game.Battle.Transport.VisualEffectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class VisualEffectController : global::Assets.Core.Game.ControllerBase
    {
        // PORTED_RVA: 0x4a54af8
        public void Init()
        {
            OnInit();
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x4a59314
        public override void Dispose()
        {
            OnDispose();
        }

        protected abstract void OnDispose();

        // PORTED_RVA: 0x4a5239c
        protected VisualEffectController()
        {
        }
    }
}
