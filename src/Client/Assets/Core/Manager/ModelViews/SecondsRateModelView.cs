// PORTED_CLASS: Assets.Core.Manager.ModelViews.SecondsRateModelView
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class SecondsRateModelView
    {
        // PORTED_RVA: 0x5849088
        // PORTED_RVA: 0x5849124
        public event Action OnTick;

        // PORTED_RVA: 0x58491c0
        // PORTED_RVA: 0x58491c8
        public double DeltaTime { get; private set; }

        // PORTED_RVA: 0x58491d0
        public void CallTick(double deltaTime)
        {
            DeltaTime = deltaTime;
            OnTick?.Invoke();
        }

        // PORTED_RVA: 0x583feec
        public void ClearSubscriptions()
        {
            OnTick = null;
        }

        // PORTED_RVA: 0x583f89c
        public SecondsRateModelView()
        {
        }
    }
}
