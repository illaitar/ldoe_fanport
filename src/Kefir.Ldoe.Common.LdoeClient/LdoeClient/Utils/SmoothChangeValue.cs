// PORTED_CLASS: LdoeClient.Utils.SmoothChangeValue
using System;
using Framework.Legacy.Core.Now;

namespace LdoeClient.Utils
{
    public class SmoothChangeValue
    {
        private readonly INow _now;
        private readonly long _amplitude;
        private readonly float _period;
        private long _currentValue;
        private long _targetValue;
        private double _lastTs;

        public long Value
        {
            // PORTED_RVA: 0x8924558
            get => _currentValue;
        }

        // PORTED_RVA: 0x8922e48
        public SmoothChangeValue(INow now, long startValue, long amplitude, float period)
        {
            _now = now;
            _amplitude = amplitude;
            _period = period;
            _currentValue = startValue;
        }

        // PORTED_RVA: 0x8923380
        public void Reset()
        {
            _currentValue = 0L;
            _targetValue = 0L;
            _lastTs = 0.0;
        }

        // PORTED_RVA: 0x8924544
        public void Reset(long startValue)
        {
            _currentValue = startValue;
            _targetValue = startValue;
            _lastTs = 0.0;
        }

        // PORTED_RVA: 0x8924550
        public void SetTargetValue(long value)
        {
            _targetValue = value;
        }

        // PORTED_RVA: 0x8923070
        public void Update()
        {
            double now = _now.Get;
            double delta = now - _lastTs;
            if (delta > _period)
            {
                _lastTs = now;
                long step = (long)(delta / _period * _amplitude);
                _currentValue += Math.Min(Math.Max(_targetValue - _currentValue, -step), step);
            }
        }
    }
}
