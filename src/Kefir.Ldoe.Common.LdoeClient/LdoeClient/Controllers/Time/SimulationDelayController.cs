// PORTED_CLASS: LdoeClient.Controllers.Time.SimulationDelayController
using Framework.Legacy.Core.Now;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time
{
    public class SimulationDelayController : IController
    {
        private readonly PeriodAverageValue _periodAverage;
        private readonly SmoothChangeValue _smoothChange;
        private bool _isSet;

        public long SmoothValue
        {
            // PORTED_RVA: 0x8a7b6e8
            get => _smoothChange.Value;
        }

        // PORTED_RVA: 0x8a7b504
        public SimulationDelayController(INow now, long averagePeriod, long smoothAmplitude, float smoothPeriod)
        {
            _periodAverage = new PeriodAverageValue(now, averagePeriod);
            _smoothChange = new SmoothChangeValue(now, 0L, smoothAmplitude, smoothPeriod);
        }

        // PORTED_RVA: 0x8a7b5e8
        public void Update()
        {
            _periodAverage.Update();
            _smoothChange.SetTargetValue((long)_periodAverage.Average);
            _smoothChange.Update();
        }

        // PORTED_RVA: 0x8a7b654
        public void SetDelay(long value)
        {
            if (!_isSet)
            {
                _isSet = true;
                _periodAverage.Reset();
                _smoothChange.Reset(value);
            }
            _periodAverage.Set(value);
        }

        // PORTED_RVA: 0x8a7b6b4
        public void Reset()
        {
            _isSet = false;
            _periodAverage.Reset();
            _smoothChange.Reset();
        }

        // PORTED_RVA: 0x8a7b700
        public void Activate()
        {
        }

        // PORTED_RVA: 0x8a7b704
        public void Deactivate()
        {
        }
    }
}
