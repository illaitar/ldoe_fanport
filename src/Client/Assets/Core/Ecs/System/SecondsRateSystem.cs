// PORTED_CLASS: Assets.Core.Ecs.System.SecondsRateSystem
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Ecs.System
{
    public class SecondsRateSystem : System<SecondsRateModelView>
    {
        private long _lastTs;
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5b65518
        public SecondsRateSystem(ITsNow tsNow)
            : base("time_seconds")
        {
            _tsNow = tsNow;
        }

        // PORTED_RVA: 0x5b65598
        public override void Update(double deltaTime)
        {
            long num = (long)_tsNow.Now;
            if (_lastTs != num)
            {
                _lastTs = num;
                base.Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x5b656a0
        protected override void Update(SecondsRateModelView modelView, double deltaTime)
        {
            modelView.CallTick(deltaTime);
        }
    }
}
