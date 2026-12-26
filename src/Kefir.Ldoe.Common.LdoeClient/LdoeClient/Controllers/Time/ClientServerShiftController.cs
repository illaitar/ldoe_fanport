// PORTED_CLASS: LdoeClient.Controllers.Time.ClientServerShiftController
using Framework.Legacy.Core.Now;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time
{
    public class ClientServerShiftController : IController
    {
        private readonly PeriodAverageValue _periodAverage;
        private readonly SmoothChangeValue _smoothChange;
        private bool _isSet;

        public long LastValue
        {
            // PORTED_RVA: 0x8a7b3c0
            get => _periodAverage.Value;
        }

        public long SmoothValue
        {
            // PORTED_RVA: 0x8a7b3d8
            get => _smoothChange.Value;
        }

        // PORTED_RVA: 0x8a7b1dc
        public ClientServerShiftController(INow now, long averagePeriod, long smoothAmplitude, float smoothPeriod)
        {
            _periodAverage = new PeriodAverageValue(now, averagePeriod);
            _smoothChange = new SmoothChangeValue(now, 0L, smoothAmplitude, smoothPeriod);
        }

        // PORTED_RVA: 0x8a7b2c0
        public void Update()
        {
            _periodAverage.Update();
            _smoothChange.SetTargetValue((long)_periodAverage.Average);
            _smoothChange.Update();
        }

        // PORTED_RVA: 0x8a7b32c
        public void SetShift(long value)
        {
            if (!_isSet)
            {
                _isSet = true;
                _periodAverage.Reset();
                _smoothChange.Reset(value);
            }
            _periodAverage.Set(value);
        }

        // PORTED_RVA: 0x8a7b38c
        public void Reset()
        {
            _isSet = false;
            _periodAverage.Reset();
            _smoothChange.Reset();
        }

        // PORTED_RVA: 0x8a7b3f0
        public void Activate()
        {
        }

        // PORTED_RVA: 0x8a7b3f4
        public void Deactivate()
        {
        }
    }
}
