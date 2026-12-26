// PORTED_CLASS: LdoeClient.Controllers.Time.LatencyController
using Framework.Legacy.Core.Now;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time
{
    public class LatencyController : IController
    {
        private readonly PeriodAverageValue _averageValue;

        public long Average
        {
            // PORTED_RVA: 0x8a7b4c4
            get => (long)_averageValue.Average;
        }

        // PORTED_RVA: 0x8a7b3f8
        public LatencyController(INow now, long averagePeriod)
        {
            _averageValue = new PeriodAverageValue(now, averagePeriod);
        }

        // PORTED_RVA: 0x8a7b47c
        public void Update()
        {
            _averageValue.Update();
        }

        // PORTED_RVA: 0x8a7b494
        public void Set(long value)
        {
            _averageValue.Set(value);
        }

        // PORTED_RVA: 0x8a7b4ac
        public void Reset()
        {
            _averageValue.Reset();
        }

        // PORTED_RVA: 0x8a7b4fc
        public void Activate()
        {
        }

        // PORTED_RVA: 0x8a7b500
        public void Deactivate()
        {
        }
    }
}
